using System;
using RepoDb.Attributes;

namespace InventarioPOE.Clases
{
    [Map("Productos")]
    public class Producto
    {
        public int IdProducto { get; set; }

        public string Codigo { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public string Categoria { get; set; } = string.Empty;

        public decimal PrecioUnitario { get; set; }

        public int Cantidad { get; set; }

        public int StockMinimo { get; set; }

        public DateTime FechaRegistro { get; set; }
    }
}
