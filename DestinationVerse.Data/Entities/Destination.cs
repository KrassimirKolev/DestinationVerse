using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DestinationVerse.Data.Entities
{
    public class Destination
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(80, MinimumLength = 3)]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(250, MinimumLength = 10)]
        public string Description { get; set; } = null!;

        public string? CoverImageUrl { get; set; } 

        [Required]
        public string PublisherId { get; set; } = null!;

        [ForeignKey(nameof(PublisherId))]
        public IdentityUser Publisher { get; set; } = null!; 

        [Required]
        public DateTime PublishedOn { get; set; }

        [Required]
        public int RegionId { get; set; }

        [ForeignKey(nameof(RegionId))]
        public Region Region { get; set; } = null!; 

        [Required]
        public int CategoryId { get; set; } = 1;

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = null!;


        public bool IsDeleted { get; set; } = false; 

        public ICollection<UserDestination> UsersDestinations { get; set; } = new HashSet<UserDestination>();

        public ICollection<DestinationPhoto> Photos { get; set; } = new HashSet<DestinationPhoto>();

        public ICollection<DestinationVisit> Visits { get; set; } = new HashSet<DestinationVisit>();

        public ICollection<Album> Albums { get; set; } = new HashSet<Album>();



    }
}
