using System;
using System.Collections.Generic;
using System.Data; // Necesario para usar DataTable
using System.Windows.Forms;


namespace Inventario
{
    
    public partial class Form1 : Form
    {
        private Dictionary<string, Producto> inventario = new Dictionary<string, Producto>();

        // DataTable para enlazar los datos al DataGridView
        private DataTable dtInventario = new DataTable();
        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGridView();
            CargarDatosIniciales();
            ActualizarVistaInventario();
        }
    
    private void ConfigurarDataGridView()
        {
            // 1. Definir las columnas del DataTable (deben coincidir con las propiedades de Producto)
            dtInventario.Columns.Add("Código", typeof(string));
            dtInventario.Columns.Add("Nombre", typeof(string));
            dtInventario.Columns.Add("P. Unitario", typeof(decimal));
            dtInventario.Columns.Add("P. Mayoreo", typeof(decimal));
            dtInventario.Columns.Add("Cantidad", typeof(int));

            // 2. Enlazar el DataTable al control visual DataGridView
            dgvInventario.DataSource = dtInventario;

            dgvInventario.ReadOnly = true;
            dgvInventario.AllowUserToAddRows = false;
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void CargarDatosIniciales()
        {
            
            inventario.Clear();
            inventario.Add("ABR001", new Producto("ABR001", "Leche Entera 1L", 25.50m, 24.00m, 80));
            inventario.Add("ABR002", new Producto("ABR002", "Arroz Grano Largo 1kg", 18.00m, 16.50m, 120));
            inventario.Add("ABR003", new Producto("ABR003", "Lata de Atún en Aceite", 14.50m, 13.00m, 200));
            inventario.Add("ABR004", new Producto("ABR004", "Frijol Negro 900g", 35.00m, 32.50m, 50));
            inventario.Add("ABR005", new Producto("ABR005", "Azúcar Estándar 1kg", 22.00m, 20.50m, 95));
            inventario.Add("ABR006", new Producto("ABR006", "Detergente en Polvo 1kg", 45.90m, 43.00m, 40));
            inventario.Add("ABR007", new Producto("ABR007", "Aceite Comestible 900ml", 38.50m, 36.00m, 110));
            inventario.Add("ABR008", new Producto("ABR008", "Café Soluble 200g", 89.90m, 85.00m, 30));
            inventario.Add("ABR009", new Producto("ABR009", "Pan Blanco Rebanado", 32.00m, 30.50m, 60));
            inventario.Add("ABR010", new Producto("ABR010", "Papas Fritas (Bolsa Grande)", 42.00m, 39.00m, 75));
        }
      
        private void ActualizarVistaInventario()
        {
            dtInventario.Rows.Clear();

            foreach (var item in inventario)
            {
                Producto p = item.Value;

                // Añadir todos los campos del objeto Producto
                dtInventario.Rows.Add(p.Codigo, p.Nombre, p.PrecioUnitario, p.PrecioMayoreo, p.Cantidad);
            }
        }
        // Función auxiliar para obtener datos del formulario
        private bool ObtenerDatosCompletos(out string codigo, out string nombre, out decimal pUnitario, out decimal pMayoreo, out int cantidad)
        {
            // Asignación de valores de los TextBoxes
            codigo = txtCodigo.Text.Trim().ToUpper();
            nombre = txtNombre.Text.Trim();

            // Inicialización de variables de salida por si falla el TryParse
            pUnitario = 0m;
            pMayoreo = 0m;
            cantidad = 0;

            // Validaciones básicas
            if (string.IsNullOrEmpty(codigo) || string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("El Código y el Nombre del producto no pueden estar vacíos.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Validaciones numéricas (TryParse)
            if (!int.TryParse(txtCantidad.Text.Trim(), out cantidad) || cantidad < 0)
            {
                MessageBox.Show("La cantidad debe ser un número entero no negativo.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!decimal.TryParse(txtPrecioUnitario.Text.Trim(), out pUnitario) || pUnitario <= 0m)
            {
                MessageBox.Show("El Precio Unitario debe ser un valor positivo válido.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!decimal.TryParse(txtPrecioMayoreo.Text.Trim(), out pMayoreo) || pMayoreo <= 0m)
            {
                MessageBox.Show("El Precio por Mayoreo debe ser un valor positivo válido.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Verificación lógica
            if (pUnitario < pMayoreo)
            {
                MessageBox.Show("El Precio Unitario no puede ser menor que el Precio por Mayoreo.", "Error Lógico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

       

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (ObtenerDatosCompletos(out string codigo, out string nombre, out decimal pUnitario, out decimal pMayoreo, out int cantidad))
            {
                if (inventario.ContainsKey(codigo))
                {
                    // Si existe: solo suma la nueva cantidad al stock actual
                    inventario[codigo].Cantidad += cantidad;
                    MessageBox.Show($"Stock de '{codigo}' actualizado. Nuevo stock: {inventario[codigo].Cantidad}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Si no existe: crea un nuevo objeto Producto con todos los datos
                    Producto nuevoProducto = new Producto(codigo, nombre, pUnitario, pMayoreo, cantidad);
                    inventario.Add(codigo, nuevoProducto);
                    MessageBox.Show($"Producto '{codigo}' agregado con stock: {cantidad}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                ActualizarVistaInventario();
                txtCodigo.Clear();
                txtNombre.Clear();
                txtPrecioUnitario.Clear();
                txtPrecioMayoreo.Clear();
                txtCantidad.Clear();

            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim().ToUpper();
            if (inventario.ContainsKey(codigo))
            {
                // Muestra los datos principales del objeto Producto
                Producto p = inventario[codigo];
                MessageBox.Show($"Producto: {p.Nombre}\nExistencia: {p.Cantidad} unidades\nP. Unitario: {p.PrecioUnitario:C}\nP. Mayoreo: {p.PrecioMayoreo:C}", "Detalle del Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"El producto con código '{codigo}' no existe en el inventario.", "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            string codigoBusqueda = txtCodigo.Text.Trim().ToUpper();

            if (!inventario.ContainsKey(codigoBusqueda))
            {
                MessageBox.Show($"El producto con código '{codigoBusqueda}' no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Intentamos obtener y validar todos los nuevos datos desde los TextBoxes
            if (ObtenerDatosCompletos(out string codigoNuevo, out string nombre, out decimal pUnitario, out decimal pMayoreo, out int nuevaCantidad))
            {
                // 1. Acceder al objeto Producto existente
                Producto productoExistente = inventario[codigoBusqueda];

                // 2. Aplicar las nuevas propiedades a ese objeto
                productoExistente.Nombre = nombre;
                productoExistente.PrecioUnitario = pUnitario;
                productoExistente.PrecioMayoreo = pMayoreo;
                productoExistente.Cantidad = nuevaCantidad;

                MessageBox.Show($"Producto '{codigoBusqueda}' modificado exitosamente. Nuevo stock: {nuevaCantidad}.", "Modificación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 3. Refrescar la vista
                ActualizarVistaInventario();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text.Trim().ToUpper();

            if (inventario.ContainsKey(codigo))
            {
                // Accedemos a la propiedad 'Cantidad' del objeto Producto para verificar el stock
                if (inventario[codigo].Cantidad == 0)
                {
                    inventario.Remove(codigo);
                    MessageBox.Show($"Producto '{codigo}' eliminado por estar agotado.", "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ActualizarVistaInventario();
                }
                else
                {
                    MessageBox.Show($"El producto '{codigo}' tiene stock de {inventario[codigo].Cantidad}. Solo se eliminan productos con stock 0.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show($"El producto con código '{codigo}' no existe en el inventario.", "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            // Simplemente refresca la vista, aunque ya se actualiza con cada acción
            ActualizarVistaInventario();
            MessageBox.Show("Inventario actualizado y visible en la tabla.", "Refrescar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
