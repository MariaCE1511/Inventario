namespace Inventario
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtCodigo = new TextBox();
            txtCantidad = new TextBox();
            btnAgregar = new Button();
            btnConsultar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnMostrar = new Button();
            dgvInventario = new DataGridView();
            txtNombre = new TextBox();
            txtPrecioUnitario = new TextBox();
            txtPrecioMayoreo = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 39);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "Código:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 88);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 1;
            label2.Text = "Cantidad:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(142, 32);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 2;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(142, 85);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(125, 27);
            txtCantidad.TabIndex = 3;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(26, 140);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(94, 29);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(182, 140);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(94, 29);
            btnConsultar.TabIndex = 5;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(338, 140);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(94, 29);
            btnModificar.TabIndex = 6;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(487, 140);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(635, 140);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(94, 29);
            btnMostrar.TabIndex = 8;
            btnMostrar.Text = "Mostrar";
            btnMostrar.UseVisualStyleBackColor = true;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // dgvInventario
            // 
            dgvInventario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventario.Location = new Point(26, 210);
            dgvInventario.Name = "dgvInventario";
            dgvInventario.RowHeadersWidth = 51;
            dgvInventario.Size = new Size(891, 240);
            dgvInventario.TabIndex = 9;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(477, 32);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 10;
            // 
            // txtPrecioUnitario
            // 
            txtPrecioUnitario.Location = new Point(477, 78);
            txtPrecioUnitario.Name = "txtPrecioUnitario";
            txtPrecioUnitario.Size = new Size(125, 27);
            txtPrecioUnitario.TabIndex = 11;
            // 
            // txtPrecioMayoreo
            // 
            txtPrecioMayoreo.Location = new Point(802, 63);
            txtPrecioMayoreo.Name = "txtPrecioMayoreo";
            txtPrecioMayoreo.Size = new Size(125, 27);
            txtPrecioMayoreo.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(311, 39);
            label3.Name = "label3";
            label3.Size = new Size(157, 20);
            label3.TabIndex = 13;
            label3.Text = "Nombre del producto:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(338, 88);
            label4.Name = "label4";
            label4.Size = new Size(130, 20);
            label4.TabIndex = 14;
            label4.Text = "Precio por unidad:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(653, 70);
            label5.Name = "label5";
            label5.Size = new Size(143, 20);
            label5.TabIndex = 15;
            label5.Text = "Precio por mayoreo:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(968, 474);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtPrecioMayoreo);
            Controls.Add(txtPrecioUnitario);
            Controls.Add(txtNombre);
            Controls.Add(dgvInventario);
            Controls.Add(btnMostrar);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnConsultar);
            Controls.Add(btnAgregar);
            Controls.Add(txtCantidad);
            Controls.Add(txtCodigo);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvInventario).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtCodigo;
        private TextBox txtCantidad;
        private Button btnAgregar;
        private Button btnConsultar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnMostrar;
        private DataGridView dgvInventario;
        private TextBox txtNombre;
        private TextBox txtPrecioUnitario;
        private TextBox txtPrecioMayoreo;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
