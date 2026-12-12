using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos
{
    public class ProjectInputDto
    {
        [Required(ErrorMessage = "Titel is verplicht.")]
        [StringLength(100, ErrorMessage = "Titel mag maximaal 100 tekens zijn.")]
        public string Titel { get; set; } = string.Empty;

        [Required(ErrorMessage = "Beschrijving is verplicht.")]
        [StringLength(2000, ErrorMessage = "Beschrijving mag maximaal 2000 tekens zijn.")]
        public string Beschrijving { get; set; } = string.Empty;

        [Required(ErrorMessage = "Categorie is verplicht.")]
        [StringLength(50, ErrorMessage = "Categorie mag maximaal 50 tekens zijn.")]
        public string Categorie { get; set; } = string.Empty;

        [Required(ErrorMessage = "GitHub-URL is verplicht.")]
        [Url(ErrorMessage = "Vul een geldige URL in (https://...).")]
        public string GitHubUrl { get; set; } = string.Empty;

        public DateTime Datum { get; set; }
    }
}
