using Application.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public DocumentService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<string> UploadAsync(IFormFile file, string folderName)
        {
            // 💡 لو الـ WebRootPath رجع null على السيرفر، هنجيب مسار تشغيل التطبيق وندمج معاه wwwroot يدويًا
            string webRootPath = _webHostEnvironment.WebRootPath
                                 ?? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");

            string folderPath = Path.Combine(webRootPath, "Files", folderName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // توليد اسم فريد للملف لمنع التكرار
            string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            string filePath = Path.Combine(folderPath, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return uniqueFileName;
        }

        public void DeleteFile(string fileName, string folderName)
        {
            string webRootPath = _webHostEnvironment.WebRootPath
                                 ?? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");

            string filePath = Path.Combine(webRootPath, "Files", folderName, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
