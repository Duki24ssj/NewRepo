namespace Prototipo_Original
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            guaToolStripMenuItem = new ToolStripMenuItem();
            respaldarBDToolStripMenuItem = new ToolStripMenuItem();
            crearNuevoRegistroToolStripMenuItem = new ToolStripMenuItem();
            registroDeEntradaToolStripMenuItem = new ToolStripMenuItem();
            registrarMaestroToolStripMenuItem = new ToolStripMenuItem();
            registrarAulaToolStripMenuItem = new ToolStripMenuItem();
            registrarUsuarioToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripButton3 = new ToolStripButton();
            toolStripButton4 = new ToolStripButton();
            toolStripButton5 = new ToolStripButton();
            toolStripButton1 = new ToolStripButton();
            txtCantidad = new TextBox();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            label5 = new Label();
            label6 = new Label();
            cmbProducto = new ComboBox();
            cmbTutor = new ComboBox();
            cmbAula = new ComboBox();
            cmbTurno = new ComboBox();
            label3 = new Label();
            dtpFecha = new DateTimePicker();
            txtBuscarNombre = new TextBox();
            dtpBuscarFecha = new DateTimePicker();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Gray;
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, registroDeEntradaToolStripMenuItem, registrarMaestroToolStripMenuItem, registrarAulaToolStripMenuItem, registrarUsuarioToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(867, 24);
            menuStrip1.TabIndex = 1;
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
            crearNuevoRegistroToolStripMenuItem.Click += crearNuevoRegistroToolStripMenuItem_Click;
            // 
            // registroDeEntradaToolStripMenuItem
            // 
            registroDeEntradaToolStripMenuItem.Name = "registroDeEntradaToolStripMenuItem";
            registroDeEntradaToolStripMenuItem.Size = new Size(121, 20);
            registroDeEntradaToolStripMenuItem.Text = "Registro de entrada";
            registroDeEntradaToolStripMenuItem.Click += registroDeEntradaToolStripMenuItem_Click;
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
            // registrarUsuarioToolStripMenuItem
            // 
            registrarUsuarioToolStripMenuItem.Name = "registrarUsuarioToolStripMenuItem";
            registrarUsuarioToolStripMenuItem.Size = new Size(107, 20);
            registrarUsuarioToolStripMenuItem.Text = "Registrar usuario";
            registrarUsuarioToolStripMenuItem.Click += registrarUsuarioToolStripMenuItem_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.DarkGray;
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton3, toolStripButton4, toolStripButton5, toolStripButton1 });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(867, 25);
            toolStrip1.TabIndex = 2;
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
            toolStripButton5.Size = new Size(57, 22);
            toolStripButton5.Text = "Editar";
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
            // txtCantidad
            // 
            txtCantidad.Location = new Point(10, 345);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(123, 23);
            txtCantidad.TabIndex = 21;
            txtCantidad.TextChanged += txtCantidad_TextChanged;
            // 
            // label4
            // 
            label4.Location = new Point(10, 316);
            label4.Name = "label4";
            label4.Size = new Size(148, 26);
            label4.TabIndex = 15;
            label4.Text = "Cantidad ";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 386);
            label1.Name = "label1";
            label1.Size = new Size(87, 15);
            label1.TabIndex = 13;
            label1.Text = "Fecha de salida";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 86);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 16;
            label2.Text = "Producto";
            label2.Click += label2_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(211, 148);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dataGridView1.Size = new Size(610, 325);
            dataGridView1.TabIndex = 22;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 147);
            label5.Name = "label5";
            label5.Size = new Size(35, 15);
            label5.TabIndex = 23;
            label5.Text = "Tutor";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(11, 206);
            label6.Name = "label6";
            label6.Size = new Size(31, 15);
            label6.TabIndex = 25;
            label6.Text = "Aula";
            // 
            // cmbProducto
            // 
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(12, 104);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(121, 23);
            cmbProducto.TabIndex = 29;
            // 
            // cmbTutor
            // 
            cmbTutor.FormattingEnabled = true;
            cmbTutor.Location = new Point(12, 165);
            cmbTutor.Name = "cmbTutor";
            cmbTutor.Size = new Size(121, 23);
            cmbTutor.TabIndex = 30;
            cmbTutor.SelectedIndexChanged += cmbTutor_SelectedIndexChanged;
            // 
            // cmbAula
            // 
            cmbAula.FormattingEnabled = true;
            cmbAula.Location = new Point(12, 224);
            cmbAula.Name = "cmbAula";
            cmbAula.Size = new Size(121, 23);
            cmbAula.TabIndex = 31;
            // 
            // cmbTurno
            // 
            cmbTurno.FormattingEnabled = true;
            cmbTurno.Location = new Point(12, 281);
            cmbTurno.Name = "cmbTurno";
            cmbTurno.Size = new Size(121, 23);
            cmbTurno.TabIndex = 33;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 263);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 32;
            label3.Text = "Turno";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(10, 404);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(123, 23);
            dtpFecha.TabIndex = 34;
            // 
            // txtBuscarNombre
            // 
            txtBuscarNombre.Location = new Point(211, 104);
            txtBuscarNombre.Name = "txtBuscarNombre";
            txtBuscarNombre.Size = new Size(170, 23);
            txtBuscarNombre.TabIndex = 35;
            // 
            // dtpBuscarFecha
            // 
            dtpBuscarFecha.Location = new Point(387, 104);
            dtpBuscarFecha.Name = "dtpBuscarFecha";
            dtpBuscarFecha.Size = new Size(61, 23);
            dtpBuscarFecha.TabIndex = 36;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(867, 485);
            Controls.Add(dtpBuscarFecha);
            Controls.Add(txtBuscarNombre);
            Controls.Add(dtpFecha);
            Controls.Add(cmbTurno);
            Controls.Add(label3);
            Controls.Add(cmbAula);
            Controls.Add(cmbTutor);
            Controls.Add(cmbProducto);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(dataGridView1);
            Controls.Add(txtCantidad);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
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
        private ToolStripMenuItem crearNuevoRegistroToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripButton toolStripButton3;
        private ToolStripButton toolStripButton4;
        private ToolStripButton toolStripButton5;
        private TextBox txtCantidad;
        private Label label4;
        private Label label1;
        private Label label2;
        private DataGridView dataGridView1;
        private Label label5;
        private Label label6;
        private ToolStripMenuItem registroDeEntradaToolStripMenuItem;
        private ToolStripMenuItem registrarMaestroToolStripMenuItem;
        private ToolStripMenuItem registrarAulaToolStripMenuItem;
        private ToolStripMenuItem registrarUsuarioToolStripMenuItem;
        private ComboBox cmbProducto;
        private ComboBox cmbTutor;
        private ComboBox cmbAula;
        private ComboBox cmbTurno;
        private Label label3;
        private DateTimePicker dtpFecha;
        private TextBox txtBuscarNombre;
        private DateTimePicker dtpBuscarFecha;
    }
}