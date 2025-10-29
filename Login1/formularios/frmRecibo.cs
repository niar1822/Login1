using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Login1.formularios;
using PSC08;

namespace Login1
{
    public partial class frmRecibo : Form
    {
        public frmRecibo()
        {
            InitializeComponent();
            EstiloDataGridView();
        }

        string oldValue;
        string newValue;

        private void EstiloDataGridView()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersVisible = true;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("Col00", "Tipo");
            this.dgv.Columns.Add("Col01", "Documento");
            this.dgv.Columns.Add("Col02", "Fecha");
            this.dgv.Columns.Add("Col03", "Bce Pendiente");
            this.dgv.Columns.Add("Col04", "A Pagar");

            DataGridViewColumn
            column = dgv.Columns[00]; column.Width = 100;
            column = dgv.Columns[01]; column.Width = 150;
            column = dgv.Columns[02]; column.Width = 150;
            column = dgv.Columns[03]; column.Width = 150;
            column = dgv.Columns[04]; column.Width = 200;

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

        private void frmRecibo_Load(object sender, EventArgs e)
        {
            this.Text = "Recibo";
            this.KeyPreview = true;

            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
            string _recibo = busco.BuscoUltimoNumero("2");

            lblRecibo.Text = Convert.ToInt32(_recibo).ToString("D8");
        }

