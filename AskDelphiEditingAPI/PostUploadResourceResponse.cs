using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    /// <summary>
    /// Upload resource response object
    /// </summary>
    public class PostUploadResourceResponse
    {
        /// <summary>
        /// Resource unique id used to generate SAS URI from backend
        /// </summary>
        public Guid ResourceId { get; set; }
        /// <summary>
        /// SHA1 of resource stream
        /// </summary>
        public string ResourceSHA1 { get; set; }
        /// <summary>
        /// File name with extension
        /// </summary>
        public string FileName { get; set; }
        /// <summary>
        /// File mime-type
        /// </summary>
        public string MimeType { get; set; }

        public PostUploadResourceResponse(Guid resourceId, string sha1, string fileName, string mimeType)
        {
            ResourceId = resourceId;
            ResourceSHA1 = sha1;
            FileName = fileName;
            MimeType = mimeType;
        }
    }
}
