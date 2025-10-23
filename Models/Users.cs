using System.Text.Json.Serialization;
using static LibraryApi.Controllers.InfoController;

namespace LibraryApi.Models
{
    public class Users
    {
        public int id { get; set; }
        public string? firstName { get; set; }
        public string? lastName { get; set; }
        public string? email { get; set; }
        public string? phone { get; set; }


        public DateTime? registrationDate { get; set; }
        public string? password { get; set; }

        public int? isActive {get; set;}
    }
}
