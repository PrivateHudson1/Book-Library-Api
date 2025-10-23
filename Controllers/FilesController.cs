using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Net.Http.Headers;

namespace LibraryApi.Controllers
{
    [ApiController]
    [Route("api/files")]

    public class FilesController : Controller
    {
        private readonly ApplicationDbContext _context;


        public FilesController(ApplicationDbContext context)
        {
            _context = context; 
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("download/book/{fileId}")]
        public async Task<IActionResult> GetBook(int fileId)
        {

            byte[] fileBytes = await _context.filesBooks
          .Where(f => f.id == fileId)
          .Select(f => f.filesBook) 
          .FirstOrDefaultAsync();

            if (fileBytes == null || fileBytes.Length == 0)
            {
                return NotFound();
            }

           
            return File(fileBytes, "text/plain; charset=windows-1251", "book.txt");

        }


      

        [HttpGet("download/audio/{fileName}")]
        public async Task<IActionResult> GetAudio(string fileName)
        {

            var file = _context.filesBooks.FirstOrDefault(f => f.fileName == fileName);
            if (file == null || file.filesBook.Length == 0)
            {
                return BadRequest("Invalid MP3 file");
            }

            return File(file.filesBook, "audio/mpeg", $"{file.fileName}");




            //var file = _context.filesBooks.FirstOrDefault(i => i.fileName == fileName);

            //if(file != null && file.filesBook.Length != 0)
            //{
            //    //return File(file.filesBook, "audio/mpeg", file.fileName + ".mp3");
            //    return Ok(file.filesBook);
            //}
            //else
            //{
            //    return NotFound();
            //}

            //Response.Headers.Add("Accept-Ranges", "bytes");


            //var rangeHeader = Request.Headers["Range"].ToString();
            //if (!string.IsNullOrEmpty(rangeHeader))
            //{
            //    var range = RangeHeaderValue.Parse(rangeHeader).Ranges.First();
            //    var start = range.From ?? 0;
            //    var end = range.To ?? new FileInfo("media/Air.mp3").Length - 1;

            //    fileStream.Seek(start, SeekOrigin.Begin);

            //    Response.StatusCode = 206; // Partial Content
            //    Response.Headers.Add("Content-Range", $"bytes {start}-{end}/{new FileInfo("media/Air.mp3").Length}");


            //    return File(file, "audio/mpeg", "Air", enableRangeProcessing: true);
            //}

            //return File(fileStream, "audio/mpeg", "Air", enableRangeProcessing: true);
        }

       

       


        //[HttpGet("download/audio/test")]
        //public async Task<IActionResult> GetTestAudio()
        //{

        //    var fileStream = new FileStream("media/Air.mp3", FileMode.Open, FileAccess.Read, FileShare.Read);


        //    Response.Headers.Add("Accept-Ranges", "bytes");


        //    var rangeHeader = Request.Headers["Range"].ToString();
        //    if (!string.IsNullOrEmpty(rangeHeader))
        //    {
        //        var range = RangeHeaderValue.Parse(rangeHeader).Ranges.First();
        //        var start = range.From ?? 0;
        //        var end = range.To ?? new FileInfo("media/Air.mp3").Length - 1;

        //        fileStream.Seek(start, SeekOrigin.Begin);

        //        Response.StatusCode = 206; // Partial Content
        //        Response.Headers.Add("Content-Range", $"bytes {start}-{end}/{new FileInfo("media/Air.mp3").Length}");

        //        return File(fileStream, "audio/mpeg", "Air", enableRangeProcessing: true);
        //    }

        //    return File(fileStream, "audio/mpeg", "Air", enableRangeProcessing: true);
        //}

    }
}