        private void frmRecibo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void txtCliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtCliente.Text.Trim() != string.Empty)
                {
                    txtValor.Focus();
                }

            }
        }


        private void txtCliente_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnVENCTE.PerformClick();
            }
        }

        private void txtCliente_Leave_1(object sender, EventArgs e)
        {
            if (txtCliente.Text.Trim() != string.Empty)
            {
                lblNombre.Text = busco.BuscaNombreCliente(txtCliente.Text);
                BuscarMovimientosCliente(txtCliente.Text);
            }
        }

        private void txtValor_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtValor.Text.Trim() != string.Empty)
                {
                    dgv.Focus();  // mueve el focus hacia adentro de la DatagridView
                }
            }
        }

        private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != 4)
            {
                return;
            }

            oldValue = (string)dgv[e.ColumnIndex, e.RowIndex].Value;
        }

        private void dgv_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.ColumnIndex != 4)
            {
                return;
            }

            newValue = (string)dgv[e.ColumnIndex, e.RowIndex].Value;

            if (newValue != string.Empty)
            {
                newValue = (string)dgv[4, e.RowIndex].Value;
                ActualizaTotalRecibido();
            }
            else
            {
                dgv[e.ColumnIndex, e.RowIndex].Value = oldValue;  // si presionaste ESC coloca el valor anterior
            }
        }

        private void BuscarMovimientosCliente(string nmrCliente)
        {
            string sQuery = "    SELECT IDCLIENTE, FECHA, DOCUMENTO, APLICADO, ORIGEN, MONTO, BCEPENDIENTE " +
                            "    FROM MVTOCTE " +
                            "    WHERE IDCLIENTE ='" + nmrCliente +
                            "'    AND ORIGEN ='D' " +
                            "    AND ACTIVO = '1' " +
                            "    ORDER BY FECHA, DOCUMENTO ASC";

            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(sQuery, cxn);
            SqlDataReader rsd = cmd.ExecuteReader();

            while (rsd.Read())
            {
                dgv.Rows.Add();
                int xRows = dgv.Rows.Count - 1;

                dgv[00, xRows].Value = rsd["TIPDOC"].ToString();
                dgv[01, xRows].Value = rsd["DOCUMENTO"].ToString();
                dgv[02, xRows].Value = rsd["FECHA"].ToString();
                dgv[03, xRows].Value = rsd["BCEPENDIENTE"].ToString();
                dgv[04, xRows].Value = "0";
            }
        }
        private void InsertaMvtoCliente()
        {
            string stQuery = "INSERT INTO MVTOCTE (IDCLIENTE, FECHA, DOCUMENTO, APLICADO, ORIGEN, MONTO, BCEPENDIENTE, TIPDOC ) " +
                             "VALUES ( @A1, @A2, @A3, @A4, @A5, @A6, @A7, @A8 )";

            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                string nmDoc = row.Cells[0].Value.ToString() ?? "";
                string nmPag = row.Cells[3].Value.ToString() ?? "";

                SqlCommand cmd = new SqlCommand(stQuery, cxn);
                cmd.Parameters.AddWithValue("@A1", txtCliente.Text);
                cmd.Parameters.AddWithValue("@A2", lblFecha.Text);
                cmd.Parameters.AddWithValue("@A3", nmDoc);  // AQUÍ SE COLOCA EL DOCUMENTO ORIGEN DÉBITO
                cmd.Parameters.AddWithValue("@A4", lblRecibo.Text);
                cmd.Parameters.AddWithValue("@A5", "C");
                cmd.Parameters.AddWithValue("@A6", nmPag);
                cmd.Parameters.AddWithValue("@A7", "0");
                cmd.Parameters.AddWithValue("@A8", "RC");

                cmd.ExecuteNonQuery();
                cmd.Dispose();

                ActualizaBalanceDocumento(txtCliente.Text, nmDoc, nmPag);
                CambiarEstatusDocumento(txtCliente.Text, nmDoc);
            }

            ActualizaTotalRecibidoUltimoSecuenciaRecibido(lblRecibo.Text);
        }
        private void ActualizaTotalRecibidoUltimoSecuenciaRecibido(string numsecuencia)
        {
            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE SECUENCIAS " +
                                            "   SET CONTADOR = '" + numsecuencia +
                                            "' FROM SECUENCIAS " +
                                            " WHERE ID = '2'", cxn);
            cmd.ExecuteNonQuery();
            cxn.Close();

        }
        private void ActualizaTotalRecibido()
        {

            lblTotal.Text = "";

            foreach (DataGridViewRow row in dgv.Rows)
            {
                double aBono = Convert.ToDouble(row.Cells[4].Value.ToString());
                double nTotal = aBono;

                lblTotal.Text = nTotal.ToString();
            }
        }
        private void ActualizaBalanceDocumento(string nmrCliente, string nmrDocu, string nmrPago)
        {
            string stQuery = "UPDATE MVTOCTE " +
                             "    SET BCEPENDIENTE = BCEPENDIENTE - " + nmrPago +
                             "   FROM MVTOCTE " +
                             "  WHERE IDCLIENTE =  '" + nmrCliente +
                             "'   AND DOCUMENTO =  '" + nmrDocu +
                             "'   AND ORIGEN = 'D'";
            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(stQuery, cxn);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (lblTotal.Text.Trim() == txtValor.Text.Trim())
            {
                InsertaMvtoCliente();

                borrarTablasReporte(); 

                LlenarReciboHeaderReporte();
                LlanaReciboDetailsReporte();

                frmRPT000 frm = new frmRPT000(@"C:\Users\nasse\source\repos\Login1\ITLA\rptRecibos:rpt", "Recibo");
                btnLimpiar.PerformClick();
            }
            else
            {
                MessageBox.Show("Tenemos diferencia sobre el monto recibido y el pagado", "ITLA", MessageBoxButtons.OK, MessageBoxIcon.Information);              
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnVENCTE_Click(object sender, EventArgs e)
        {
            frmVENCTE frm = new frmVENCTE();
            frm.Show();

            if (frm.EData == true)
            {
                txtCliente.Text = frm.var1;
                lblNombre.Text = frm.var2;

                BuscarMovimientosCliente(txtCliente.Text);

            }
        }
        private void LimpiarFormulario()
        {

            txtCliente.Clear();
            lblNombre.Text = "";

            lblTotal.Text = "";

            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            lblRecibo.Text = busco.BuscoUltimoNumero("1");
            lblFecha.Text = DateTime.Now.ToString("ddMMyyyy");
        }
        private void CambiarEstatusDocumento(string nmrCliente, string nmrDoc)
        {

        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            txtCliente.Focus();
        }
        private void borrarTablasReporte()
        {
            string _rxs = "S";

            if (_rxs == "S")
            {
                string stQuery = "BEGIN TRAN; DELETE FROM reciboHeader; COMNIT TRAN;";
                OleDbConnection cxn = new OleDbConnection(cnn.ac);
                cxn.Open();
                OleDbCommand cmd = new OleDbCommand(stQuery, cxn);

                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            if (_rxs == "S")
            {
                string stQuery = "BEGIN TRAN; DELETE FROM MVTOcte; COMNIT TRAN;";
                OleDbConnection cxn = new OleDbConnection(cnn.ac);
                cxn.Open();
                OleDbCommand cmd = new OleDbCommand(stQuery, cxn);

                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
        }
        private void LlanaReciboDetailsReporte()
        {
            string stQuery = "INSERT INTO MVTOCTE (IDCLIENTE, FECHA, DOCUMENTO, APLICADO, ORIGEN, MONTO BCEPENDIENTE, TIPODOC ) " +
                    "VALUES (@A1, @A2, @A3, @A4, @A5, @A6, @A7, @A8)";

            OleDbConnection cxn = new OleDbConnection(cnn.ac);
            cxn.Open();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                string nmDoc = row.Cells[0].Value.ToString() ?? "";
                string nmPag = row.Cells[3].Value.ToString() ?? "";

                OleDbCommand cmd = new OleDbCommand(stQuery, cxn);
                cmd.Parameters.AddWithValue("@A1", txtCliente.Text);
                cmd.Parameters.AddWithValue("@A2", lblFecha.Text);
                cmd.Parameters.AddWithValue("@A3", nmDoc);  // AQUÍ SE COLOCA EL DOCUMENTO ORIGEN DÉBITO
                cmd.Parameters.AddWithValue("@A4", lblRecibo.Text);
                cmd.Parameters.AddWithValue("@A5", "C");
                cmd.Parameters.AddWithValue("@A6", nmPag);
                cmd.Parameters.AddWithValue("@A7", "0");
                cmd.Parameters.AddWithValue("@A8", "RC");

                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
        }
        private void LlenarReciboHeaderReporte()
        {
            string stQuery = "INSERT INTO reciboHeader (RECIBO, CLIENTE, NOMBRE, FECHA, MONTO ) " +
                    "VALUES (@A1, @A2, @A3, @A4, @A5 )";
            OleDbConnection cxn = new OleDbConnection(cnn.ac);
            cxn.Open();
            OleDbCommand cmd = new OleDbCommand(stQuery, cxn);
            cmd.Parameters.AddWithValue("@A1", lblRecibo);
            cmd.Parameters.AddWithValue("@A2", txtCliente);
            cmd.Parameters.AddWithValue("@A3", lblNombre);
            cmd.Parameters.AddWithValue("@A4", lblFecha);
            cmd.Parameters.AddWithValue("@A5", txtValor);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
        }
    }
}
