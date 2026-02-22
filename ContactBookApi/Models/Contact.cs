using System.ComponentModel.DataAnnotations;

namespace ContactBookApi.Models
{
    public class Contact
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "First Name Required")]
        [MaxLength(50, ErrorMessage = "First Name At Least 50 Word")]
        public string FirstName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Last Name Required")]
        [MaxLength(50, ErrorMessage = "Last Name At Least 50 Word")]
        public string LastName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email Required")]
        [EmailAddress(ErrorMessage = "Invalid Email Format")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Phone Required")]
        [Phone(ErrorMessage = "Invalid Phone Number Format")]
        [StringLength(15, MinimumLength = 8 , ErrorMessage = "Phone Number Must Be Between 8 and 15 Characters")]
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
