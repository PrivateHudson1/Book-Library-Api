namespace LibraryApi.Models
{
    public class filesBooks
    {
        public int id { get; set; }
        public string? fileName { get; set; }
        public byte[]? filesBook { get; set; }
        public int? part { get; set; }
        public byte[]? filesAudio { get; set; }
    }
}
