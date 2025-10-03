using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AskDelphiEditingAPI.DTO
{
    /// <summary>
    /// Update resource request object
    /// </summary>
    public class PostUploadResourceRequest
    {
        /// <summary>
        /// Uploaded file
        /// </summary>
        public IFormFile File { get; set; }
    }
}
