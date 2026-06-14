namespace PizzeriaAPI.Models;

public class Pizza
{
    public int PizzaId { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public string? Categoria { get; set; }
    public bool Disponible { get; set; }
    public DateTime FechaCreacion { get; set; }

    public List<Pedido> Pedidos { get; set; } = new List<Pedido>();
}