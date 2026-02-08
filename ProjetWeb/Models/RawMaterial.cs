using System.ComponentModel.DataAnnotations;

namespace ProjetWeb.Models
{
    public class RawMaterial
    {
        public int Id { get; set; }

        [Required, MinLength(1)]
        public string Name { get; set; } = string.Empty;
    }
}
