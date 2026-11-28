using System.ComponentModel.DataAnnotations;
namespace Tienda.Models;

public class Categoria
{
    public int Id { get; set; }                       // clave primaria

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public List<Producto> Productos { get; set; } = new();   // navegación (lado "1")
}