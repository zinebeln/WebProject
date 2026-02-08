using System.ComponentModel.DataAnnotations;

namespace ProjetWeb.Models;

public class Product
{
    public int Id { get; set; }

    [Required, MinLength(1)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    // BONUS (relations simples) — tu peux les laisser maintenant
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public int? RawMaterialId { get; set; }
    public RawMaterial? RawMaterial { get; set; }
}
