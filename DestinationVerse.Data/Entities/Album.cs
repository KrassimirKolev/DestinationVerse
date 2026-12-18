using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DestinationVerse.Data.Entities
{
    public class Album
    {
        public Album()
        {
            Photos = new HashSet<DestinationPhoto>();
        }

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(60, MinimumLength = 3)]
        public string Title { get; set; } = null!;

        [StringLength(200)]
        public string? Description { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; }

        [Required]
        public int DestinationId { get; set; }

        [ForeignKey(nameof(DestinationId))]
        public Destination Destination { get; set; } = null!;

        public ICollection<DestinationPhoto> Photos { get; set; }
    }
}
