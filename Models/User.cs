using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TodoWebApp.Models
{
    public class User
    {

        public int Id { get; set; }
        public string? Name { get; set; }
        [Required,EmailAddress]
        public string? Email { get; set; }   // ✅ must exist
        [Required]
        public string? PasswordHash { get; set; }
    }
}
