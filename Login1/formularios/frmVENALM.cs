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
using Login1;

namespace Login1.formularios
{
    public partial class frmVENALM: Form
    {
        public frmVENALM()
        {
            InitializeComponent();
            EstiloDataGridView();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarDatos(txtBuscar.Text);
        }

        public Boolean EData;
        public string var1;
        public string var2;

        private void BuscarDatos(string buscar)
        {
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            EData = false;
            string miQuery = "    SELECT T1.IDPRODUCTO, " +
                             "           T1.IDALMACEN, " +
                             "           T3.DESCRIPCION, " +
                             "           T1.STOCK, " +
                             "           T1.REORDEN, " +
                             "           T2.NOMBREALMACEN " +
                             "       FROM ALMACENSTOCK T1 " +
                             "INNER JOIN ALMACENES T2 ON T1.IDALMACEN = T2.IDALMACEN " +
                             "INNER JOIN PRODUCTOS T3 ON T1.IDPRODUCTO = T3.IDPRODUCTO " +
                             "     WHERE T2.NOMBREALMACEN LIKE '%" + buscar + "%' ORDER BY NOMBREALMACEN ASC ";

            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(miQuery, cxn);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                this.dgv.Rows.Add();
                int xrows = dgv.Rows.Count - 1;

                dgv[0, xrows].Value = dr["IDALMACEN"].ToString();
                dgv[1, xrows].Value = dr["NOMBREALMACEN"].ToString();
                dgv[2, xrows].Value = dr["IDPRODUCTO"].ToString();
                dgv[3, xrows].Value = dr["DESCRIPCION"].ToString();
                dgv[4, xrows].Value = dr["STOCK"].ToString();
            }

            cmd.Dispose();
            cxn.Close();
        }

        private void EstiloDataGridView()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersVisible = true;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("Col00", "ALMACEN");
            this.dgv.Columns.Add("Col01", "NOMBRE ALMACEN");
            this.dgv.Columns.Add("Col02", "ARTICULO");
            this.dgv.Columns.Add("Col03", "NOMBRE ARTICULO");
            this.dgv.Columns.Add("Col04", "STOCK");

            DataGridViewColumn
            column = dgv.Columns[00]; column.Width = 100;
            column = dgv.Columns[01]; column.Width = 200;
            column = dgv.Columns[02]; column.Width = 100;
            column = dgv.Columns[03]; column.Width = 200;
            column = dgv.Columns[04]; column.Width = 100;


            this.dgv.BorderStyle = BorderStyle.FixedSingle;
            this.dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgv.BackgroundColor = Color.LightGray;

            this.dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }


        private void btnlimpiar_Click_1(object sender, EventArgs e)
        {
            // Limpar el DataGreiView
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            EData = false;
        }

        private void btnSeleccionar_Click_1(object sender, EventArgs e)
        {
            if (dgv.Rows.Count > 0)
            {
                EData = true;
                var1 = dgv.CurrentRow.Cells[0].Value.ToString();
                var2 = dgv.CurrentRow.Cells[2].Value.ToString();


                this.Close();
            }
        }

        private void frmVENALM_Load_1(object sender, EventArgs e)
        {
            this.Text = "Consutas";
            this.KeyPreview = true;
            EData = false;
        }

        private void btnBuscar_Leave(object sender, EventArgs e)
        {
            BuscarDatos(txtBuscar.Text);
        }

        private void frmVENALM_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                this.Close();
            }
        }

        private void txtBuscar_TextChanged_1(object sender, EventArgs e)
        {
            
        }

        private void txtBuscar_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtBuscar.Text.Trim() != string.Empty)
                {
                    btnBuscar.Focus();
                }
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSeleccionar.PerformClick();
        }
    }
}
