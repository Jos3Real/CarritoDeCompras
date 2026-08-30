namespace Carrito.logica
{
    public class Detalle
    {
        public Producto objProducto {get; set; }
        public int intCantidad {get; set; }

    //Constructor
    public Detalle (Producto objProducto, int intCantidad)
        {
            this.objProducto = objProducto;
            this.intCantidad = intCantidad;
        }

    public double calcularSubtotal()
        {
            if (objProducto == null) return 0.0;
            {
                return objProducto.dblPrecio * intCantidad;
            }
        }
    public void mostrarDetalle()
        {
            double dblSubtotal = calcularSubtotal();
            Console.WriteLine($"{objProducto.strNombre} {dblSubtotal}");
        }
    }
}