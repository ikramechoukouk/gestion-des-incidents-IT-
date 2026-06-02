
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionIncidents.Models
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Message { get; set; } = "";
        
        public bool IsRead { get; set; } = false;

        public DateTime DateCreation { get; set; }

      
        public string? LinkUrl { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public BaseUser User { get; set; } = null!;
    }
}