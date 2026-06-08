using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TaskManagementProject.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        // Bir kategori birden fazla göreve sahip olabilir one to many ilişki
        public ICollection<TodoTask>? TodoTasks { get; set; }
    }
}                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    