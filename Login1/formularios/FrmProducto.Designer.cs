namespace Login1.formularios
{
    partial class FrmProducto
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmProducto));
            this.tabcontrol = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.BtnBuscar = new System.Windows.Forms.Button();
            this.lblArticulo = new System.Windows.Forms.Label();
            this.btnproducto = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.txtArticulo = new System.Windows.Forms.TextBox();
            this.dgvInv = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnAlmacen = new System.Windows.Forms.Button();
            this.btnDgv = new System.Windows.Forms.Button();
            this.btnBorrarLn = new System.Windows.Forms.Button();
            this.txtstock = new System.Windows.Forms.TextBox();
            this.txtSucursal = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSucursal = new System.Windows.Forms.Label();
            this.btninsertar = new System.Windows.Forms.Button();
            this.dgvAlm = new System.Windows.Forms.DataGridView();
            this.txtProducto = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtbarcode = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.picProducto = new System.Windows.Forms.PictureBox();
            this.txtImpuesto = new System.Windows.Forms.TextBox();
            this.txtcosto = new System.Windows.Forms.TextBox();
            this.txtprecio = new System.Windows.Forms.TextBox();
            this.txtExistencia = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.txtCopia = new System.Windows.Forms.TextBox();
            this.picBarcode = new System.Windows.Forms.PictureBox();
            this.txtAltura = new System.Windows.Forms.TextBox();
            this.lbledad = new System.Windows.Forms.Label();
            this.btnsalir = new System.Windows.Forms.Button();
            this.btnborrar = new System.Windows.Forms.Button();
            this.btnlimpiar = new System.Windows.Forms.Button();
            this.btngurdar = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.label8 = new System.Windows.Forms.Label();
            this.tabcontrol.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInv)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProducto)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBarcode)).BeginInit();
            this.SuspendLayout();
            // 
            // tabcontrol
            // 
            this.tabcontrol.Controls.Add(this.tabPage1);
            this.tabcontrol.Controls.Add(this.tabPage2);
            this.tabcontrol.Controls.Add(this.tabPage3);
            this.tabcontrol.Location = new System.Drawing.Point(2, 100);
            this.tabcontrol.Name = "tabcontrol";
            this.tabcontrol.SelectedIndex = 0;
            this.tabcontrol.Size = new System.Drawing.Size(1333, 586);
            this.tabcontrol.TabIndex = 59;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.BtnBuscar);
            this.tabPage1.Controls.Add(this.lblArticulo);
            this.tabPage1.Controls.Add(this.btnproducto);
            this.tabPage1.Controls.Add(this.label15);
            this.tabPage1.Controls.Add(this.txtArticulo);
            this.tabPage1.Controls.Add(this.dgvInv);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1325, 553);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Consulta Inventario";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // BtnBuscar
            // 
            this.BtnBuscar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.BtnBuscar.FlatAppearance.BorderSize = 0;
            this.BtnBuscar.Image = ((System.Drawing.Image)(resources.GetObject("BtnBuscar.Image")));
            this.BtnBuscar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BtnBuscar.Location = new System.Drawing.Point(964, 16);
            this.BtnBuscar.Name = "BtnBuscar";
            this.BtnBuscar.Size = new System.Drawing.Size(108, 89);
            this.BtnBuscar.TabIndex = 60;
            this.BtnBuscar.Text = "buscar";
            this.BtnBuscar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.BtnBuscar.UseVisualStyleBackColor = false;
            this.BtnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);
            // 
            // lblArticulo
            // 
            this.lblArticulo.BackColor = System.Drawing.Color.RoyalBlue;
            this.lblArticulo.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblArticulo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblArticulo.Location = new System.Drawing.Point(317, 62);
            this.lblArticulo.Name = "lblArticulo";
            this.lblArticulo.Size = new System.Drawing.Size(641, 43);
            this.lblArticulo.TabIndex = 62;
            this.lblArticulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnproducto
            // 
            this.btnproducto.FlatAppearance.BorderSize = 0;
            this.btnproducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnproducto.Image = ((System.Drawing.Image)(resources.GetObject("btnproducto.Image")));
            this.btnproducto.Location = new System.Drawing.Point(265, 62);
            this.btnproducto.Name = "btnproducto";
            this.btnproducto.Size = new System.Drawing.Size(46, 43);
            this.btnproducto.TabIndex = 61;
            this.btnproducto.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnproducto.UseVisualStyleBackColor = true;
            this.btnproducto.Click += new System.EventHandler(this.btnproducto_Click_1);
            // 
            // label15
            // 
            this.label15.BackColor = System.Drawing.Color.RoyalBlue;
            this.label15.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label15.Location = new System.Drawing.Point(8, 16);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(950, 43);
            this.label15.TabIndex = 60;
            this.label15.Text = "Codigo de producto / inventario";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtArticulo
            // 
            this.txtArticulo.Location = new System.Drawing.Point(7, 62);
            this.txtArticulo.Multiline = true;
            this.txtArticulo.Name = "txtArticulo";
            this.txtArticulo.Size = new System.Drawing.Size(252, 43);
            this.txtArticulo.TabIndex = 59;
            this.txtArticulo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtArticulo_KeyPress);
            this.txtArticulo.Leave += new System.EventHandler(this.txtArticulo_Leave);
            // 
            // dgvInv
            // 
            this.dgvInv.BackgroundColor = System.Drawing.Color.LightGray;
            this.dgvInv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInv.Location = new System.Drawing.Point(1, 109);
            this.dgvInv.Name = "dgvInv";
            this.dgvInv.RowHeadersWidth = 62;
            this.dgvInv.RowTemplate.Height = 28;
            this.dgvInv.Size = new System.Drawing.Size(1318, 435);
            this.dgvInv.TabIndex = 58;
            this.dgvInv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInv_CellContentClick);
            this.dgvInv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInv_CellDoubleClick);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnAlmacen);
            this.tabPage2.Controls.Add(this.btnDgv);
            this.tabPage2.Controls.Add(this.btnBorrarLn);
            this.tabPage2.Controls.Add(this.txtstock);
            this.tabPage2.Controls.Add(this.txtSucursal);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.lblSucursal);
            this.tabPage2.Controls.Add(this.btninsertar);
            this.tabPage2.Controls.Add(this.dgvAlm);
            this.tabPage2.Controls.Add(this.txtProducto);
            this.tabPage2.Controls.Add(this.txtName);
            this.tabPage2.Controls.Add(this.txtbarcode);
            this.tabPage2.Controls.Add(this.label20);
            this.tabPage2.Controls.Add(this.label24);
            this.tabPage2.Controls.Add(this.picProducto);
            this.tabPage2.Controls.Add(this.txtImpuesto);
            this.tabPage2.Controls.Add(this.txtcosto);
            this.tabPage2.Controls.Add(this.txtprecio);
            this.tabPage2.Controls.Add(this.txtExistencia);
            this.tabPage2.Controls.Add(this.label25);
            this.tabPage2.Controls.Add(this.label26);
            this.tabPage2.Controls.Add(this.label27);
            this.tabPage2.Controls.Add(this.label28);
            this.tabPage2.Controls.Add(this.label29);
            this.tabPage2.Controls.Add(this.label30);
            this.tabPage2.Controls.Add(this.label31);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1325, 553);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Registra";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnAlmacen
            // 
            this.btnAlmacen.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnAlmacen.FlatAppearance.BorderSize = 0;
            this.btnAlmacen.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.btnAlmacen.Location = new System.Drawing.Point(400, 358);
            this.btnAlmacen.Name = "btnAlmacen";
            this.btnAlmacen.Size = new System.Drawing.Size(30, 34);
            this.btnAlmacen.TabIndex = 151;
            this.btnAlmacen.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAlmacen.UseVisualStyleBackColor = false;
            this.btnAlmacen.Click += new System.EventHandler(this.btnAlmacen_Click);
            // 
            // btnDgv
            // 
            this.btnDgv.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnDgv.FlatAppearance.BorderSize = 0;
            this.btnDgv.Image = ((System.Drawing.Image)(resources.GetObject("btnDgv.Image")));
            this.btnDgv.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.btnDgv.Location = new System.Drawing.Point(1075, 407);
            this.btnDgv.Name = "btnDgv";
            this.btnDgv.Size = new System.Drawing.Size(83, 82);
            this.btnDgv.TabIndex = 150;
            this.btnDgv.Text = "Limpiar";
            this.btnDgv.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDgv.UseVisualStyleBackColor = false;
            this.btnDgv.Click += new System.EventHandler(this.btnDgv_Click);
            // 
            // btnBorrarLn
            // 
            this.btnBorrarLn.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnBorrarLn.FlatAppearance.BorderSize = 0;
            this.btnBorrarLn.Image = ((System.Drawing.Image)(resources.GetObject("btnBorrarLn.Image")));
            this.btnBorrarLn.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.btnBorrarLn.Location = new System.Drawing.Point(1075, 498);
            this.btnBorrarLn.Name = "btnBorrarLn";
            this.btnBorrarLn.Size = new System.Drawing.Size(83, 78);
            this.btnBorrarLn.TabIndex = 149;
            this.btnBorrarLn.Text = "Borrar";
            this.btnBorrarLn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnBorrarLn.UseVisualStyleBackColor = false;
            this.btnBorrarLn.Click += new System.EventHandler(this.btnBorrarLn_Click);
            // 
            // txtstock
            // 
            this.txtstock.Location = new System.Drawing.Point(937, 362);
            this.txtstock.Multiline = true;
            this.txtstock.Name = "txtstock";
            this.txtstock.Size = new System.Drawing.Size(123, 34);
            this.txtstock.TabIndex = 148;
            this.txtstock.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtstock_KeyPress);
            this.txtstock.Leave += new System.EventHandler(this.txtstock_Leave);
            // 
            // txtSucursal
            // 
            this.txtSucursal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSucursal.Location = new System.Drawing.Point(299, 358);
            this.txtSucursal.Multiline = true;
            this.txtSucursal.Name = "txtSucursal";
            this.txtSucursal.Size = new System.Drawing.Size(97, 34);
            this.txtSucursal.TabIndex = 147;
            this.txtSucursal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSucursal_KeyPress);
            this.txtSucursal.Leave += new System.EventHandler(this.txtSucursal_Leave);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label4.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(934, 314);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(126, 34);
            this.label4.TabIndex = 146;
            this.label4.Text = "Cantidad";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label3.CausesValidation = false;
            this.label3.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(299, 314);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(123, 34);
            this.label3.TabIndex = 145;
            this.label3.Text = "ID Sucursal";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblSucursal
            // 
            this.lblSucursal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblSucursal.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSucursal.Location = new System.Drawing.Point(431, 358);
            this.lblSucursal.Name = "lblSucursal";
            this.lblSucursal.Size = new System.Drawing.Size(497, 34);
            this.lblSucursal.TabIndex = 144;
            this.lblSucursal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btninsertar
            // 
            this.btninsertar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btninsertar.FlatAppearance.BorderSize = 0;
            this.btninsertar.Image = ((System.Drawing.Image)(resources.GetObject("btninsertar.Image")));
            this.btninsertar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btninsertar.Location = new System.Drawing.Point(1075, 314);
            this.btninsertar.Name = "btninsertar";
            this.btninsertar.Size = new System.Drawing.Size(83, 82);
            this.btninsertar.TabIndex = 60;
            this.btninsertar.Text = "Insertar";
            this.btninsertar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btninsertar.UseVisualStyleBackColor = false;
            this.btninsertar.Click += new System.EventHandler(this.btninsertar_Click);
            // 
            // dgvAlm
            // 
            this.dgvAlm.BackgroundColor = System.Drawing.Color.LightGray;
            this.dgvAlm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlm.Location = new System.Drawing.Point(299, 402);
            this.dgvAlm.Name = "dgvAlm";
            this.dgvAlm.RowHeadersWidth = 62;
            this.dgvAlm.RowTemplate.Height = 28;
            this.dgvAlm.Size = new System.Drawing.Size(761, 226);
            this.dgvAlm.TabIndex = 143;
            // 
            // txtProducto
            // 
            this.txtProducto.Location = new System.Drawing.Point(651, 27);
            this.txtProducto.Multiline = true;
            this.txtProducto.Name = "txtProducto";
            this.txtProducto.Size = new System.Drawing.Size(193, 34);
            this.txtProducto.TabIndex = 142;
            this.txtProducto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProducto_KeyPress);
            this.txtProducto.Leave += new System.EventHandler(this.txtProducto_Leave);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(651, 67);
            this.txtName.Multiline = true;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(409, 34);
            this.txtName.TabIndex = 141;
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            // 
            // txtbarcode
            // 
            this.txtbarcode.Location = new System.Drawing.Point(651, 277);
            this.txtbarcode.Multiline = true;
            this.txtbarcode.Name = "txtbarcode";
            this.txtbarcode.Size = new System.Drawing.Size(409, 31);
            this.txtbarcode.TabIndex = 139;
            this.txtbarcode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbarcode_KeyPress);
            // 
            // label20
            // 
            this.label20.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label20.CausesValidation = false;
            this.label20.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label20.Location = new System.Drawing.Point(428, 314);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(500, 34);
            this.label20.TabIndex = 136;
            this.label20.Text = "Nombre de sucursal";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label24
            // 
            this.label24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label24.CausesValidation = false;
            this.label24.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label24.Location = new System.Drawing.Point(299, 275);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(346, 34);
            this.label24.TabIndex = 132;
            this.label24.Text = "Codigo de Barra del Producto";
            this.label24.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // picProducto
            // 
            this.picProducto.Image = ((System.Drawing.Image)(resources.GetObject("picProducto.Image")));
            this.picProducto.Location = new System.Drawing.Point(20, 30);
            this.picProducto.Name = "picProducto";
            this.picProducto.Size = new System.Drawing.Size(245, 237);
            this.picProducto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProducto.TabIndex = 131;
            this.picProducto.TabStop = false;
            this.picProducto.Click += new System.EventHandler(this.picProducto_Click);
        
            // 
            // txtImpuesto
            // 
            this.txtImpuesto.Location = new System.Drawing.Point(651, 231);
            this.txtImpuesto.Multiline = true;
            this.txtImpuesto.Name = "txtImpuesto";
            this.txtImpuesto.Size = new System.Drawing.Size(193, 34);
            this.txtImpuesto.TabIndex = 130;
            this.txtImpuesto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtImpuesto_KeyPress);
            // 
            // txtcosto
            // 
            this.txtcosto.Location = new System.Drawing.Point(651, 146);
            this.txtcosto.Multiline = true;
            this.txtcosto.Name = "txtcosto";
            this.txtcosto.Size = new System.Drawing.Size(193, 34);
            this.txtcosto.TabIndex = 129;
            this.txtcosto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtcosto_KeyPress);
            // 
            // txtprecio
            // 
            this.txtprecio.Location = new System.Drawing.Point(651, 187);
            this.txtprecio.Multiline = true;
            this.txtprecio.Name = "txtprecio";
            this.txtprecio.Size = new System.Drawing.Size(193, 34);
            this.txtprecio.TabIndex = 128;
            this.txtprecio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtprecio_KeyPress);
            // 
            // txtExistencia
            // 
            this.txtExistencia.Location = new System.Drawing.Point(651, 106);
            this.txtExistencia.Multiline = true;
            this.txtExistencia.Name = "txtExistencia";
            this.txtExistencia.Size = new System.Drawing.Size(193, 34);
            this.txtExistencia.TabIndex = 127;
            this.txtExistencia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtExistencia_KeyPress);
            // 
            // label25
            // 
            this.label25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label25.CausesValidation = false;
            this.label25.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label25.Location = new System.Drawing.Point(299, 231);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(346, 34);
            this.label25.TabIndex = 126;
            this.label25.Text = "Impuesto IVA";
            this.label25.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label26
            // 
            this.label26.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label26.CausesValidation = false;
            this.label26.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label26.Location = new System.Drawing.Point(299, 146);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(346, 34);
            this.label26.TabIndex = 125;
            this.label26.Text = "costo del producto";
            this.label26.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label27
            // 
            this.label27.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label27.CausesValidation = false;
            this.label27.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label27.Location = new System.Drawing.Point(299, 67);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(346, 34);
            this.label27.TabIndex = 124;
            this.label27.Text = "Nombre del Producto";
            this.label27.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label28
            // 
            this.label28.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label28.CausesValidation = false;
            this.label28.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label28.Location = new System.Drawing.Point(299, 107);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(346, 34);
            this.label28.TabIndex = 123;
            this.label28.Text = "Cantidad en existencia";
            this.label28.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label29
            // 
            this.label29.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label29.CausesValidation = false;
            this.label29.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label29.Location = new System.Drawing.Point(299, 190);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(346, 34);
            this.label29.TabIndex = 122;
            this.label29.Text = "Precio de venta";
            this.label29.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.CausesValidation = false;
            this.label30.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label30.Location = new System.Drawing.Point(295, 77);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(94, 22);
            this.label30.TabIndex = 121;
            this.label30.Text = "label30";
            this.label30.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label31
            // 
            this.label31.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label31.CausesValidation = false;
            this.label31.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label31.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label31.Location = new System.Drawing.Point(299, 28);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(346, 34);
            this.label31.TabIndex = 120;
            this.label31.Text = "Codigo Intrno del Producto";
            this.label31.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.label1);
            this.tabPage3.Controls.Add(this.button1);
            this.tabPage3.Controls.Add(this.button2);
            this.tabPage3.Controls.Add(this.txtCopia);
            this.tabPage3.Controls.Add(this.picBarcode);
            this.tabPage3.Controls.Add(this.txtAltura);
            this.tabPage3.Controls.Add(this.lbledad);
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(1325, 553);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Busccode";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(40, 254);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(329, 34);
            this.label1.TabIndex = 111;
            this.label1.Text = "Cantidad de Copias a Imprimir";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.Location = new System.Drawing.Point(277, 305);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(159, 86);
            this.button1.TabIndex = 110;
            this.button1.Text = "Guardar";
            this.button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ControlLight;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button2.Location = new System.Drawing.Point(44, 305);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(159, 86);
            this.button2.TabIndex = 61;
            this.button2.Text = "Imprimir";
            this.button2.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // txtCopia
            // 
            this.txtCopia.Location = new System.Drawing.Point(375, 254);
            this.txtCopia.Multiline = true;
            this.txtCopia.Name = "txtCopia";
            this.txtCopia.Size = new System.Drawing.Size(61, 31);
            this.txtCopia.TabIndex = 109;
            // 
            // picBarcode
            // 
            this.picBarcode.Location = new System.Drawing.Point(44, 53);
            this.picBarcode.Name = "picBarcode";
            this.picBarcode.Size = new System.Drawing.Size(392, 131);
            this.picBarcode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBarcode.TabIndex = 101;
            this.picBarcode.TabStop = false;
            // 
            // txtAltura
            // 
            this.txtAltura.Location = new System.Drawing.Point(375, 208);
            this.txtAltura.Multiline = true;
            this.txtAltura.Name = "txtAltura";
            this.txtAltura.Size = new System.Drawing.Size(61, 34);
            this.txtAltura.TabIndex = 100;
            // 
            // lbledad
            // 
            this.lbledad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lbledad.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbledad.Location = new System.Drawing.Point(40, 208);
            this.lbledad.Name = "lbledad";
            this.lbledad.Size = new System.Drawing.Size(329, 34);
            this.lbledad.TabIndex = 95;
            this.lbledad.Text = "Tamano de las barras";
            this.lbledad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnsalir
            // 
            this.btnsalir.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnsalir.FlatAppearance.BorderSize = 0;
            this.btnsalir.Image = ((System.Drawing.Image)(resources.GetObject("btnsalir.Image")));
            this.btnsalir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnsalir.Location = new System.Drawing.Point(1178, 0);
            this.btnsalir.Name = "btnsalir";
            this.btnsalir.Size = new System.Drawing.Size(155, 94);
            this.btnsalir.TabIndex = 58;
            this.btnsalir.Text = "Exit";
            this.btnsalir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnsalir.UseVisualStyleBackColor = false;
            this.btnsalir.Click += new System.EventHandler(this.btnsalir_Click);
            // 
            // btnborrar
            // 
            this.btnborrar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnborrar.FlatAppearance.BorderSize = 0;
            this.btnborrar.Image = ((System.Drawing.Image)(resources.GetObject("btnborrar.Image")));
            this.btnborrar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnborrar.Location = new System.Drawing.Point(1014, 0);
            this.btnborrar.Name = "btnborrar";
            this.btnborrar.Size = new System.Drawing.Size(160, 94);
            this.btnborrar.TabIndex = 57;
            this.btnborrar.Text = "Borrar";
            this.btnborrar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnborrar.UseVisualStyleBackColor = false;
            this.btnborrar.Click += new System.EventHandler(this.btnborrar_Click_1);
            // 
            // btnlimpiar
            // 
            this.btnlimpiar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnlimpiar.FlatAppearance.BorderSize = 0;
            this.btnlimpiar.Image = ((System.Drawing.Image)(resources.GetObject("btnlimpiar.Image")));
            this.btnlimpiar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnlimpiar.Location = new System.Drawing.Point(838, 0);
            this.btnlimpiar.Name = "btnlimpiar";
            this.btnlimpiar.Size = new System.Drawing.Size(174, 94);
            this.btnlimpiar.TabIndex = 56;
            this.btnlimpiar.Text = "Limpiar";
            this.btnlimpiar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnlimpiar.UseVisualStyleBackColor = false;
            // 
            // btngurdar
            // 
            this.btngurdar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btngurdar.FlatAppearance.BorderSize = 0;
            this.btngurdar.Image = ((System.Drawing.Image)(resources.GetObject("btngurdar.Image")));
            this.btngurdar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btngurdar.Location = new System.Drawing.Point(655, 0);
            this.btngurdar.Name = "btngurdar";
            this.btngurdar.Size = new System.Drawing.Size(178, 97);
            this.btngurdar.TabIndex = 55;
            this.btngurdar.Text = "Guardar";
            this.btngurdar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btngurdar.UseVisualStyleBackColor = false;
            this.btngurdar.Click += new System.EventHandler(this.btngurdar_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.RoyalBlue;
            this.label8.Font = new System.Drawing.Font("Kristen ITC", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label8.Location = new System.Drawing.Point(1, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(648, 97);
            this.label8.TabIndex = 54;
            this.label8.Text = "Maestro de Producto";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1335, 686);
            this.Controls.Add(this.tabcontrol);
            this.Controls.Add(this.btnsalir);
            this.Controls.Add(this.btnborrar);
            this.Controls.Add(this.btnlimpiar);
            this.Controls.Add(this.btngurdar);
            this.Controls.Add(this.label8);
            this.Name = "FrmProducto";
            this.Text = "FrmProducto";
            this.Load += new System.EventHandler(this.FrmProducto_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmProducto_KeyDown);
            this.tabcontrol.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInv)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProducto)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBarcode)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabcontrol;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btnsalir;
        private System.Windows.Forms.Button btnborrar;
        private System.Windows.Forms.Button btnlimpiar;
        private System.Windows.Forms.Button btngurdar;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtArticulo;
        private System.Windows.Forms.DataGridView dgvInv;
        private System.Windows.Forms.TextBox txtCopia;
        private System.Windows.Forms.PictureBox picBarcode;
        private System.Windows.Forms.TextBox txtAltura;
        private System.Windows.Forms.Label lbledad;
        private System.Windows.Forms.Label lblArticulo;
        private System.Windows.Forms.Button btnproducto;
        private System.Windows.Forms.Button BtnBuscar;
        private System.Windows.Forms.TextBox txtProducto;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtbarcode;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.PictureBox picProducto;
        private System.Windows.Forms.TextBox txtImpuesto;
        private System.Windows.Forms.TextBox txtcosto;
        private System.Windows.Forms.TextBox txtprecio;
        private System.Windows.Forms.TextBox txtExistencia;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.DataGridView dgvAlm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSucursal;
        private System.Windows.Forms.Button btninsertar;
        private System.Windows.Forms.TextBox txtstock;
        private System.Windows.Forms.TextBox txtSucursal;
        private System.Windows.Forms.Button btnAlmacen;
        private System.Windows.Forms.Button btnDgv;
        private System.Windows.Forms.Button btnBorrarLn;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}