namespace Prototipo_Original
{
    partial class Form6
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form6));
            txtContraseña = new TextBox();
            label6 = new Label();
            txtNombre = new TextBox();
            label2 = new Label();
            comboRol = new ComboBox();
            dataGridView1 = new DataGridView();
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            guaToolStripMenuItem = new ToolStripMenuItem();
            respaldarBDToolStripMenuItem = new ToolStripMenuItem();
            crearNuevoRegistroToolStripMenuItem = new ToolStripMenuItem();
            registroDeSalidaToolStripMenuItem = new ToolStripMenuItem();
            registrarMaestroToolStripMenuItem = new ToolStripMenuItem();
            registrarAulaToolStripMenuItem = new ToolStripMenuItem();
            registrarUsuariosToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            toolStripButton3 = new ToolStripButton();
            toolStripButton4 = new ToolStripButton();
            toolStripButton5 = new ToolStripButton();
            txtBuscarNombre = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(12, 153);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(123, 23);
            txtContraseña.TabIndex = 43;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 135);
            label6.Name = "label6";
            label6.Size = new Size(67, 15);
            label6.TabIndex = 42;
            label6.Text = "Contraseña";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(12, 99);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(123, 23);
            txtNombre.TabIndex = 39;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 81);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 36;
            label2.Text = "Nombres";
            // 
            // comboRol
            // 
            comboRol.FormattingEnabled = true;
            comboRol.Location = new Point(12, 193);
            comboRol.Name = "comboRol";
            comboRol.Size = new Size(123, 23);
            comboRol.TabIndex = 44;
            comboRol.Text = "Rol";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(173, 135);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dataGridView1.Size = new Size(642, 301);
            dataGridView1.TabIndex = 45;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Gray;
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, registroDeSalidaToolStripMenuItem, registrarMaestroToolStripMenuItem, registrarAulaToolStripMenuItem, registrarUsuariosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(843, 24);
            menuStrip1.TabIndex = 46;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { guaToolStripMenuItem, respaldarBDToolStripMenuItem, crearNuevoRegistroToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(60, 20);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // guaToolStripMenuItem
            // 
            guaToolStripMenuItem.Name = "guaToolStripMenuItem";
            guaToolStripMenuItem.Size = new Size(181, 22);
            guaToolStripMenuItem.Text = "Restaurar BD";
            // 
            // respaldarBDToolStripMenuItem
            // 
            respaldarBDToolStripMenuItem.Name = "respaldarBDToolStripMenuItem";
            respaldarBDToolStripMenuItem.Size = new Size(181, 22);
            respaldarBDToolStripMenuItem.Text = "Respaldar BD";
            // 
            // crearNuevoRegistroToolStripMenuItem
            // 
            crearNuevoRegistroToolStripMenuItem.Name = "crearNuevoRegistroToolStripMenuItem";
            crearNuevoRegistroToolStripMenuItem.Size = new Size(181, 22);
            crearNuevoRegistroToolStripMenuItem.Text = "Crear nuevo registro";
            // 
            // registroDeSalidaToolStripMenuItem
            // 
            registroDeSalidaToolStripMenuItem.Name = "registroDeSalidaToolStripMenuItem";
            registroDeSalidaToolStripMenuItem.Size = new Size(111, 20);
            registroDeSalidaToolStripMenuItem.Text = "Registro de salida";
            registroDeSalidaToolStripMenuItem.Click += registroDeSalidaToolStripMenuItem_Click;
            // 
            // registrarMaestroToolStripMenuItem
            // 
            registrarMaestroToolStripMenuItem.Name = "registrarMaestroToolStripMenuItem";
            registrarMaestroToolStripMenuItem.Size = new Size(121, 20);
            registrarMaestroToolStripMenuItem.Text = "Registro de entrada";
            registrarMaestroToolStripMenuItem.Click += registrarMaestroToolStripMenuItem_Click;
            // 
            // registrarAulaToolStripMenuItem
            // 
            registrarAulaToolStripMenuItem.Name = "registrarAulaToolStripMenuItem";
            registrarAulaToolStripMenuItem.Size = new Size(96, 20);
            registrarAulaToolStripMenuItem.Text = "Registrar Tutor";
            registrarAulaToolStripMenuItem.Click += registrarAulaToolStripMenuItem_Click;
            // 
            // registrarUsuariosToolStripMenuItem
            // 
            registrarUsuariosToolStripMenuItem.Name = "registrarUsuariosToolStripMenuItem";
            registrarUsuariosToolStripMenuItem.Size = new Size(92, 20);
            registrarUsuariosToolStripMenuItem.Text = "Registrar Aula";
            registrarUsuariosToolStripMenuItem.Click += registrarUsuariosToolStripMenuItem_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.DarkGray;
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1, toolStripButton3, toolStripButton4, toolStripButton5 });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(843, 25);
            toolStrip1.TabIndex = 47;
            toolStrip1.Text = "toolStrip1";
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
            // txtBuscarNombre
            // 
            txtBuscarNombre.Location = new Point(173, 99);
            txtBuscarNombre.Name = "txtBuscarNombre";
            txtBuscarNombre.Size = new Size(170, 23);
            txtBuscarNombre.TabIndex = 48;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(843, 464);
            Controls.Add(txtBuscarNombre);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Controls.Add(dataGridView1);
            Controls.Add(comboRol);
            Controls.Add(txtContraseña);
            Controls.Add(label6);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Name = "Form6";
            Text = "Form6";
            Load += Form6_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtContraseña;
        private Label label6;
        private TextBox txtNombre;
        private Label label2;
        private ComboBox comboRol;
        private DataGridView dataGridView1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem guaToolStripMenuItem;
        private ToolStripMenuItem respaldarBDToolStripMenuItem;
        private ToolStripMenuItem crearNuevoRegistroToolStripMenuItem;
        private ToolStripMenuItem registroDeSalidaToolStripMenuItem;
        private ToolStripMenuItem registrarMaestroToolStripMenuItem;
        private ToolStripMenuItem registrarAulaToolStripMenuItem;
        private ToolStripMenuItem registrarUsuariosToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripButton toolStripButton3;
        private ToolStripButton toolStripButton4;
        private ToolStripButton toolStripButton5;
        private TextBox txtBuscarNombre;
    }
}