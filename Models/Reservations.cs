namespace LibraryApi.Models
{
    public class Reservations
    {
        public int id { get; set; }
        public int userId { get; set; }
        public int bookId { get; set; }
        public DateTime reservationDate { get; set; }
        public DateTime expirationDate { get; set; }
    }
}
