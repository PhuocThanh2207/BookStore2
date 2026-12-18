using System;
using System.IO;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;

namespace DataAccess.Services
{
    /// <summary>
    /// Luu anh bia vao thu muc (uploads/iconpages) - R15:
    ///  - chi nhan .jpg .jpeg .png .gif, toi da 2 MB;
    ///  - kiem "chu ky" dau file (JPEG FF D8 FF, PNG 89 50 4E 47, GIF "GIF8") de chan file doi duoi;
    ///  - dat ten moi ngau nhien (khong dung ten nguoi dung gui -> tranh ghi de / ten la).
    /// </summary>
    public class FileImageStorage : IImageStorage
    {
        public const long MaxBytes = 2 * 1024 * 1024;
        private readonly string _directory;

        public FileImageStorage(string directory)
        {
            _directory = directory;
        }

        public Result<string> Save(ImageUpload upload)
        {
            if (upload == null || upload.Content == null || upload.Length <= 0)
                return Result.Fail<string>("Chưa chọn file ảnh.");
            if (upload.Length > MaxBytes)
                return Result.Fail<string>("Ảnh tối đa 2 MB (file của bạn " + (upload.Length / 1024) + " KB).");

            string ext = Path.GetExtension(upload.FileName ?? "").ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".gif")
                return Result.Fail<string>("Chỉ nhận ảnh .jpg, .png hoặc .gif.");

            var head = new byte[8];
            int read = upload.Content.Read(head, 0, head.Length);
            string kind = Detect(head, read);
            if (kind == null)
                return Result.Fail<string>("File không phải ảnh hợp lệ (nội dung không khớp ảnh JPG / PNG / GIF).");

            Directory.CreateDirectory(_directory);
            string name = "bia_" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Guid.NewGuid().ToString("N").Substring(0, 8) + kind;
            string path = Path.Combine(_directory, name);
            using (var file = File.Create(path))
            {
                file.Write(head, 0, read);
                upload.Content.CopyTo(file);
            }
            return Result.Ok(name);
        }

        public void Delete(string fileName)
        {
            if (string.IsNullOrEmpty(fileName) || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return;
            string path = Path.Combine(_directory, fileName);
            if (File.Exists(path)) File.Delete(path);
        }

        /// <summary>Duoi file theo noi dung that; null neu khong phai anh duoc nhan.</summary>
        private static string Detect(byte[] b, int n)
        {
            if (n >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return ".jpg";
            if (n >= 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) return ".png";
            if (n >= 4 && b[0] == 'G' && b[1] == 'I' && b[2] == 'F' && b[3] == '8') return ".gif";
            return null;
        }
    }
}
