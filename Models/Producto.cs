using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Tienda.Models;

public class Producto
{
    public int Id { get; set; }                       // clave primaria

    [Required, StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    public string? Marca { get; set; }

    [Range(0, 999999999)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Precio { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }              // clave foránea

    public Categoria? Categoria { get; set; }         // navegación (lado "N")
}