using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Data;

namespace Inventario

{
    public class Producto
    {
        public string Codigo { get; set; }

        // Propiedades del producto
        public string Nombre { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal PrecioMayoreo { get; set; }

        // Stock actual
        public int Cantidad { get; set; }

        // Constructor para inicializar un producto
        public Producto(string codigo, string nombre, decimal pUnitario, decimal pMayoreo, int cantidad)
        {
            Codigo = codigo;
            Nombre = nombre;
            PrecioUnitario = pUnitario;
            PrecioMayoreo = pMayoreo;
            Cantidad = cantidad;
        }
    }
}
