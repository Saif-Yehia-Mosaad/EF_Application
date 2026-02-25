using System.ComponentModel.DataAnnotations;

namespace WindowsFormsApp2.Models
{
    internal class User
    {
        public int Id { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}