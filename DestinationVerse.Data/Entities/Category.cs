using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DestinationVerse.Data.Entities
{
    public class Category
    {
        public Category()
        {
            Destinations = new HashSet<Destination>();
        }

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 3)]
        public string Name { get; set; } = null!;

        public ICollection<Destination> Destinations { get; set; }
    }
}
