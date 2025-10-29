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
using System.Xml.Linq;
using Login1.formularios;
using Login1;
using System.Data.OleDb;
using PSC08;

namespace Login1.formularios
{
    public partial class frmFacturacion: Form
    {
        public frmFacturacion(string _account, string _invoice)
        {
            InitializeComponent();
            EstiloDataGridView();

            account = _account;
            invoice = _invoice;
        }

        bool EData = false;
        private void frmFacturacion_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.Text = "Facturacion";
            lblAlmacen.Text = "01";

            lblFactura.Text = busco.BuscoUltimoNumero("1");

            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");

            ExisteData = false;
        }

        string account;
        string invoice;

        double zImpuesto;
        double zTotal;
        double zSubtotal;
        double lnImpuesto;
        double nmCant;
        double nmPrec;



        Boolean ExisteData;


        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            LimpiarFormulario();
            txtCliente.Focus();
        }

        private void btnSalir_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (lblTotal.Text.Trim() != string.Empty)
            { 
                
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (lblTotal.Text.Trim() != string.Empty)
            {
                if (ExisteData == true) 
                {
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        string nmArt = row.Cells[0].Value.ToString() ?? "";
                        string nmCan = row.Cells[2].Value.ToString() ?? "";

                        AumentaInventario(nmArt, nmCan);
                    }
                    BorrarData(lblFactura.Text);
                }
            }
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {

        }


        private void txtCliente_Leave_1(object sender, EventArgs e)
        {

        }

        private void txtCliente_KeyPress_1(object sender, KeyPressEventArgs e)
        {

        }
        private void txtCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                frmVENCTE frm = new frmVENCTE();
                frm.Show();
            }
        }


        private void BorrarLinea()
        {
            int CuantasLineastengo = Convert.ToInt32(dgv.RowCount);
            if (CuantasLineastengo == 1)
            {
                dgv.Rows.RemoveAt(dgv.RowCount - 1);
            }
            else
            {
                dgv.Rows.Remove(dgv.CurrentRow);
            }
        }

        private void CalcularLineaDetalle()
        {
            nmCant = 0;
            nmPrec = 0;

            nmCant = Convert.ToDouble(txtCantidad.Text);
            nmPrec = Convert.ToDouble(lblPrecio.Text);

            if (nmCant > 0)
            {
                double total = nmPrec + nmCant;

                lblImpuestoLn.Text = (total * lnImpuesto).ToString();

                lblTotalLn.Text = total.ToString();
            }
        }

        private void InsertarLinea()
        {
            dgv.Rows.Add();
            int xRows = dgv.Rows.Count - 1;

            dgv[00, xRows].Value = txtArticulo.Text;
            dgv[01, xRows].Value = lblArticulo.Text;
            dgv[02, xRows].Value = txtCantidad.Text;
            dgv[03, xRows].Value = lblPrecio.Text;
            dgv[04, xRows].Value = lblImpuestoLn.Text;
            dgv[05, xRows].Value = lblTotalLn.Text;
            dgv[06, xRows].Value = lblAlmacen.Text;
        }

        private void limpiarDetalle()
        {
            txtCliente.Clear();
            txtArticulo.Clear();  
            lblArticulo.Text = "";
            txtCantidad.Clear();
            lblPrecio.Text = "";
            lblImpuestoLn.Text = "";
            lblTotalLn.Text = "";
        }

        private void LimpiarFormulario()
        {
            ExisteData = false;
            txtCliente.Clear();
            lblNombre.Text = "";

            lblSubtotal.Text = "";
            lblImpuesto.Text = "";
            lblTotal.Text = "";

            limpiarDetalle();

            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            lblFactura.Text = busco.BuscoUltimoNumero("1");
            lblFecha.Text = DateTime.Now.ToString("ddMMyyyy");
        }



        private void BuscarProducto(string producto)
        {
            string miQuery = "    SELECT T2.IDALMACEN, T1.IDPRODUCTO, T1.DESCRIPCION, T1.PRECIO, T1.IMPUESTO, T1.STOCK, T2.STOCK AS EXISTENCIA " +
                              "        FROM PRODUCTOS T1 " +
                              " INNER JOIN ALMACENSTOCK T2 ON T1.IDPRODUCTO = T2.IDPRODUCTO" +
                              "      WHERE T1.IDPRODUCTO = @A1 " +
                              "         AND T1.ESTATUS   = 1 " +
                              "         AND T2.IDALMACEN ='" + lblAlmacen.Text + "'";

            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(miQuery, cxn);
            cmd.Parameters.AddWithValue("@A1", producto);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                limpiarDetalle();
                txtArticulo.Text = dr["IDPRODUCTO"].ToString();
                lblArticulo.Text = dr["DESCRIPCION"].ToString();
                lblPrecio.Text = dr["PRECIO"].ToString();
                lblAlmacen.Text = dr["IDALMACEN"].ToString();
                lnImpuesto = Convert.ToDouble(dr["IMPUESTO"].ToString());

            }
        }

    
        private void BuscarFactura(string nmrFactura)
        {
            ExisteData = false;
            SqlConnection cnx = new SqlConnection(cnn.db); cnx.Open();
            string tQuery = "    SELECT A.FACTURA, " +
                            "           A.CLIENTE, " +
                            "           A.NOMBRE,  " +
                            "           A.FECHA,   " +
                            "           A.SUBTOTAL, " +
                            "           A.IMPUESTO, " +
                            "           A.MONTOFACTURADO " +
                            "       FROM HFACTURA A " +
                            "    INNER JOIN CLIENTES B ON A.CLIENTE = B.IDCLIENTES" +
                            "       WHERE A.FACTURA ='" + nmrFactura +
                            "'        AND A.ACTIVO ='1'";

            SqlCommand cmd = new SqlCommand(tQuery, cnx);
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                ExisteData = true;

                lblFactura.Text = Convert.ToString(rdr["FACTURA"]);
                txtCliente.Text = Convert.ToString(rdr["CLIENTE"]);
                lblNombre.Text = Convert.ToString(rdr["NOMBRE"]);
                lblFecha.Text = Convert.ToString(rdr["FECHA"]);
                lblSubtotal.Text = Convert.ToString(rdr["SUBTOTAL"]);
                lblImpuesto.Text = Convert.ToString(rdr["IMPUESTO"]);
                lblTotal.Text = Convert.ToString(rdr["MONTOFACTURADO"]);

                BuscarDetalle(nmrFactura);
                TotalizarFactura();
            }

        }
        private void TotalizarFactura()
        {
            zImpuesto = 0;
            zSubtotal = 0;
            zTotal = 0;

            lblSubtotal.Text = "";
            lblImpuesto.Text = "";
            lblTotal.Text = "";

            foreach (DataGridViewRow row in dgv.Rows) // Recorre la grilla desde la primera línea hasta la última
            {
                double nimpuesto = row.Cells[4].Value != null ? Convert.ToDouble(row.Cells[4].Value.ToString()) : 0;
                double nSubtotal = row.Cells[5].Value != null ? Convert.ToDouble(row.Cells[5].Value.ToString()) : 0;

                zImpuesto += nimpuesto;
                zSubtotal += nSubtotal;
            }

            zTotal = zSubtotal + zImpuesto;

            lblSubtotal.Text = zSubtotal.ToString();
            lblImpuesto.Text = zImpuesto.ToString();
            lblTotal.Text = zTotal.ToString();
        }
        private void BorrarData(string numFactura)
        {
            if (ExisteData == true)
            {
                DialogResult = DialogResult = MessageBox.Show("Deseas Borrar ?", "itla", MessageBoxButtons.YesNo);
                if (DialogResult == DialogResult.Yes)
                {
                    SqlConnection cns = new SqlConnection(cnn.db); cns.Open();
                    string ssQuery = "DELETE FROM HFACTURA WHERE FACTURA='" + numFactura + "'";
                    SqlCommand cms = new SqlCommand(ssQuery, cns);
                    cms.ExecuteNonQuery();

                    SqlConnection cnx = new SqlConnection(cnn.db); cnx.Open();
                    string tsQuery = "DELETE FROM DFACTURA WHERE FACTURA ='" + numFactura + "'";
                    SqlCommand cmd = new SqlCommand(tsQuery, cnx);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void EstiloDataGridView()
        {
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ColumnHeadersVisible = false;
            this.dgv.RowHeadersVisible = false;

            this.dgv.Columns.Add("Col00", "");
            this.dgv.Columns.Add("Col01", "");
            this.dgv.Columns.Add("Col02", "");
            this.dgv.Columns.Add("Col03", "");
            this.dgv.Columns.Add("Col04", "");
            this.dgv.Columns.Add("Col05", "");
            this.dgv.Columns.Add("Col06", "");


            DataGridViewColumn
            column = dgv.Columns[00]; column.Width = 100;
            column = dgv.Columns[01]; column.Width = 420;
            column = dgv.Columns[02]; column.Width = 100;
            column = dgv.Columns[03]; column.Width = 100;
            column = dgv.Columns[04]; column.Width = 100;
            column = dgv.Columns[05]; column.Width = 100;
            column = dgv.Columns[06]; column.Width = 0;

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

        private void BuscarDetalle(string nmrFactura)
        {
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            SqlConnection cnx = new SqlConnection(cnn.db); cnx.Open();
            string tsQuery = "    SELECT A.FACTURA, " +
                             "           A.SEC, " +
                             "           A.ARTICULO, " +
                             "           A.DESCRIPCION, " +
                             "           A.CANTIDAD, " +
                             "           A.PRECIOVENTA, " +
                             "           A.IMPUESTO, " +
                             "           A.MONTOPORLINEA " +
                             "       FROM DFACTURA A " +
                             "     INNER JOIN PRODUCTOS B ON A.ARTICULO = B.ITEM" +
                             "       WHERE A.FACTURA ='" + nmrFactura + "'";

            SqlCommand cmd = new SqlCommand(tsQuery, cnx);
            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                dgv.Rows.Add();
                int xRows = dgv.Rows.Count - 1;
                dgv[0, xRows].Value = Convert.ToString(rdr["ARTICULO"]);
                dgv[1, xRows].Value = Convert.ToString(rdr["DESCRIPCION"]);
                dgv[2, xRows].Value = Convert.ToString(rdr["CANTIDAD"]);
                dgv[3, xRows].Value = Convert.ToString(rdr["PRECIOVENTA"]);
                dgv[4, xRows].Value = Convert.ToString(rdr["IMPUESTO"]);
                dgv[5, xRows].Value = Convert.ToString(rdr["MONTOPORLINEA"]);
            }

        }
        private void ActualizaUltimoSecuenciaFactura(string numSecuencia)
        {
            SqlConnection cxn = new SqlConnection(cnn.db); cxn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE SECUENCIAS " +
                                            "  SET CONTADOR ='" + numSecuencia +
                                            "' FROM SECUENCIAS " +
                                            " WHERE ID ='1'", cxn);
        }

        private void ActualizaBalanceCliente(string numCliente, string TotalFacturaCliente)
        {
            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE CLIENTES " +
                                            "   SET BALANCEPENDIENTE = BALANCEPENDIENTE + " + TotalFacturaCliente +
                                            "  FROM CLIENTES " +
                                            " WHERE IDCLIENTE ='" + numCliente + "'", cxn);
            cmd.ExecuteNonQuery();
            cxn.Close();
        }
        private void BorrarTablasReporte()
        {
            string _rxs = "S";

            if (_rxs == "S")
            {
                string stQuery = "DELETE FROM HFactura;";
                OleDbConnection cxn = new OleDbConnection(cnn.ac);
                cxn.Open();
                OleDbCommand cmd = new OleDbCommand(stQuery, cxn);

                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }

            if (_rxs == "S")
            {
                string stQuery = "DELETE FROM DFactura;";
                OleDbConnection cxn = new OleDbConnection(cnn.ac);
                cxn.Open();
                OleDbCommand cmd = new OleDbCommand(stQuery, cxn);

                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
        }
        private void InsertarDetailsFacturaReporte()
        {
            string stQuery = "INSERT INTO DFACTURA " +
                             "( FACTURA, " +
                             "  ARTICULO, " +
                             "  DESCRIPCION, " +
                             "  CANTIDAD, " +
                             "  PRECIOVENTA, " +
                             "  IMPUESTO, " +
                             "  MONTOPORLINEA, " +
                             "  CLIENTE, " +
                             "  FECHA, " +
                             "  ACTIVO ) " +
                             "VALUES (@A0, @A1, @A2, @A3, @A4, @A5, @A6, @A7, @A8, @A9)";

            OleDbConnection cnx = new OleDbConnection(cnn.ac);
            cnx.Open();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                string nmArt = row.Cells[0].Value.ToString() ?? "";
                string nmCan = row.Cells[2].Value.ToString() ?? "";
                string nmPre = row.Cells[3].Value.ToString() ?? "";
                string nmImp = row.Cells[4].Value.ToString() ?? "";
                string nmTot = row.Cells[5].Value.ToString() ?? "";
                string nmAlm = row.Cells[6].Value.ToString() ?? "";

                string nmDes = busco.BuscaNombreArticulo(nmArt);

                OleDbCommand cmm = new OleDbCommand(stQuery, cnx);
                cmm.Parameters.AddWithValue("@A0", lblFactura.Text);
                cmm.Parameters.AddWithValue("@A1", nmArt);
                cmm.Parameters.AddWithValue("@A2", nmDes);
                cmm.Parameters.AddWithValue("@A3", nmCan);
                cmm.Parameters.AddWithValue("@A4", nmPre);
                cmm.Parameters.AddWithValue("@A5", nmImp);
                cmm.Parameters.AddWithValue("@A6", nmTot);
                cmm.Parameters.AddWithValue("@A7", txtCliente.Text);
                cmm.Parameters.AddWithValue("@A8", lblFecha.Text);
                cmm.Parameters.AddWithValue("@A9", "1");


                cmm.ExecuteNonQuery();
                cmm.Dispose();

                RebajaInventario(nmArt, nmCan, nmAlm);


            }
        }


        private void InsertarData()
        {
            if (dgv.RowCount > 0)
            {
                if (lblTotal.Text != string.Empty)
                {
                    string stQuery = "INSERT INTO HFACTURA (FACTURA, CLIENTE, FECHA, SUBTOTAL, IMPUESTO, MONTOFACTURADO, ACTIVO ) " +
                                     "VALUES (@A0, @A1, @A2, @A3, @A4, @A5, @A6);";
                    SqlConnection cnt = new SqlConnection(cnn.db);
                    cnt.Open();
                    SqlCommand cmd = new SqlCommand(stQuery, cnt);

                    cmd.Parameters.AddWithValue("@A0", lblFactura.Text);
                    cmd.Parameters.AddWithValue("@A1", txtCliente.Text);
                    cmd.Parameters.AddWithValue("@A2", lblFecha.Text);
                    cmd.Parameters.AddWithValue("@A3", lblSubtotal.Text);
                    cmd.Parameters.AddWithValue("@A4", lblImpuesto.Text);
                    cmd.Parameters.AddWithValue("@A5", lblTotal.Text);
                    cmd.Parameters.AddWithValue("@A6", "1");

                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    cnt.Close();


                    InsertaDetalleFactura();
                    ActualizarBalanceDeCliente(txtCliente.Text);

                }
            }

        }

        private void ActualizarBalanceDeCliente(string nmrClientes)
        {
            string sQuery = "UPDATE CLIENTES " +
                                            "    SET BALANCEPENDIENTE = BALANCEPENDIENTE + " + lblTotal.Text +
                                            " FROM CLIENTES " +
                                            " WHERE IDCLIENTE ='" + nmrClientes + "'";

            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(sQuery, cxn);
            cmd.ExecuteNonQuery();
            cxn.Close();
        }

        private void RebajaInventario(string numProducto, string laCantidad, string miAlmacen)
        {
            SqlConnection cns = new SqlConnection(cnn.db); cns.Open();
            string ssQuery = "  UPDATE PRODUCTOS " +
                            "       SET STOCK = STOCK - " + laCantidad +
                            "       FROM PRODUCTOS " +
                            "  WHERE IDPRODUCTO ='" + numProducto + "'";
            SqlCommand cms = new SqlCommand(ssQuery, cns);
            cms.ExecuteNonQuery();


            SqlConnection xns = new SqlConnection(cnn.db);
            xns.Open();
            string sxQuery = "   UPDATE ALMACENSTOCK " +
                             "   SET STOCK = STOCK - " + laCantidad +
                             "   FROM ALMACENSTOCK " +
                             "   WHERE IDPRODUCTO ='" + numProducto +
                            "'   AND IDALMACEN = '" + miAlmacen + "'";
            SqlCommand cmx = new SqlCommand(sxQuery, xns);
            cmx.ExecuteNonQuery();
        }
        private void AumentaInventario(string numProducto, string laCantidad)
        {
            SqlConnection cns = new SqlConnection(cnn.db);
            cns.Open();
            string ssQuery = "UPDATE PRODUCTOS " +
                             "   SET STOCK = STOCK + " + laCantidad +
                             "   FROM PRODUCTOS " +
                             "   WHERE IDPRODUCTO ='" + numProducto + "'";
            SqlCommand cms = new SqlCommand(ssQuery, cns);
            cms.ExecuteNonQuery();
        }

        private void InsertaDetalleFactura()
        {
            string stQueri = "INSERT INTO DFACTURA " +
                             "( FACTURA, " +
                             "  ARTICULO, " +
                             "  CANTIDAD, " +
                             "  PRECIOVENTA, " +
                             "  IMPUESTO, " +
                             "  MONTOPORLINEA, " +
                             "  CLIENTE, " +
                             "  FECHA, " +
                             "  ACTIVO ) " +
                             "VALUES (@A0, @A1, @A2, @A3, @A4, @A5, @A6, @A7, @A9)";

            SqlConnection cnx = new SqlConnection(cnn.db);
            cnx.Open();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                string nmArt = row.Cells[0].Value.ToString() ?? "";
                string nmCan = row.Cells[2].Value.ToString() ?? "";
                string nmPre = row.Cells[3].Value.ToString() ?? "";
                string nmImp = row.Cells[4].Value.ToString() ?? "";
                string nmTot = row.Cells[5].Value.ToString() ?? "";
                string nmAlm = row.Cells[6].Value.ToString() ?? "";

                SqlCommand cmn = new SqlCommand(stQueri, cnx);
                cmn.Parameters.AddWithValue("@A0", lblFactura.Text);
                cmn.Parameters.AddWithValue("@A1", nmArt);
                cmn.Parameters.AddWithValue("@A2", nmCan);
                cmn.Parameters.AddWithValue("@A3", nmPre);
                cmn.Parameters.AddWithValue("@A4", nmImp);
                cmn.Parameters.AddWithValue("@A5", nmTot);
                cmn.Parameters.AddWithValue("@A6", txtCliente.Text);
                cmn.Parameters.AddWithValue("@A7", lblFecha.Text);
                cmn.Parameters.AddWithValue("@A9", "1");

                cmn.ExecuteNonQuery();
                cmn.Dispose();

                RebajaInventario(nmArt, nmCan, nmAlm);
            }
        }
        private void InsertarMvto()
        {
            string stQueri = "INSERT INTO MVTOCTE (IDCLIENTE, FECHA, DOCUMENTO, APLICADO, ORIGEN, MONTO, BCEPENDIENTE, ACTIVO ) " +
                              "VALUES (@A0, @A1, @A2, @A3, @A4, @A5, @A6, @A7);";

            SqlConnection cnt = new SqlConnection(cnn.db);
            cnt.Open();
            SqlCommand cmd = new SqlCommand(stQueri, cnt);

            cmd.Parameters.AddWithValue("@A0", txtCliente.Text);
            cmd.Parameters.AddWithValue("@A1", lblFecha.Text);
            cmd.Parameters.AddWithValue("@A2", lblFactura.Text);
            cmd.Parameters.AddWithValue("@A3", "FT000000");
            cmd.Parameters.AddWithValue("@A4", "1");
            cmd.Parameters.AddWithValue("@A5", lblTotal.Text);
            cmd.Parameters.AddWithValue("@A6", lblTotal.Text);
            cmd.Parameters.AddWithValue("@A7", "1");


            cmd.ExecuteNonQuery();
            cmd.Dispose();
            cnt.Close();

        }

        private void BuscarDatos(string buscar)
        {
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            EData = false;
            string miQuery = "    SELECT IDCLIENTE, NOMBRECLIENTE " +
                             "       FROM CLIENTES " +
                             "     WHERE T2.NOMBRECLIENTE LIKE '%" + buscar + "%' ORDER BY NOMBRECLIENTE ASC ";

            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(miQuery, cxn);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                this.dgv.Rows.Add();
                int xrows = dgv.Rows.Count - 1;

                dgv[0, xrows].Value = dr["IDCLIENTE"].ToString();
                dgv[1, xrows].Value = dr["NOMBRECLIENTE"].ToString();
            }

            cmd.Dispose();
            cxn.Close();
        }
        private void BuscarDatos1(string buscar)
        {
            // Limpia el DataGridView
            this.dgv.Rows.Clear();
            this.dgv.Refresh();

            EData = false;
            string miQuery = "        SELECT T1.IDPRODUCTO, " +
                             "               T3.DESCRIPCION, " +
                             "               T1.STOCK, " +
                             "               T1.REORDEN, " +
                             "               T1.IDALMACEN, " +
                             "               T2.NOMBREALMACEN " +
                             "        FROM ALMACENSTOCK T1 " +
                             "        INNER JOIN ALMACENES T2 ON T1.IDALMACEN = T2.IDALMACEN " +
                             "        INNER JOIN PRODUCTOS T3 ON T1.IDPRODUCTO = T3.IDPRODUCTO " +
                             "        WHERE T2.NOMBREALMACEN LIKE '%" + buscar + "%' ORDER BY NOMBREALMACEN ASC";

            SqlConnection cxn = new SqlConnection(cnn.db); cxn.Open();
            SqlCommand cmd = new SqlCommand(miQuery, cxn);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                dgv.Rows.Add();  // agregamos una linea al contador
                int xrows = dgv.Rows.Count - 1;  // le restamo uno al contador de linea

                dgv[0, xrows].Value = dr["IDALMACEN"].ToString();
                dgv[1, xrows].Value = dr["NOMBREALMACEN"].ToString();
                dgv[2, xrows].Value = dr["IDPRODUCTO"].ToString();
                dgv[3, xrows].Value = dr["DESCRIPCION"].ToString();
                dgv[4, xrows].Value = dr["STOCK"].ToString();

            }



            cmd.Dispose();
            cxn.Close();


        }
        
        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            frmVENFAT frmVENFAT = new frmVENFAT();
            frmVENFAT.Show();
        }

        private void btnArticulo_Click(object sender, EventArgs e)
        {
            frmVENTPRO frmVENTPRO = new frmVENTPRO();
            frmVENTPRO.Show();
        }
        private void InsertarHeaderFacturaReporte()
        {
            if (dgv.RowCount > 0)
            {
                if (lblTotal.Text != string.Empty)
                {
                    string stQuery = "INSERT INTO HFACTURA (FACTURA, CLIENTE, FECHA, SUBTOTAL, IMPUESTO, MONTOFACTURADO, ACTIVO, NOMBRE ) " +
                                    "VALUES (@A0, @A1, @A2, @A3, @A4, @A5, @A6, @A7);";

                    OleDbConnection cnt = new OleDbConnection(cnn.ac); cnt.Open();
                    OleDbCommand cmd = new OleDbCommand(stQuery, cnt);

                    cmd.Parameters.AddWithValue("@A0", lblFactura.Text);
                    cmd.Parameters.AddWithValue("@A1", txtCliente.Text);
                    cmd.Parameters.AddWithValue("@A2", lblFecha.Text);
                    cmd.Parameters.AddWithValue("@A3", lblSubtotal.Text);
                    cmd.Parameters.AddWithValue("@A4", lblImpuesto.Text);
                    cmd.Parameters.AddWithValue("@A5", lblTotal.Text);
                    cmd.Parameters.AddWithValue("@A6", "1");
                    cmd.Parameters.AddWithValue("@A7", lblNombre.Text);

                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    cnt.Close();
                }
            }
        }
        private void frmFacturacion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void txtArticulo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                btnArticulo.PerformClick();
            }
        }

        private void btnArticulo_Click_1(object sender, EventArgs e)
        {
            frmVENALM frm = new frmVENALM();
            frm.ShowDialog();

            if (frm.EData == true)
            {
                txtArticulo.Text = frm.var2;
                lblAlmacen.Text = frm.var1;
                BuscarProducto(txtArticulo.Text);
            }
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (lblTotal.Text.Trim() != string.Empty)
            {
                BorrarData(lblFactura.Text);
                InsertarData();
                InsertarMvto();
                ActualizaUltimoSecuenciaFactura(lblFactura.Text);
                ActualizaBalanceCliente(txtCliente.Text, lblTotal.Text);

                // =============================================
                // Reporte Impresion
                // =============================================
                BorrarTablasReporte();
                InsertarHeaderFacturaReporte();
                InsertarDetailsFacturaReporte();

                frmRPT000 frm = new frmRPT000(@"C:\Users\nasse\source\repos\Login1\ITLA\Factura.rpt", "Factura");
                frm.Show();
                // =============================================

                LimpiarFormulario();
                txtCliente.Focus();
            }
        }

        private void btnVENCTE_Click(object sender, EventArgs e)
        {
            frmVENCTE frm = new frmVENCTE();
            DialogResult res = frm.ShowDialog();

            if (frm.EData == true) 
            {
                txtCliente.Text = frm.var1;
                lblNombre.Text = frm.var2;
            }
        }

        private void btnCONFAT_Click(object sender, EventArgs e)
        {
            frmVENFAT frm = new frmVENFAT();
            DialogResult res = frm.ShowDialog();

            if (frm.EData == true)
            {
                lblFactura.Text = frm.var1;
                BuscarFactura(lblFactura.Text);
            }
        }

        private void btnInsertarLn_Click(object sender, EventArgs e)
        {
            if (txtArticulo.Text.Trim() != string.Empty)
            {
                if (txtCantidad.Text.Trim() != string.Empty)
                {
                    InsertarLinea();
                    TotalizarFactura();
                    limpiarDetalle();

                    btnGuardar.Focus();
                }
            }
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            {
                limpiarDetalle();

                txtArticulo.Text = dgv.CurrentRow.Cells[0].Value.ToString();
                lblArticulo.Text = dgv.CurrentRow.Cells[1].Value.ToString();
                txtCantidad.Text = dgv.CurrentRow.Cells[2].Value.ToString();
                lblPrecio.Text = dgv.CurrentRow.Cells[3].Value.ToString();
                lblImpuestoLn.Text = dgv.CurrentRow.Cells[4].Value.ToString();
                lblTotalLn.Text = dgv.CurrentRow.Cells[5].Value.ToString();

                BorrarLinea();
                TotalizarFactura();

                txtArticulo.Focus();

            }
        }

        private void btnBorrarLn_Click(object sender, EventArgs e)
        {
            if (dgv.RowCount > 0)
            {
                BorrarLinea();
                TotalizarFactura();

                txtArticulo.Focus();
            }
        }

        private void btnLimpiarDT_Click(object sender, EventArgs e)
        {
            limpiarDetalle();

            lblSubtotal.Text = "";
            lblImpuesto.Text = "";
            lblTotal.Text = "";

            this.dgv.Rows.Clear();
            this.dgv.Refresh();
        }

        private void txtArticulo_Leave(object sender, EventArgs e)
        {
            if (txtArticulo.Text.Trim() != string.Empty)
            {
                BuscarProducto(txtArticulo.Text);
            }
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btneditar.PerformClick();
        }

        private void txtCantidad_Click(object sender, EventArgs e)
        {
            if (txtArticulo.Text.Trim() != string.Empty)
            {
                if (txtCantidad.Text.Trim() != string.Empty)
                {
                    CalcularLineaDetalle();
                }
            }
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtArticulo.Text.Trim() != string.Empty)
            {
                if ((int)e.KeyChar == (int)Keys.Enter)
                {
                    e.Handled = true;
                    if (txtCantidad.Text.Trim() != string.Empty)
                    {
                        btnInsertarLn.Focus();
                    }

                }
            }
        }

        private void txtCantidad_Leave(object sender, EventArgs e)
        {
            if (txtArticulo.Text.Trim() != string.Empty)
            {
                if (txtCantidad.Text.Trim() != string.Empty)
                {
                    CalcularLineaDetalle();
                }
            }
        }

        private void txtArticulo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtArticulo.Text.Trim() != string.Empty)
            {
                if ((int)e.KeyChar == (int)Keys.Enter)
                {
                    e.Handled = true;
                    if (txtCantidad.Text.Trim() != string.Empty)
                    {
                        btnInsertarLn.Focus();
                    }

                }
            }
        }
    }
}

