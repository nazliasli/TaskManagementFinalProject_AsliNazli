using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TaskManagementProject.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        // Buranın sonuna ? koyuyoruz (Nullable yapıyoruz) veya boş liste atıyoruz ki 
        // ilk kayıt esnasında "bu kullanıcının görevlerini de gönder" diye hata vermesin.
        // bir kullanıcının birden cok görevi olabilir one-to-many ilişkisi
        public List<TodoTask>? TodoTasks { get; set; } = new List<TodoTask>();
    }
}