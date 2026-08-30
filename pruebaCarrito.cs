using System;
using System.Collections.Generic;
namespace Carrito.logica
{
    public class Carrito
    {
        public List<Detalle> lstDetalle {get; set; }

    //Constructor
    public Carrito()
        {
            this.lstDetalle = new List<Detalle>();
        }
    
    public bool agregarProducto (int intCantidad, Producto objProducto)
        {
            //validaciones
            if(!objProducto.VerificarStock(intCantidad))
            {
                Console.WriteLine("No hay Stock");
                return false;
            }

            //De lo contrario
            lstDetalle.Add(new Detalle(objProducto, intCantidad));
            return true;
        }

    public void mostrarCarrito()
        {
            if(lstDetalle.Count == 0)
            {
                Console.WriteLine("Error");
                return;
            }
            
            foreach(var item in lstDetalle)
                {
                    item.mostrarDetalle();
                }
        }
    }
}