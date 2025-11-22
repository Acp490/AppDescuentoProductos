namespace AppDescuentoProductos.Models
{
    public class ProductoTecnologia : Producto
    {
        public ProductoTecnologia(string nombre, decimal precio)
            : base(nombre, precio) { }

        public override decimal CalcularDescuento()
        {
            return Precio * 0.10m; // 10%
        }
    }
}
