using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos
{
    public class BlogpostInputDto
    {
        [Required(ErrorMessage = "Titel is verplicht.")]
        [StringLength(100, ErrorMessage = "Titel mag maximaal 100 tekens zijn.")]
        public string Titel { get; set; } = string.Empty;

        [Required(ErrorMessage = "Inhoud is verplicht.")]
        [StringLength(10000, ErrorMessage = "Inhoud mag maximaal 10000 tekens zijn.")]
        public string Inhoud { get; set; } = string.Empty;

        public DateTime PublicatieDatum { get; set; }
    }
}
