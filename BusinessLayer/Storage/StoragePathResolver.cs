using BusinessLayer.Options;
using DataLayer.Enum;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Storage
{
    public class StoragePathResolver
    {
        private readonly StorageOptions _opt;
        public StoragePathResolver(IOptions<StorageOptions> opt) => _opt = opt.Value;

        public string Resolve(UploadContext context, FileKind kind, string ownerUserId)
        {
            var kindFolder = kind switch
            {
                FileKind.Image => _opt.ImagesFolder,
                FileKind.Video => _opt.VideosFolder,
                _ => _opt.FilesFolder
            };
            var ctx = context switch
            {
                UploadContext.Avatar => _opt.Avatars,
                UploadContext.Certificate => _opt.Certificates,
                UploadContext.Material => _opt.Materials,
                UploadContext.IdentityDocument => _opt.IdentityDocuments,
                _ => "others"
            };
            return $"{_opt.BaseFolder}/{ctx}/{ownerUserId}/{kindFolder}";
        }

        public static FileKind InferKind(string? contentType, string fileName)
        {
            var ct = (contentType ?? "").ToLowerInvariant();
            if (ct.StartsWith("image/")) return FileKind.Image;
            if (ct.StartsWith("video/")) return FileKind.Video;

            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            if (new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".heic", ".heif", ".bmp" }.Contains(ext)) return FileKind.Image;
            if (new[] { ".mp4", ".mov", ".webm", ".mkv", ".wav"}.Contains(ext)) return FileKind.Video;
            return FileKind.Raw;
        }
    }
}
