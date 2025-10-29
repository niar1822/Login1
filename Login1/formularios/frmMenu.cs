using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Login1.formularios;

namespace Login1
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            this.KeyPreview = false;
            this.Text = "Menu";
        }

        private void usuaioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frmuser frm = new Frmuser();
            frm.Show();
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formclientecs frm = new Formclientecs();
            frm.Show();
        }

        private void frmMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        }

        private void productoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmProducto frmProducto = new FrmProducto();
            frmProducto.Show();
        }

        private void facturaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFacturacion frmfactura = new frmFacturacion("","");
            frmfactura.Show();
        }

        private void reciboToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRecibo frm = new frmRecibo();
            frm.Show();
        }

        private void movimientosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMVTOS frm = new frmMVTOS();
            frm.Show();
        }
    }
}
