using TodoListApp.Models;

namespace TodoListApp.Data
{
    public static class TaskData
    {
        public static List<TaskModel> Tasks { get; set; } = new List<TaskModel>
        {
            new TaskModel { Id = 1, Title = "Вивчити ASP.NET Core", Description = "Прочитати документацію та пройти туторіал.", IsCompleted = true, CreatedAt = DateTime.Now.AddDays(-5) },
            new TaskModel { Id = 2, Title = "Створити TODO додаток", Description = "Виконати домашнє завдання.", IsCompleted = false, CreatedAt = DateTime.Now.AddDays(-2) },
            new TaskModel { Id = 3, Title = "Додати стилі", Description = "Зробити додаток гарним.", IsCompleted = false, CreatedAt = DateTime.Now }
        };
    }
}
