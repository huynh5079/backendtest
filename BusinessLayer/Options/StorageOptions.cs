using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Options
{
    public class StorageOptions
    {
        public string BaseFolder { get; set; } = "tpedu";
        public string ImagesFolder { get; set; } = "images";
        public string VideosFolder { get; set; } = "videos";
        public string FilesFolder { get; set; } = "files";

        public string Avatars { get; set; } = "avatars";
        public string Certificates { get; set; } = "certificates";
        public string Materials { get; set; } = "materials";
        public string IdentityDocuments { get; set; } = "identity-documents";
    }
}
