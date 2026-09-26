using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IDocumentService
    {
        Task<string> UploadAsync(IFormFile file, string folderName);
        void DeleteFile(string fileName, string folderName);
    }
}
