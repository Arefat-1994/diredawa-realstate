using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DireDawaRealEstate.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Content { get; set; }

        [Range(1, 5)]
        public int? Rating { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsApproved { get; set; } = false;

        // Foreign keys
        public int PropertyId { get; set; }
        public string UserId { get; set; }

        // Navigation properties
        [ForeignKey("PropertyId")]
        public Property Property { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }
    }
}