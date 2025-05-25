namespace Prototipo_Original
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ToolStripMenuItem respaldarBDToolStripMenuItem;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            guaToolStripMenuItem = new ToolStripMenuItem();
            crearNuevoRegistroToolStripMenuItem = new ToolStripMenuItem();
            registroDeSalidaToolStripMenuItem = new ToolStripMenuItem();
            registrarMaestroToolStripMenuItem = new ToolStripMenuItem();
            registrarAulaToolStripMenuItem = new ToolStripMenuItem();
            registrarUsuariosToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripButton3 = new ToolStripButton();
            toolStripButton4 = new ToolStripButton();
            toolStripButton5 = new ToolStripButton();
            toolStripButton1 = new ToolStripButton();
            label1 = new Label();
            label4 = new Label();
            label2 = new Label();
            txtCantidad = new TextBox();
            dataGridView1 = new DataGridView();
            label6 = new Label();
            txtUmbral = new TextBox();
            cmbProducto = new ComboBox();
            dtpFecha = new DateTimePicker();
            txtBuscarNombre = new TextBox();
            dtpBuscarFecha = new DateTimePicker();
            respaldarBDToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // respaldarBDToolStripMenuItem
            // 
            respaldarBDToolStripMenuItem.Name = "respaldarBDToolStripMenuItem";
            respaldarBDToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.P;
            respaldarBDToolStripMenuItem.Size = new Size(224, 22);
            respaldarBDToolStripMenuItem.Text = "Respaldar BD";
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Gray;
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, registroDeSalidaToolStripMenuItem, registrarMaestroToolStripMenuItem, registrarAulaToolStripMenuItem, registrarUsuariosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(882, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { guaToolStripMenuItem, respaldarBDToolStripMenuItem, crearNuevoRegistroToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(60, 20);
            archivoToolStripMenuItem.Text = "Archivo";
            archivoToolStripMenuItem.Click += archivoToolStripMenuItem_Click_1;
            // 
            // guaToolStripMenuItem
            // 
            guaToolStripMenuItem.Name = "guaToolStripMenuItem";
            guaToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.T;
            guaToolStripMenuItem.Size = new Size(224, 22);
            guaToolStripMenuItem.Text = "Restaurar BD";
            guaToolStripMenuItem.Click += guaToolStripMenuItem_Click;
            // 
            // crearNuevoRegistroToolStripMenuItem
            // 
            crearNuevoRegistroToolStripMenuItem.Name = "crearNuevoRegistroToolStripMenuItem";
            crearNuevoRegistroToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            crearNuevoRegistroToolStripMenuItem.Size = new Size(224, 22);
            crearNuevoRegistroToolStripMenuItem.Text = "Crear nuevo registro";
            // 
            // registroDeSalidaToolStripMenuItem
            // 
            registroDeSalidaToolStripMenuItem.Name = "registroDeSalidaToolStripMenuItem";
            registroDeSalidaToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            registroDeSalidaToolStripMenuItem.Size = new Size(111, 20);
            registroDeSalidaToolStripMenuItem.Text = "Registro de salida";
            registroDeSalidaToolStripMenuItem.Click += registroDeSalidaToolStripMenuItem_Click;
            // 
            // registrarMaestroToolStripMenuItem
            // 
            registrarMaestroToolStripMenuItem.Name = "registrarMaestroToolStripMenuItem";
            registrarMaestroToolStripMenuItem.Size = new Size(96, 20);
            registrarMaestroToolStripMenuItem.Text = "Registrar Tutor";
            registrarMaestroToolStripMenuItem.Click += registrarMaestroToolStripMenuItem_Click;
            // 
            // registrarAulaToolStripMenuItem
            // 
            registrarAulaToolStripMenuItem.Name = "registrarAulaToolStripMenuItem";
            registrarAulaToolStripMenuItem.Size = new Size(92, 20);
            registrarAulaToolStripMenuItem.Text = "Registrar Aula";
            registrarAulaToolStripMenuItem.Click += registrarAulaToolStripMenuItem_Click;
            // 
            // registrarUsuariosToolStripMenuItem
            // 
            registrarUsuariosToolStripMenuItem.Name = "registrarUsuariosToolStripMenuItem";
            registrarUsuariosToolStripMenuItem.Size = new Size(112, 20);
            registrarUsuariosToolStripMenuItem.Text = "Registrar usuarios";
            registrarUsuariosToolStripMenuItem.Click += registrarUsuariosToolStripMenuItem_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.DarkGray;
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton3, toolStripButton4, toolStripButton5, toolStripButton1 });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(882, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            toolStrip1.ItemClicked += toolStrip1_ItemClicked;
            // 
            // toolStripButton3
            // 
            toolStripButton3.Image = (Image)resources.GetObject("toolStripButton3.Image");
            toolStripButton3.ImageTransparentColor = Color.Magenta;
            toolStripButton3.Name = "toolStripButton3";
            toolStripButton3.Size = new Size(69, 22);
            toolStripButton3.Text = "Guardar";
            toolStripButton3.Click += toolStripButton3_Click;
            // 
            // toolStripButton4
            // 
            toolStripButton4.Image = (Image)resources.GetObject("toolStripButton4.Image");
            toolStripButton4.ImageTransparentColor = Color.Magenta;
            toolStripButton4.Name = "toolStripButton4";
            toolStripButton4.Size = new Size(70, 22);
            toolStripButton4.Text = "Eliminar";
            toolStripButton4.Click += toolStripButton4_Click;
            // 
            // toolStripButton5
            // 
            toolStripButton5.Image = (Image)resources.GetObject("toolStripButton5.Image");
            toolStripButton5.ImageTransparentColor = Color.Magenta;
            toolStripButton5.Name = "toolStripButton5";
            toolStripButton5.Size = new Size(79, 22);
            toolStripButton5.Text = "Actualizar";
            toolStripButton5.Click += toolStripButton5_Click;
            // 
            // toolStripButton1
            // 
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(62, 22);
            toolStripButton1.Text = "Buscar";
            toolStripButton1.Click += toolStripButton1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 247);
            label1.Name = "label1";
            label1.Size = new Size(97, 15);
            label1.TabIndex = 2;
            label1.Text = "Fecha de entrada";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ImageAlign = ContentAlignment.MiddleLeft;
            label4.Location = new Point(12, 131);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 6;
            label4.Text = "Cantidad ";
            label4.TextAlign = ContentAlignment.TopCenter;
            label4.Click += label4_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 81);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 7;
            label2.Text = "Merienda";
            label2.Click += label2_Click;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(12, 149);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(123, 23);
            txtCantidad.TabIndex = 12;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(200, 143);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dataGridView1.Size = new Size(645, 295);
            dataGridView1.TabIndex = 15;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 190);
            label6.Name = "label6";
            label6.Size = new Size(91, 15);
            label6.TabIndex = 18;
            label6.Text = "Umbral minimo";
            // 
            // txtUmbral
            // 
            txtUmbral.Location = new Point(12, 208);
            txtUmbral.Name = "txtUmbral";
            txtUmbral.Size = new Size(123, 23);
            txtUmbral.TabIndex = 19;
            // 
            // cmbProducto
            // 
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(12, 99);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(121, 23);
            cmbProducto.TabIndex = 20;
            cmbProducto.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(10, 275);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(125, 23);
            dtpFecha.TabIndex = 21;
            dtpFecha.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // txtBuscarNombre
            // 
            txtBuscarNombre.Location = new Point(199, 101);
            txtBuscarNombre.Name = "txtBuscarNombre";
            txtBuscarNombre.Size = new Size(209, 23);
            txtBuscarNombre.TabIndex = 22;
            // 
            // dtpBuscarFecha
            // 
            dtpBuscarFecha.Location = new Point(429, 101);
            dtpBuscarFecha.Name = "dtpBuscarFecha";
            dtpBuscarFecha.Size = new Size(61, 23);
            dtpBuscarFecha.TabIndex = 37;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(882, 495);
            Controls.Add(dtpBuscarFecha);
            Controls.Add(txtBuscarNombre);
            Controls.Add(dtpFecha);
            Controls.Add(cmbProducto);
            Controls.Add(label1);
            Controls.Add(txtUmbral);
            Controls.Add(label6);
            Controls.Add(txtCantidad);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load_1;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem guaToolStripMenuItem;
        private ToolStripMenuItem respaldarBDToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripMenuItem crearNuevoRegistroToolStripMenuItem;
        private ToolStripButton toolStripButton3;
        private ToolStripButton toolStripButton4;
        private ToolStripButton toolStripButton5;
        private Label label1;
        private Label label4;
        private Label label2;
        private TextBox txtCantidad;
        private DataGridView dataGridView1;
        private Label label6;
        private TextBox txtUmbral;
        private ToolStripMenuItem registroDeSalidaToolStripMenuItem;
        private ToolStripMenuItem registrarMaestroToolStripMenuItem;
        private ToolStripMenuItem registrarAulaToolStripMenuItem;
        private ToolStripMenuItem registrarUsuariosToolStripMenuItem;
        private ComboBox cmbProducto;
        private DateTimePicker dtpFecha;
        private TextBox txtBuscarNombre;
        private DateTimePicker dtpBuscarFecha;
    }
}