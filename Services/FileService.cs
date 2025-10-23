using LibraryApi.Models;
using System;

namespace LibraryApi.Services
{
    public class FileService
    {
       
        private readonly IConfiguration _config;

        public FileService(IConfiguration config)
        {
         
            _config = config;
        }

        //public async Task<FileInfoDto> GetFileInfoAsync(int fileId)
        //{
            

          

        //    var basePath = _config["FileStorage:Path"];
        //    var fullPath = Path.Combine(basePath, file.StoragePath);

        //    return new FileInfoDto
        //    {
        //        Id = file.Id,
        //        Name = file.OriginalName,
        //        Path = fullPath,
        //        Length = new FileInfo(fullPath).Length,
        //        ContentType = "audio/mpeg"
        //    };
        //}
    }

    public class FileInfoDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public long Length { get; set; }
        public string ContentType { get; set; }
    }
}
