namespace MVCEFCOREDZ.Models
{
    public class Coments
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string? Coment { get; set; }
        public DateTime PostedDate { get; set; }
        public Book? Book { get; set; }
    }
}
