using System.ComponentModel.DataAnnotations;

namespace TodoListApp.Models
{
    public class TaskModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва завдання є обов'язковою.")]
        public string? Title { get; set; }

        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
