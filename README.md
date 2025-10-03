# Sample code for creating content in AskDelphi projects using the AskDelphi API

This project provides sample code for creating content in AskDelphi projects using the AskDelphi API. It demonstrates how to authenticate with the API, create topics, and manage content programmatically. It shows how to create special homepage topics and how to add content to those too.

## Table of Contents

- [Prerequisites](#prerequisites)
- [About the sample project](#about-the-sample-project)
- [Setting Up an AskDelphi Project](#setting-up-an-askdelphi-project)
- [The content creation process](#the-content-creation-process)
  - [Authentication](#authentication)
  - [About PortalCodeAuthenticationSource.cs](#about-portalcodeauthenticationsourcecs)
  - [Other AskDelphi.Content.API modules](#other-askdelphicontentapi-modules)
- [Walkthrough of the sample CLI utility](#walkthrough-of-the-sample-cli-utility)
- [Sidenote: About API calls](#sidenote-about-api-calls)
- [Walkthrough: CreateHierarchyNodesForTags](#walkthrough-createhierarchynodesfortags)
- [Sidenote: Parts, Groups, Editors](#sidenote-parts-groups-editors)
- [Sidenote: About topic editing workflow](#sidenote-about-topic-editing-workflow)
- [Walkthrough: CreateDigitaleCoachProcessesSample](#walkthrough-createdigitalecoachprocessessample)
- [Walkthrough: Updating the content, relations, tags and metadata](#walkthrough-updating-the-content-relations-tags-and-metadata)
- [Walkthrough: CreateHomepageTopicSample](#walkthrough-createhomepagetopicsample)
- [That's it!](#thats-it)

## Prerequisites

To run the sample code and understand how to use this you need:

- .NET 8.0 SDK or later
- Access to an AskDelphi project set up according to the guidelines below
- Knowledge of content editing concepts in AskDelphi
- Basic knowledge of content designs in AskDelphi

## About the sample project

This sample project is a .NET console application that demonstrates how to interact with the AskDelphi API. It includes the following packages:
- **AskDelphi.Content.API**: Sample code for interacting with the AskDelphi API.
- **AskDelphi.Editing.API.DTO**: A .NET client library containing all data structures needed for interacting with the AskDelphi editing API.
- **askdelphi-content-builder**: A CLI application that will authenticate to a project and then add hierarchies, tags, procedural content and a homepage for that content to the project, demonstrating the full content creation flow.

## Setting Up an AskDelphi Project

To use this sample, follow these steps:

1. **Create a new project**: Start by creating a new project in AskDelphi. Use the standard AskDelphi content design for this project.
    1. Make sure a user has access to the project via the CMSv2 editor by configuring the "Access control" from the project menu, and adding an ACL there with project administrator rights and access to the specified user. This is the standard configuration for a project.
1. **Create a new publication for that project**: Create a publication in the project. _This publication will be used to obtain an authentication token for API access. You can also publish your content there later._
    1. Name the publication and provide an alias (for convenience). 
    1. On the Content tab, configure the homepage: Create an empty single-column homepage topic for this. 
    1. Transition your Homepage to the "Published" state.
    1. In the content set settings, configure the publication workflow phase as "Published"
    1. In Mobile in the general settings configure "Enable new Mobile user experience (experimental)" and check "Support mobile access using QR or access code". That last option is needed to obtain an access token for API access for this project.
    1. Wait for the publication to be published. It can take 15 minutes before the publication is available on your production URL.
1. The production URL for your publication is the publication's Target host, followed by /<your alias>. For example, if your target host is `https://askdelphi.com` and your alias is `myproject`, then your production URL will be `https://askdelphi.com/myproject`.

## The content creation process

The sample code demonstrates how to create content in an AskDelphi project using the AskDelphi API. The process involves the following steps:

### Authentication

There are two ways to authenticate with the AskDelphi API. You can either use a bearer token that is provided via the publication, or you can use an API key. We will not demonstrate the API key method here because the token method is easier to set up and can be set up using self-service entirely.

To obtain a bearer token, you need to access the publication's production URL and use the "Mobile" feature. This will provide you with an access code that can be exchanged for a bearer token. The sample code includes a method to perform this exchange.

If you have set up your publication according to the documentation above, it will look like this:

![Askdelphi Mobile Feature 01](images/askdelphi-mobile-feature-01.png)

By clicking the "Mobile" tab on the right-hand side, you will immediately get a portal code that you can use to authenticate your current user with the API. This is a one-time code that you can use to obtain a bearer token.

![Askdelphi Mobile Feature 02](images/askdelphi-mobile-feature-02.png)

The code to use is shown in the "Session code" field.

Use the ```https://portal.askdelphi.com/api/session/registration?sessionCode={sessionCode}``` with the GET method to exchange the session code for a bearer token and a refresh token.

The sample code will show you how to refresh this token when it expires using the ```https://{yourpublication}.askdelphi.com/api/token/refresh?token={token}&refreshToken={refreshtoken}``` GET endpoint.

The refresh mechanism allows you to keep your session alive without needing to re-enter a session code. You can keep refreshing sessions for as long as the refresh token is valid. This depends on your tenant configuration and typically will be 30 days.

The sample code then shows how you can use the ```https://{yourpublication}.askdelphi.com//api/token/EditingApiToken``` GET endpoint to exchange the publication bearer token for an API token on the fly. This API token is what you will use to authenticate your API requests, and it is valid for 1 hour. The token can't be refreshed but it can be replaced by using the same endpoint again. The sample code will automatically refresh this token when it expires.

### About PortalCodeAuthenticationSource.cs

The `PortalCodeAuthenticationSource.cs` file contains the logic for handling authentication with the AskDelphi API using the portal code method. It includes methods for obtaining a bearer token, refreshing the token, and exchanging the bearer token for an API token.

The module also includes logic for automatically refreshing the API token when it expires, ensuring that your API requests remain authenticated.

Finally, the module will persist the current token and refresh token to a local file with a name that can be calculated from the original session code. In this sample, this is stored in your user's home folder a ```.askdelphi``` hidden folder. This allows you to reuse the tokens across multiple runs of the application without needing to re-enter a portal code each time.

### Other AskDelphi.Content.API modules

The other AskDelphi.Content.API modules demonstrate how to invoke the API to accomplish common tasks in the content editing process. We created the methods in such a way they are each complete enough to be copied into your own projects if you need to accomplish the same tasks. There is lots of duplicated code for this reason, and you are strongly encouraged to consolidate that shared code when using these methods in your own projects.

## Walkthrough of the sample CLI utility

Starting at the end: you can run the CLI utility as follows:

```powershell
$TenantID = "87b664f3-db62-4f9d-a008-c7f5f26928eb"
$ProjectID = "c7018a99-8cb7-45f1-b2d4-00332ef9ecf5"
$AclEntryId = "7d712c17-c988-4d6a-9dd0-644cc6f562a2"
$PortalSessionCode = "T96CQ2-PWVSM7"
askdelphi-content-builder.exe -t "87b664f3-db62-4f9d-a008-c7f5f26928eb" -p "c7018a99-8cb7-45f1-b2d4-00332ef9ecf5" -a $AclEntryId -c "T96CQ2-PWVSM7"
```

The easiest way to obtain the TenantID and ProjectID is to look at the URL when you are in the CMSv2 editor for your project. The URL will look something like this:

```plaintext
https://yourpublicationserver.askdelphi.com/cms
    /tenant/87b664f3-db62-4f9d-a008-c7f5f26928eb
    /project/c7018a99-8cb7-45f1-b2d4-00332ef9ecf5
    /acl/7d712c17-c988-4d6a-9dd0-644cc6f562a2
    /...
```

Running the above command will create a set of sample topics in your project, including a homepage topic with content. The utility will create a hierarchy of topics, add tags, and create procedural content. It will also create a special homepage topic and add content to it.

All content will be created with custom metadata added to it that identifies the import batch and the import source for the topic itself. This allows you to easily identify and manage the content created by the utility. When using this in your own projects, you should modify or remove this metadata as needed; custom metadata is entirely optional and free-form: You can use this to add any information you like. For example it might make sense to use the batch ID in the custom property name instead, so you can more easily find the content later.

You can use the ```/v1/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/topiclist``` endpoint to find all content based on its metadata by using the "hasCustomProperty" filter. This will return all topics with a specific custom property name.

### Sidenote: About API calls

The sample code uses various AskDelphi API calls. You can find information about these calls here: [Swagger Editing API Definition](https://edit.api.askdelphi.com/swagger/index.html)

Each call is documented there with information about the request and response formats, as well as any required parameters. The request and response types are each present as fully worked out C# classes in the AskDelphi.Editing.API.DTO package.

### Walkthrough: CreateHierarchyNodesForTags

The `CreateHierarchyNodesForTags` method creates a set of hierarchy nodes in the project based on a predefined list of tags. It first checks if the tags already exist in the project, and if not, it creates them. Then, it creates hierarchy nodes for each tag and adds them to the project. For all nodes a reference to the hierarchy and an identifier of the node are stored in the program state.

To check if a hierarchy exists, the ```/v1/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/topiclist``` POST endpoint is used, searching for topics with a hierarchy type and filtering by Title on the topic we search for.

If the topic is not found, the ```/v4/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/topic``` POST endpoint is used to create a new topic of type "Hierarchy". The topic is created with the specified title and a custom property indicating the import batch ID.

The hierarchy topic type is determined by using the ```/v1/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/contentdesign``` GET endpoint to retrieve a list of available topic types in the project and selecting the one with the name "Hierarchy".

When the presence of the hierarchy topic is ensured, the code will find the node editor part of the content. This is done by using the ```/v3/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/topic/{topicId}/topicVersion/{topicVersionId}/part``` code. This returns an AskDelphiEditingAPI.DTO.GetTopicContentPartsResponse data structure containing all groups, parts and fields in the topic. 

The code will then find the part named 'tree-editor' and in that part will find the field named 'tree-editor'. That contains the data for the hierarchy nodes.

### Sidenote: Parts, Groups, Editors

The AskDelphi API uses a concept of parts, groups and editors to represent the structure of a topic. These groups, parts and fields follow how a topic is structured, and how it is presented in the CMSv2 editor also.

At the editor level, each field has a type, a field definition and a value.

```C#
public class TopicPartFieldEditor
{
    // ...
    public string EditorFieldId { get; set; }
    public EditorType Type { get; set; }
    public TypeDependentConfiguration TypeDependentConfigurationData { get; set; }
    public EditorValue Value { get; set; }
}
```

The `EditorType` enum defines the type of editor used for the field. This can be a String, RichText, SingleTopicChooser, Text, SelectOne, List, Toggle, File, Tree, ImageMap, Learning, Script, CheckboxMultiSelect, Label, HomepageTabs, VersionHistory, Status, ScoringProfile, TopicPublicationSettings, or Menu.

The Value is an `EditorValue` object that contains the actual value of the field. The structure of the value depends on the type of editor used. Depending on the type, one of the properties of the `EditorValue` class will be populated.

The structure of the parts differs per topic type **namespace** and is always identical for all topics that share a namespace. To get a full editor for a topic with a specific namespace, simply create one, fetch it using the API and inspect the result. You can also inspect the topic in the CMSv2 editor and see how it is structured there, because generally there is a one-to-one mapping between the editor and the API structure.

### Sidenote: About topic editing workflow

In this code, you will see the 'default editing stage' of the topic mentioned often. This is because AskDelphi supports a concept of named stages, where you have configurable labels like Published, Draft, In Review, etc. Each of these stages can have its own content by referencing to a single version of the content (one version per stage).

The default editing stage is the stage that is marked as such in the workflow configuration at project level. This is typically the "Draft" stage, but it can be configured differently.

A new topic is always created in the default editing stage, and that also is the version shown in the topic list. You can check out an editable version of any existing topic version, edit it and check it back in. Afterwards you can assign that version to one of the named stages. 

The process we will follow always in this example code is checking out the default editing stage, editing that version and checking it back in, and then assigning that version to the default editing stage again.

### Walkthrough: CreateHierarchyNodesForTags continued

The system has ensured that the hierarchy topic exists, and has found the tree-editor part of the topic. It will now find or create the node in that list. If the node is not present yet, it can be created by adding a new node to the list of nodes in the tree-editor field.

If a node was created, the part content will need to be written back to the AskDelphi project. This is done in three steps.

The first step is obtaining an editable version of the default editing stage of the content (see above). This is done by using the ```/v3/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/topic/{topicId}/workflowstate``` POST endpoint. This will return a new topic version ID that identifies the editable version.

The second step is updating the part content. This is done by using the ```/v2/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/topic/{topicId}/topicVersion/{topicVersionId}/part/{partId}``` PUT endpoint. The body of the request will contain the updated part content, including the new node in the tree-editor field.

Having completed the update, the third step is checking the version back in. This is done by using the ```/v3/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/topic/{topicId}/workflowstate``` POST endpoint. This request is configured using the 'ApplyWorkflowStageIds' parameter to assign the version back to the default editing stage. Which stage that is is first obtained from the workflow configuration using the ```/v1/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/workflow/{workflowId}``` GET endpoint.

### Walkthrough: CreateDigitaleCoachProcessesSample

The `CreateDigitaleCoachProcessesSample` method creates a set of procedural content topics in the project based on a predefined list of processes.

We will create a set of processes, each with a set of tasks that in turn each have a set of actions. This is the standard three-level content structure for AskDelphi that's used for splitting up a single business process into manageable chunks.

In the sample code there is one CreateDigitaleCoachSampleProcess() method in which all steps of the process are implemented. This is the best sample to use as a reference for how to create procedural content in AskDelphi. The 'GenericCreateTopic()' is a better starting point for using this code in your own projects without too much duplication.

The process starts by creating the process topic. For this, the content design is loaded, and from the allowed topic types list the details for the process topic are found. We use the title for this because it's a stable identifier that's intended to be human-readable but stable.

Having the type, we follow roughly the same flow as for hierarchy topic creation:
1. Create the topic
1. Check out the default editing version
1. Update content, relations, tags and metadata
1. Check the version in as default editing stage

### Walkthrough: Updating the content, relations, tags and metadata

The new step here is updating the content, relations, custom metadata and tags.

In this step, we first perform the same part update as we did with the hierarchies: we load the parts, update those that need a value and write them back. The name of the part we update here is 'content/body/body'. Once again, these part names may differ per topic namespace, make sure you follow the above instructions to obtain the content structure for the namespace you are working with.

Next, we will add relations to the topic. Relations are used to model reference or parent-child relationships between topics. Which relations are allowed depends on the content design. The list of allowed relations is defined per topic type.

Relations are presented per pyramid level (e.g. Process, Task, Action) in the CMSv2 editor and in the publication. When a relation is needed, we will look in the content design for an allowed relation at the correct pyramid level, where the target topic type is allowed to be targeted by that relation. That is the relation type that we'll assign to the relation.

We use the ```/v2/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/topic/{topicId}/topicVersion/{topicVersionId}/relation``` POST endpoint to create a new relation.

Hierarchy tags are internally special relations, these are added using the ```/v2/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/topic/{topicId}/topicVersion/{topicVersionId}/tag``` POST endpoint. These are added next in our sample code.

Generally speaking it's a good practice to make sure every topic created in the content is somehow tagged.

Finally, we add custom metadata to the topic. This is entirely optional, but in our sample code we use this to identify the import batch and the import source for the topic itself. This allows you to easily identify and manage the content created by the utility, although -- since you can only search on content having a specific tag name -- it might make more sense to use the batch ID in the custom property name instead, so you can more easily find the content later.

We use custom metadata here to demonstrate how to identify content later, for example to update or remove it. You can also use custom metadata to store a source content hash or version, so you can determine later if the source has changed after the content was created in AskDelphi.

In AskDelphi the metadata can only be obtained from the API, but when using above pattern it looks like this:

![Askdelphi Metadata Example 01](images/askdelphi-metadata-example-01.png)

In the above situation, one could use the toiclist API to look for all content with a custom property named 'External-Batch-7f560595-8704-43b0-9d86-280930a164d8' to find all content created in that batch. 

In the walkthrough we're done now. These steps are repeated for all tasks and actions, and the relations are created to link them together.

### Walkthrough: CreateHomepageTopicSample

The `CreateHomepageTopicSample` method creates a special homepage topic in the project and adds content to it. The process is entirely similar to the process topic creation, with the exception that we also add content to a special homepage part.

We use the ```GenericCreateTopic()``` method to create a collection topic, that we will show on a homepage that we create the same way.

The collection topic is a normal topic with a Collection type and is just a little bit more complicated, because it features a list of items, for which a special editor value is used, where the list contains a definition of the editors used per list item, as well as the editor values per list item.

The collection topic will contain a collection with links to the created processes.

The homepage topic is created as a special homepage topic type. This also is a normal topic, except that the structure is not updated using the /part POST endpoint. Instead we use ```/v2/tenant/{tenantId}/project/{projectId}/acl/{aclEntryId}/homepage/{topicId}/topicVersion/{topicVersionId}/tabcontent/store``` POST for this.

That endpoint allows us to upload a ```SelectedTabLayout``` and a ```RequestHomepageTabContentUpdateModel``` object. The latter contains a list of columns, that contains a list of groups that contains a list of 'portlets'.

The portlets are the actual content elements on the homepage. In our case we create a portlet of type 'Collection' that references the collection topic we created earlier.

When we're done with that, we tag the homepage and collection and check them back in as the default editing version.

## That's it!

If you run this code, you should get an output like:

```plaintext
=====
===== [!] Created homepage topic 'Sample Digital Coach' of type 'Digitale Coach Homepagina' with ID aefedf71-d67e-4596-8995-c84f30bfe100 (version deba42f6-fb26-464e-86eb-e100f657fbe8)
=====
```

You can in CMSv2 now create a transition of this specific topic plus all related content, plus the changed hierarchies to a production or test stage to see the results.

That's it. If you followed these steps you will have created a set of sample topics and will have added those to a homepage. You can now use the CMSv2 editor to transition all the created content into the 'Production' stage and then navigate to ```https://{yourpublication}.askdelphi.com/{youralias}/home/{homepageTopicGuid}``` to see the result.

Or use search:
![Askdelphi Sample Search Result](images/askdelphi-sample-search-result.png)





