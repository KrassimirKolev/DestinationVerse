using System.ComponentModel.DataAnnotations;

namespace DestinationVerse.ViewModels.Destination
{
    public class PhotoFormModel
    {
        [Required]
        public int DestinationId { get; set; }

        [Required(ErrorMessage = "URL адресът на снимката е задължителен.")]
        [Url(ErrorMessage = "Моля, въведете валиден URL адрес.")]
        [StringLength(2048)]
        public string ImageUrl { get; set; } = null!;

        [StringLength(100, ErrorMessage = "Описанието не може да надвишава 100 символа.")]
        public string? Caption { get; set; }
    }
}
