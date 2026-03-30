using System.ComponentModel.DataAnnotations;

namespace TodoWebApp.Dto
{
    public class CreateTodoDto
    {
        [Required]
         [StringLength(100)]
        public string? Title { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
    }
}

