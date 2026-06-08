using System;
using System.ComponentModel.DataAnnotations;

namespace TaskManagementProject.Models
{
    public class TodoTask
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

       
        [Required]
        public string Status { get; set; } = "Başlanmadı";

        // Son Teslim Tarihi
        [Required]
        [DataType(DataType.Date)]
        public DateTime Deadline { get; set; } = DateTime.Now.AddDays(1);

        // Tarihi geçmiş mi kontrolü (Veritabanına kaydolmaz, anlık hesaplanır)
        public bool IsOverdue => Status != "Tamamlandı" && Deadline < DateTime.Today;

        // İlişkiler
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}