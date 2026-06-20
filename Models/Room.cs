 using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DireDawaRealEstate.Models
{
    public class Room
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string RoomNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string RoomType { get; set; } // Bedroom, Living Room, Kitchen, etc.

        [Column(TypeName = "decimal(18,2)")]
        public decimal? RoomPrice { get; set; }

        public bool IsOccupied { get; set; } = false;
        public bool IsAvailable { get; set; } = true;

        [StringLength(500)]
        public string Description { get; set; }

        public decimal? Size { get; set; } // in square meters

        // Foreign key
        public int PropertyId { get; set; }
        public string OccupiedByUserId { get; set; }

        // Navigation properties
        [ForeignKey("PropertyId")]
        public Property Property { get; set; }

        [ForeignKey("OccupiedByUserId")]
        public ApplicationUser OccupiedBy { get; set; }
    }
}