using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DestinationVerse.Data.Entities
{
    public class DestinationPhoto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(2048)]
        public string ImageUrl { get; set; } = null!;

        [StringLength(100)]
        public string? Caption { get; set; }

        [Required]
        public DateTime UploadedOn { get; set; }

        [Required]
        public int DestinationId { get; set; }

        [ForeignKey(nameof(DestinationId))]
        public Destination Destination { get; set; } = null!;

        public int? AlbumId { get; set; }

        [ForeignKey(nameof(AlbumId))]
        public Album? Album { get; set; }

    }
}

