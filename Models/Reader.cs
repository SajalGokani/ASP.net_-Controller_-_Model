using System.ComponentModel.DataAnnotations;

namespace Library_Management_System__assignment_2.Models
{
    public class Reader
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }
        [Phone]
        public string PhoneNumber { get; set; }
        [Required]
        [Range(1000000, 9999999, ErrorMessage = "Library card number must be 7 digits.")]
        public int LibraryCardNumber { get; set; }
    }
}
