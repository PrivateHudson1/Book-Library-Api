namespace LibraryApi.Models
{
    public class Reviews
    {
        public int id { get; set; }
        public int userId { get; set; }
        public int bookId { get; set; }
        public int rating { get; set; }
        public string comment { get; set; }
        public DateTime reviewDate { get; set; }
    }
}
