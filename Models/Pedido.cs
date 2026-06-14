namespace PizzeriaAPI.Models;

public class Pedido
{
    public int PedidoId { get; set; }
    public DateTime FechaPedido { get; set; }
    public string? Estado { get; set; }
    public decimal Total { get; set; }
    public string? DireccionEntrega { get; set; }
    public bool Pagado { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public int PizzaId { get; set; }
    public Pizza? Pizza { get; set; }
}