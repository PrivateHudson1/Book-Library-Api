using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Models
{
    [Keyless]
    public class AuthFK
    {

        public int idAuthor { get; set; }
        public int idBook { get; set; }
    }
}
