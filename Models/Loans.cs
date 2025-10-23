namespace LibraryApi.Models
{
    public class Loans
    {
        public int id { get; set; }
        public int userId { get; set; }
        public int bookId { get; set; }
        public DateTime loanDate { get; set; }
        public DateTime returnDate { get; set; }
    }
}
