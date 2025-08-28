using System.ComponentModel.DataAnnotations;
using MVCEFCOREDZ.Models;

namespace MVCEFCOREDZ.ViewModel
{
    public class DetailsViewModel
    {
        [Required]
        public string? Coment { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        public IEnumerable<Coments>? Coments { get; set; }
    }
}
