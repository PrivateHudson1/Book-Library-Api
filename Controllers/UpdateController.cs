using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Controllers
{
    [ApiController]
    [Route("api/update")]
    public class UpdateController : Controller
    {
        private readonly ApplicationDbContext _context;


        public UpdateController(ApplicationDbContext context)
        {
            _context = context;
        }



        [HttpPut("ChangePassword/{id}")]
        public async Task<IActionResult> ChangePassword(int id, [FromBody] string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                return BadRequest("Пароль не может быть пустым.");
            }

            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound($"Пользователь с id {id} не найден.");
            }

            user.password = newPassword;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok("Пароль успешно обновлен.");
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
