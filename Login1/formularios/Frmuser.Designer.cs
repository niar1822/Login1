using System.Windows.Forms;

namespace Login1
{
    partial class Frmuser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frmuser));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbledad = new System.Windows.Forms.Label();
            this.lblpuesto = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtusuario = new System.Windows.Forms.TextBox();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.txtcorreo = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.txtpassword = new System.Windows.Forms.TextBox();
            this.txtfecha = new System.Windows.Forms.TextBox();
            this.btngurdar = new System.Windows.Forms.Button();
            this.btnlimpiar = new System.Windows.Forms.Button();
            this.btnborrar = new System.Windows.Forms.Button();
            this.btnsalir = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnconusr = new System.Windows.Forms.Button();
            this.btnconpost = new System.Windows.Forms.Button();
            this.txtpuesto = new System.Windows.Forms.TextBox();
            this.button7 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label1.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(262, 147);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(279, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "usuario";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(258, 196);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "label2";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label3.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(262, 266);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(279, 34);
            this.label3.TabIndex = 2;
            this.label3.Text = "password";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label4.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(262, 226);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(279, 34);
            this.label4.TabIndex = 3;
            this.label4.Text = "Correo electronico";
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(262, 186);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(279, 34);
            this.label5.TabIndex = 4;
            this.label5.Text = "Nombre completo";
            // 
            // lbledad
            // 
            this.lbledad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lbledad.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbledad.Location = new System.Drawing.Point(262, 351);
            this.lbledad.Name = "lbledad";
            this.lbledad.Size = new System.Drawing.Size(279, 34);
            this.lbledad.TabIndex = 5;
            this.lbledad.Text = "Fecha de nacimirnto";
            // 
            // lblpuesto
            // 
            this.lblpuesto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblpuesto.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpuesto.Location = new System.Drawing.Point(262, 307);
            this.lblpuesto.Name = "lblpuesto";
            this.lblpuesto.Size = new System.Drawing.Size(279, 34);
            this.lblpuesto.TabIndex = 6;
            this.lblpuesto.Text = "Puesto de trabajo";
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.RoyalBlue;
            this.label8.Font = new System.Drawing.Font("Kristen ITC", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.label8.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label8.Location = new System.Drawing.Point(1, 2);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(540, 97);
            this.label8.TabIndex = 7;
            this.label8.Text = "Maestro de usuario";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // openFileDialog1
            // 
            // 
            // txtusuario
            // 
            this.txtusuario.Location = new System.Drawing.Point(547, 150);
            this.txtusuario.Multiline = true;
            this.txtusuario.Name = "txtusuario";
            this.txtusuario.Size = new System.Drawing.Size(193, 31);
            this.txtusuario.TabIndex = 8;
            this.txtusuario.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtusuario_KeyDown);
            this.txtusuario.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtusuario_KeyPress);
            this.txtusuario.Leave += new System.EventHandler(this.txtusuario_Leave);
            // 
            // txtnombre
            // 
            this.txtnombre.Location = new System.Drawing.Point(547, 185);
            this.txtnombre.Multiline = true;
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(385, 34);
            this.txtnombre.TabIndex = 9;
            this.txtnombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnombre_KeyPress);
            // 
            // txtcorreo
            // 
            this.txtcorreo.Location = new System.Drawing.Point(547, 226);
            this.txtcorreo.Multiline = true;
            this.txtcorreo.Name = "txtcorreo";
            this.txtcorreo.Size = new System.Drawing.Size(385, 34);
            this.txtcorreo.TabIndex = 10;
            this.txtcorreo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtcorreo_KeyPress);
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(547, 307);
            this.textBox4.Multiline = true;
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(88, 34);
            this.textBox4.TabIndex = 11;
            // 
            // txtpassword
            // 
            this.txtpassword.Location = new System.Drawing.Point(547, 266);
            this.txtpassword.Multiline = true;
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.Size = new System.Drawing.Size(193, 34);
            this.txtpassword.TabIndex = 12;
            this.txtpassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtpassword_KeyPress);
            // 
            // txtfecha
            // 
            this.txtfecha.Location = new System.Drawing.Point(547, 351);
            this.txtfecha.Multiline = true;
            this.txtfecha.Name = "txtfecha";
            this.txtfecha.Size = new System.Drawing.Size(193, 34);
            this.txtfecha.TabIndex = 13;
            this.txtfecha.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtfecha_KeyPress);
            // 
            // btngurdar
            // 
            this.btngurdar.FlatAppearance.BorderSize = 0;
            this.btngurdar.Image = ((System.Drawing.Image)(resources.GetObject("btngurdar.Image")));
            this.btngurdar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btngurdar.Location = new System.Drawing.Point(544, 2);
            this.btngurdar.Name = "btngurdar";
            this.btngurdar.Size = new System.Drawing.Size(115, 97);
            this.btngurdar.TabIndex = 14;
            this.btngurdar.Text = "Guardar";
            this.btngurdar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btngurdar.UseVisualStyleBackColor = true;
            this.btngurdar.Click += new System.EventHandler(this.btngurdar_Click);
            // 
            // btnlimpiar
            // 
            this.btnlimpiar.FlatAppearance.BorderSize = 0;
            this.btnlimpiar.Image = ((System.Drawing.Image)(resources.GetObject("btnlimpiar.Image")));
            this.btnlimpiar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnlimpiar.Location = new System.Drawing.Point(658, 2);
            this.btnlimpiar.Name = "btnlimpiar";
            this.btnlimpiar.Size = new System.Drawing.Size(107, 97);
            this.btnlimpiar.TabIndex = 15;
            this.btnlimpiar.Text = "Limpiar";
            this.btnlimpiar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnlimpiar.UseVisualStyleBackColor = true;
            this.btnlimpiar.Click += new System.EventHandler(this.btnlimpiar_Click);
            // 
            // btnborrar
            // 
            this.btnborrar.FlatAppearance.BorderSize = 0;
            this.btnborrar.Image = ((System.Drawing.Image)(resources.GetObject("btnborrar.Image")));
            this.btnborrar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnborrar.Location = new System.Drawing.Point(763, 2);
            this.btnborrar.Name = "btnborrar";
            this.btnborrar.Size = new System.Drawing.Size(107, 97);
            this.btnborrar.TabIndex = 16;
            this.btnborrar.Text = "Borrar";
            this.btnborrar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnborrar.UseVisualStyleBackColor = true;
            // 
            // btnsalir
            // 
            this.btnsalir.FlatAppearance.BorderSize = 0;
            this.btnsalir.Image = ((System.Drawing.Image)(resources.GetObject("btnsalir.Image")));
            this.btnsalir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnsalir.Location = new System.Drawing.Point(868, 2);
            this.btnsalir.Name = "btnsalir";
            this.btnsalir.Size = new System.Drawing.Size(107, 97);
            this.btnsalir.TabIndex = 17;
            this.btnsalir.Text = "Exit";
            this.btnsalir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnsalir.UseVisualStyleBackColor = true;
            this.btnsalir.Click += new System.EventHandler(this.btnsalir_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(6, 147);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(245, 235);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // btnconusr
            // 
            this.btnconusr.FlatAppearance.BorderSize = 0;
            this.btnconusr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnconusr.Image = ((System.Drawing.Image)(resources.GetObject("btnconusr.Image")));
            this.btnconusr.Location = new System.Drawing.Point(745, 149);
            this.btnconusr.Name = "btnconusr";
            this.btnconusr.Size = new System.Drawing.Size(32, 31);
            this.btnconusr.TabIndex = 19;
            this.btnconusr.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnconusr.UseMnemonic = false;
            this.btnconusr.UseVisualStyleBackColor = true;
            this.btnconusr.Click += new System.EventHandler(this.btnconusr_Click);
            // 
            // btnconpost
            // 
            this.btnconpost.FlatAppearance.BorderSize = 0;
            this.btnconpost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnconpost.Image = ((System.Drawing.Image)(resources.GetObject("btnconpost.Image")));
            this.btnconpost.Location = new System.Drawing.Point(640, 309);
            this.btnconpost.Name = "btnconpost";
            this.btnconpost.Size = new System.Drawing.Size(32, 34);
            this.btnconpost.TabIndex = 20;
            this.btnconpost.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnconpost.UseVisualStyleBackColor = true;
            // 
            // txtpuesto
            // 
            this.txtpuesto.Location = new System.Drawing.Point(696, 307);
            this.txtpuesto.Multiline = true;
            this.txtpuesto.Name = "txtpuesto";
            this.txtpuesto.Size = new System.Drawing.Size(239, 35);
            this.txtpuesto.TabIndex = 21;
            this.txtpuesto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpuesto_KeyDown);
            this.txtpuesto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtpuesto_KeyPress);
            this.txtpuesto.Leave += new System.EventHandler(this.txtpuesto_Leave);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button7.FlatAppearance.BorderSize = 0;
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button7.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button7.Location = new System.Drawing.Point(746, 351);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(50, 34);
            this.button7.TabIndex = 22;
            this.button7.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button7.UseVisualStyleBackColor = false;
            // 
            // Frmuser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(986, 444);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.txtpuesto);
            this.Controls.Add(this.btnconpost);
            this.Controls.Add(this.btnconusr);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnsalir);
            this.Controls.Add(this.btnborrar);
            this.Controls.Add(this.btnlimpiar);
            this.Controls.Add(this.btngurdar);
            this.Controls.Add(this.txtfecha);
            this.Controls.Add(this.txtpassword);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.txtcorreo);
            this.Controls.Add(this.txtnombre);
            this.Controls.Add(this.txtusuario);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblpuesto);
            this.Controls.Add(this.lbledad);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Frmuser";
            this.Text = "Formulario";
            this.Load += new System.EventHandler(this.Frmuser_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Frmuser_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbledad;
        private System.Windows.Forms.Label lblpuesto;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtusuario;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.TextBox txtcorreo;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.TextBox txtfecha;
        private System.Windows.Forms.Button btngurdar;
        private System.Windows.Forms.Button btnlimpiar;
        private System.Windows.Forms.Button btnborrar;
        private System.Windows.Forms.Button btnsalir;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnconusr;
        private System.Windows.Forms.Button btnconpost;

        public OpenFileDialog openFileDialog1 { get; private set; }

        private System.Windows.Forms.TextBox txtpuesto;
        private System.Windows.Forms.Button button7;
    }
}