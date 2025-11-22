namespace AppDescuentoProductos.Models
{
    public class ProductoAlimento : Producto
    {
        public ProductoAlimento(string nombre, decimal precio)
            : base(nombre, precio) { }

        public override decimal CalcularDescuento()
        {
            return Precio * 0.02m; // 2%
        }
    }
}
