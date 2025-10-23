using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Globalization;

namespace LibraryApi.Controllers
{
    [ApiController]
    [Route("api/info")]
    public class InfoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InfoController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet("listLibrary")]
        public async Task<IActionResult> listLibrary()
        {
           
                _context.Books.Load();
                return Ok(_context.Books.ToList());
    
           
        }

        public class DateTimeConverterUsingCustomFormat : JsonConverter<DateTime>
        {
            private const string Format = "dd.MM.yyyy"; // или "yyyy-MM-dd"

            public override DateTime Read(
                ref Utf8JsonReader reader,
                Type typeToConvert,
                JsonSerializerOptions options)
            {
                return DateTime.ParseExact(reader.GetString(), Format, CultureInfo.InvariantCulture);
            }

            public override void Write(
                Utf8JsonWriter writer,
                DateTime value,
                JsonSerializerOptions options)
            {
                writer.WriteStringValue(value.ToString(Format));
            }
        }


        [HttpGet("author/{id}")]
        public async Task<IActionResult> getAuthor(int id)
        {
            
            _context.Authors.Load();
            return Ok(_context.Authors.FirstOrDefault(i => i.id == id));
        }

        [HttpGet("listAuthors")]
        public async Task<IActionResult> listAuthors()
        {
            _context.Authors.Load();
            return Ok(_context.Authors.ToList());
        }

        [HttpGet("listGenres")]
        public async Task<IActionResult> listGenres()
        {
            _context.Genres.Load();
            return Ok(_context.Genres.ToList());
        }


        [HttpGet("listUsers")]
        public async Task<IActionResult> listUsers()
        {
            _context.Users.Load();
            return Ok(_context.Users.ToList());
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
