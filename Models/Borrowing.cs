using System.ComponentModel.DataAnnotations;

namespace Library_Management_System__assignment_2.Models
{
    public class Borrowing
    {
        public int Id { get; set; }
        [Required]
        public int BookId { get; set; }
        [Required]
        public int ReaderId { get; set; }
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        public DateTime? ReturnDate { get; set; }
    }
}
