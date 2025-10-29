using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Login1.formularios;

namespace Login1
{
    public partial class frmMVTOS: Form
    {
        public frmMVTOS()
        {
            InitializeComponent();
            EstiloDgv();
        }

        string debito;
        string credito;
        string bcepend;
        
        double tDeb;
        double tCre;

        private void frmMVTOS_Load(object sender, EventArgs e)
        {
            this.Text = "Movimientos Cliente";
            this.KeyPreview = true;
        }

        private void frmMVTOS_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        private void EstiloDgv()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersVisible = true;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("Col00", "Tipo Doc");
            this.dgv.Columns.Add("Col01", "Documento");
            this.dgv.Columns.Add("Col02", "Aplicado");
            this.dgv.Columns.Add("Col03", "Fecha");
            this.dgv.Columns.Add("Col04", "Origen");
            this.dgv.Columns.Add("Col05", "Debito");
            this.dgv.Columns.Add("Col06", "Credito");
            this.dgv.Columns.Add("Col06", "Balance");

            DataGridViewColumn
            column = dgv.Columns[00]; column.Width = 050;
            column = dgv.Columns[01]; column.Width = 100;
            column = dgv.Columns[02]; column.Width = 100;
            column = dgv.Columns[03]; column.Width = 110;
            column = dgv.Columns[04]; column.Width = 120;
            column = dgv.Columns[05]; column.Width = 140;
            column = dgv.Columns[06]; column.Width = 140;
            column = dgv.Columns[07]; column.Width = 140;

            this.dgv.BorderStyle = BorderStyle.None;
            this.dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgv.BackgroundColor = Color.LightGray;

            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }
        private void BuscarMOvimientoCliente(string nmrCliente) 
        {
            string sQuery = "SELECT IDCLIENTE, FECHA, DOCUMENTO, APLICADO, ORIGEN, BCEPENDIENTE, MONTO " +
                    " FROM MVTOCTE " +
                    " WHERE IDCLIENTE ='" + nmrCliente +
                    "' AND ACTIVO = '1'";

            SqlConnection cxn = new SqlConnection(cnn.db); cxn.Open();
            SqlCommand cmd = new SqlCommand(sQuery, cxn);
            SqlDataReader rsd = cmd.ExecuteReader();

            while (rsd.Read())
            {
                dgv.Rows.Add();
                int xRows = dgv.Rows.Count - 1;

                debito = "";
                credito = "";
                bcepend = "";

                string origen = rsd["ORIGEN"].ToString();
                if (origen == "D")
                {
                    debito = rsd["MONTO"].ToString();
                    bcepend = rsd["BCEPENDIENTE"].ToString();
                }

                if (origen == "C")
                {
                    credito = rsd["MONTO"].ToString();
                    bcepend = "";
                }

                dgv[0, xRows].Value = rsd["TIPDOC"].ToString();
                dgv[1, xRows].Value = rsd["DOCUMENTO"].ToString();
                dgv[2, xRows].Value = rsd["APLICADO"].ToString();
                dgv[3, xRows].Value = rsd["FECHA"].ToString();
                dgv[4, xRows].Value = rsd["ORIGEN"].ToString();
                dgv[5, xRows].Value = debito;
                dgv[6, xRows].Value = credito;
                dgv[7, xRows].Value = bcepend;
            }

            TotalizarMovimientos();

        }

        private void TotalizarMovimientos()
        {
            lblBalance.Text = "";
            lblCredito.Text = "";
            lblDebito.Text = "";

            foreach (DataGridViewRow row in dgv.Rows)
            {
                double _debito = Convert.ToDouble(row.Cells[5].Value.ToString());
                double _credito = Convert.ToDouble(row.Cells[6].Value.ToString());

                tDeb = tDeb + _debito;
                tCre = tCre + _credito;
            }

            lblDebito.Text = tDeb.ToString();
            lblCredito.Text = tCre.ToString();

            lblBalance.Text = (tDeb - tCre).ToString();
        }

        private void txtCliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter) 
            {
                e.Handled = true;
                if (txtCliente.Text.Trim() != string.Empty)
                {
                    btnBuscar.Focus();
                }
            }
        }

        private void txtCliente_Leave(object sender, EventArgs e)
        {
            if (txtCliente.Text.Trim() != string.Empty)
            {
                lblNombre.Text = busco.BuscoNombreAlmacen(txtCliente.Text.Trim());

                BuscarMOvimientoCliente(txtCliente.Text.Trim());
            }
        }

        private void txtCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            { 
                btnVENCTE.Focus();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();  
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSeleccion.PerformClick();
        }

        private void btnSeleccion_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            { 
                string _origen = dgv.CurrentRow.Cells[4].Value.ToString();
                string _documn = dgv.CurrentRow.Cells[1].Value.ToString();

                if (_origen == "D")
                { 
                    frmFacturacion frm = new frmFacturacion(txtCliente.Text, _documn);
                    frm.ShowDialog();
                }

                if (_origen == "C")
                {
                    
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            lblBalance.Text = "";
            lblCredito.Text = "";
            lblDebito.Text = "";
            txtCliente.Text = "";
            lblNombre.Text = "";

        }
    }
}
