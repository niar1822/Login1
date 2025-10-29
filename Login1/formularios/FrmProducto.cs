using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using iTextSharp.text.pdf;
using Login1.Clases;
using static Login1.formularios.FrmProducto;

namespace Login1.formularios
{
    public partial class FrmProducto : Form
    {
        public FrmProducto()
        {
            InitializeComponent();
            EstiloDataGridViewInv();
            EstiloDataGridViewAlm();
        }

        Boolean Existedata;
        private string Var1;

        private void FrmProducto_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.Text = "Mastrreo producto";

            txtAltura.Text = "40";

            txtProducto.Text = busco.BuscoUltimoNumero("4");

            MostrarCodigoBarras();

            Existedata = false;
            picProducto.Image = Image.FromFile(@"C:\Users\nasse\source\repos\Login1\Login1\Resources\descargar.png");
        }

        private void LimpiarFormulario()
        {
            this.dgvAlm.Rows.Clear();
            this.dgvAlm.Refresh();

            txtName.Clear();
            txtcosto.Clear();
            txtprecio.Clear(); 
            txtImpuesto.Clear();
            txtExistencia.Clear();
            txtbarcode.Clear();

            txtSucursal.Clear();
            txtstock.Clear();
            lblSucursal.Text = "";

            picBarcode.Image = null;
            picProducto.Image = null;
            picProducto.Image = Image.FromFile(@"C:\Users\nasse\source\repos\Login1\Login1\Resources\descargar.png");
        }

        private void ConsultaInventarioProducto(string producto)
        {

            this.dgvInv.Rows.Clear();
            this.dgvInv.Refresh();

            string miQuery = "SELECT * FROM PRODUCTOS WHERE DESCRIPCION LIKE '%" + producto + "%' ORDER BY DESCRIPCION ASC";
            SqlConnection cxn = new SqlConnection(cnn.db); cxn.Open();
            SqlCommand cmd = new SqlCommand(miQuery, cxn);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                dgvInv.Rows.Add();
                int xrows = dgvInv.Rows.Count - 1;

                dgvInv[0, xrows].Value = dr["IDPRODUCTO"].ToString();
                dgvInv[1, xrows].Value = dr["DESCRIPCION"].ToString();
                dgvInv[2, xrows].Value = dr["STOCK"].ToString();
            }

            cmd.Dispose();
            cxn.Close();
        }

        private void ConsultaInventarioArticulo(string Producto)
        {
            this.dgvAlm.Rows.Clear();
            this.dgvAlm.Refresh();

            string MyQuery = "   SELECT T1.IDPRODUCTO, " +
                             "       T1.STOCK, " +
                             "       T1.REORDEN, " +
                             "       T2.NOMBREALMACEN " +
                             "   FROM ALMACENSTOCK T1 INNER JOIN ALMACENES T2 ON T1.IDALMACEN = T2.IDALMACEN " +
                             " ORDER BY NOMBREALMACEN ASC";

            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(MyQuery, cxn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                dgvAlm.Rows.Add();
                int srows = dgvAlm.Rows.Count - 1;

                dgvAlm[0, srows].Value = rdr["NOMBREALMACEN"].ToString();
                dgvAlm[1, srows].Value = rdr["STOCK"].ToString();
                dgvAlm[2, srows].Value = rdr["REORDEn"].ToString();
            }                                       
        
            cmd.Dispose();
            cxn.Close();
        }
        private void guardarinventario(string NUmprod)
        {
            string stQueri = "";
            string _idstotage;
            string _quantity;

            SqlConnection cxd = new SqlConnection(cnn.db);
            cxd.Open();
            SqlCommand dmn = new SqlCommand("DELETE FROM ALMACENSTOCK WHERE IDPRODUCTO ='"+ txtProducto.Text + "'", cxd);
            dmn.ExecuteNonQuery();
            cxd.Close();

            foreach (DataGridViewRow xrow in dgvAlm.Rows)
            {
                _idstotage = "001";
                _quantity = "0";

                if ((xrow.Cells[0].Value ?? "").ToString() != "")
                { 
                    _idstotage = xrow.Cells[0].Value.ToString();
                }
                if ((xrow.Cells[2].Value ?? "").ToString() != "")
                {
                    _quantity = xrow.Cells[2].Value.ToString();
                }

                stQueri = "INSERT INTO ALMACENSTOCK (IDPRODUCTO, IDALMACEN, STOCK, REORDEN) VALUES(@A0, @A1, @A2, @A3)";
                SqlConnection cxn = new SqlConnection(cnn.db);
                cxn.Open();
                SqlCommand cmd = new SqlCommand(stQueri, cxn);

                cmd.Parameters.AddWithValue("@A0", txtProducto.Text);
                cmd.Parameters.AddWithValue("@A1", _idstotage);
                cmd.Parameters.AddWithValue("@A2", _quantity);
                cmd.Parameters.AddWithValue("@A3", "5");

                cmd.ExecuteNonQuery();
                cmd.Dispose();
                cxn.Close();

            }
        }

        private void CalculosTotales() 
        {
            double nInv;

            try 
            {
                nInv = 0;

                txtExistencia.Text = "";

                foreach (DataGridViewRow row in dgvAlm.Rows)
                {
                    double nCant = Convert.ToDouble(dgvAlm.CurrentRow.Cells[2].Value.ToString());
                    nInv = nInv + nCant;
                }

                txtExistencia.Text = nInv.ToString();
            }
            catch
            {
            }
        }

        private void InsertarData()
        {
            byte[] byteArrayimagen = Convierteimg.imagetobytearray(picProducto.Image);

            string tQuery = " INSERT INTO PRODUCTOS (IDPRODUCTO, DESCRIPCION, COSTO, PRECIO, IMPUESTO, STOCK, BARCODE, ESTATUS, FOTO) " +
                            "       VALUES (@A01, @A02, @A03, @A04, @A05, @A06, @A07, @A08, @A09)";

            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(tQuery, cxn);

            cmd.Parameters.AddWithValue("@A01", txtProducto.Text);
            cmd.Parameters.AddWithValue("@A02", txtName.Text);
            cmd.Parameters.AddWithValue("@A03", txtcosto.Text);
            cmd.Parameters.AddWithValue("@A04", txtprecio.Text);
            cmd.Parameters.AddWithValue("@A05", txtImpuesto.Text);
            cmd.Parameters.AddWithValue("@A06", txtExistencia.Text);
            cmd.Parameters.AddWithValue("@A07", txtbarcode.Text);
            cmd.Parameters.AddWithValue("@A08", "1");
            cmd.Parameters.AddWithValue("@A09", byteArrayimagen);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            cxn.Close();
        }


        private void BorrarProducto(string Producto)
        {

            string tQuery = "UPDATE PRODUCTOS " +
                            " SET ESTATUS  = 0 " +
                            " WHERE IDPRODUCTO = @A1";

            SqlConnection cxn = new SqlConnection(cnn.db); cxn.Open();
            SqlCommand cmd = new SqlCommand(tQuery, cxn);

            cmd.Parameters.AddWithValue("@A1", Producto);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            cxn.Close();
        }
        private void ActualizaData()
        {
            byte[] byteArrayimagen = Convierteimg.imagetobytearray(picProducto.Image);

            string tQuery = "UPDATE PRODUCTOS" +
                          "   SET DESCRIPCION = @a01," +
                          "     COSTO         = @A03, " +
                          "     PRECIO        = @A04, " +
                          "     IMPUESTO      = @A05, " +
                          "     STOCK         = @A06, " +
                          "     FOTO          = @A07, " +
                          "     FROM PRODUCTOS" +
                          " WHERE IDPRODUCTO   = @A08";


            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(tQuery, cxn);

            cmd.Parameters.AddWithValue(@"A01", txtName.Text);
            cmd.Parameters.AddWithValue(@"A02", txtcosto.Text);
            cmd.Parameters.AddWithValue(@"A03", txtprecio.Text);
            cmd.Parameters.AddWithValue(@"A04", txtImpuesto.Text);
            cmd.Parameters.AddWithValue(@"A05", txtExistencia.Text);
            cmd.Parameters.AddWithValue(@"A06", txtbarcode.Text);
            cmd.Parameters.AddWithValue(@"A07", byteArrayimagen);
            cmd.Parameters.AddWithValue(@"A08", txtprecio.Text);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            cxn.Close();

        }
            
        private void FrmProducto_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void ActualizaSecuencia(string numId, string numset)
        {
        
            string tQuery = "UPDATE SECUENCIAS SET CONTADOR = " + numset + "WHERE ID = '04'";

            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(tQuery, cxn);
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            cxn.Close();

        }



        public enum Code128SubTypes
        {
            CODE128 = iTextSharp.text.pdf.Barcode.CODE128,
            CODE128_RAW = iTextSharp.text.pdf.Barcode.CODE128_RAW,
            CODE128_UCC = iTextSharp.text.pdf.Barcode.CODE128_UCC,
        }

        private void MostrarCodigoBarras()
        {
            long nHeight = long.Parse(txtAltura.Text);
            string sTexto = Convert.ToString(txtProducto.Text);

            picBarcode.SizeMode = PictureBoxSizeMode.CenterImage;
            picBarcode.BackColor = Color.White;
            picBarcode.Image = Code128(sTexto, PrintTextInCode: true, Height: nHeight);


        }

        private void BuscarProducto(string Producto)
        {
            Existedata = false;

            LimpiarFormulario();

            string MyQuery = "SELECT IDPRODUCTO, DESCRIPCION, COSTO , PRECIO, IMPUESTO, STOCK, BARCODE, FOTO " +
                             " FROM PRODUCTOS" +
                             " WHERE IDPRODUCTO = @A1";

            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(MyQuery, cxn);
            cmd.Parameters.AddWithValue("@A1", Producto);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                Existedata = false;

                txtName.Text = dr["DESCRIPCION"].ToString();
                txtcosto.Text = dr["COSTO"].ToString();
                txtprecio.Text = dr["PRECIO"].ToString();
                txtImpuesto.Text = dr["IMPUESTO"].ToString();
                txtExistencia.Text = dr["STOCK"].ToString();
                txtbarcode.Text = dr["BARCODE"].ToString();

                try
                {
                    picProducto.Image = Convierteimg.bytearraytoimage((byte[])dr["FOTO"]);
                }
                catch
                { 
                
                }

                MostrarCodigoBarras();
                ConsultaInventarioArticulo(Producto);


            }

        }

        public static Bitmap Code128(string _code, Code128SubTypes codeType = Code128SubTypes.CODE128, bool PrintTextInCode = false,
                                float Height = 0, bool GenerateChecksum = true, bool ChecksumText = true)
        {
            if (_code.Trim() == "")
            {
                return null;
            }
            else
            {
                Barcode128 barcode = new Barcode128();

                barcode.CodeType = (int)codeType;
                barcode.StartStopText = true;
                barcode.GenerateChecksum = GenerateChecksum;
                barcode.ChecksumText = ChecksumText;
                if (Height != 0) barcode.BarHeight = Height;
                barcode.Code = _code;
                try
                {
                    System.Drawing.Bitmap bm = new System.Drawing.Bitmap(barcode.CreateDrawingImage
                        (System.Drawing.Color.Black, System.Drawing.Color.White));
                    if (PrintTextInCode == false)
                    {
                        return bm;
                    }
                    else
                    {
                        Bitmap bmT;
                        bmT = new Bitmap(bm.Width, bm.Height + 14);
                        Graphics g = Graphics.FromImage(bmT);
                        g.FillRectangle(new SolidBrush(Color.White), 0, 0, bm.Width, bm.Height + 14);

                        Font drawFont = new Font("Arial", 8);
                        SolidBrush drawBrush = new SolidBrush(Color.Black);

                        SizeF stringSize = new SizeF();
                        stringSize = g.MeasureString(_code, drawFont);
                        float xCenter = (bm.Width - stringSize.Width) / 2;
                        float x = xCenter;
                        float y = bm.Height;

                        StringFormat drawFormat = new StringFormat();
                        drawFormat.FormatFlags = StringFormatFlags.NoWrap;

                        g.DrawImage(bm, 0, 0);
                        g.DrawString(_code, drawFont, drawBrush, x, y, drawFormat);

                        return bmT;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error Codigo De Barra Code128. Desc:" + ex.Message);
                }
            }
        }

        private void txtProducto_Leave(object sender, EventArgs e)
        {
            if (txtProducto.Text.Trim() != string.Empty)
            {
                BuscarProducto(txtProducto.Text);
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            if (Existedata == true)
            { 
                BorrarProducto(txtProducto.Text);
                LimpiarFormulario();

                txtProducto.Text = busco.BuscoUltimoNumero("4");
                txtProducto.Focus();

            }
        }

        private void txtProducto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtProducto.Text.Trim() != string.Empty)
                {
                    txtName.Focus();
                }
            }
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtName.Text.Trim() != string.Empty)
                {
                    txtExistencia.Focus();
                }
            }
        }

        private void txtExistencia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtExistencia.Text.Trim() != string.Empty)
                {
                    txtcosto.Focus();
                }
            }
        }

        private void txtcosto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtcosto.Text.Trim() != string.Empty)
                {
                    txtprecio.Focus();
                }
            }
        }

        private void txtprecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtprecio.Text.Trim() != string.Empty)
                {
                    txtImpuesto.Focus();
                }
            }
        }

        private void txtImpuesto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtImpuesto.Text.Trim() != string.Empty)
                {
                    txtbarcode.Focus();
                }
            }
        }

        private void txtbarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtbarcode.Text.Trim() != string.Empty)
                {
                    btngurdar.Focus();
                }
            }
        }

        private void txtSucursal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtSucursal.Text.Trim() != string.Empty)
                {
                    txtstock.Focus();
                }
                else
                {
                    MessageBox.Show("Falta la sucursal", "itla",
                    MessageBoxButtons.OK,  
                    MessageBoxIcon.Exclamation);
                    e.Handled = true;
                    return;
                }
            }
        }

        private void txtArticulo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtArticulo.Text.Trim() != string.Empty)
                {
                    BtnBuscar.Focus();
                }
            }
        }

        private void txtArticulo_Leave(object sender, EventArgs e)
        {
            if (txtArticulo.Text.Trim() != string.Empty)
            {
                BtnBuscar.PerformClick();
            }
        }

        private void txtSucursal_Leave(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSucursal.Text, out _))
            {
                MessageBox.Show("por favor, ingrese solo numeros.", "Error de validacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSucursal.Text = ""; 
            }
            else
            {
                int n = Convert.ToInt32(txtSucursal.Text);
                txtSucursal.Text = Convert.ToString(n.ToString("D03"));
                lblSucursal.Text = busco.BuscoNombreAlmacen(txtSucursal.Text);
            }
        }

        private void Sucursales(string _sucursal)
        { 
            string myQuery ="SELECT * FROM ALMACENES WHERE IDALMACEN = '" + _sucursal + "'";
            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(myQuery, cxn);

            SqlDataReader rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {
                lblSucursal.Text = rdr["NOMBREALMACEN"].ToString();
            }
        }

        private void AgregarLinea()
        {
            dgvAlm.Rows.Add();
            int xRows = dgvAlm.Rows.Count - 1;

            dgvAlm[00, xRows].Value = txtSucursal.Text;
            dgvAlm[01, xRows].Value = txtSucursal.Text;
            dgvAlm[02, xRows].Value = txtstock.Text;

            txtSucursal.Clear();
            lblSucursal.Text = "";
            txtstock.Clear();

            txtSucursal.Focus();
        }

        private void btninsertar_Click(object sender, EventArgs e)
        {
            if (txtSucursal.Text.Trim() != string.Empty)
            {
                if (txtstock.Text.Trim() != string.Empty)
                {
                    AgregarLinea();   
                    CalculosTotales();
                }
            }
        }

        private void btnborrar_Click_1(object sender, EventArgs e)
        {
            if (Existedata == true)
            {
                BorrarProducto(txtProducto.Text);
                LimpiarFormulario();

                txtProducto.Text = busco.BuscoUltimoNumero("4");
                txtProducto.Focus();
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            ConsultaInventarioProducto(txtArticulo.Text);
        }

        private void btngurdar_Click(object sender, EventArgs e)
        {
            if (txtProducto.Text.Trim() != string.Empty)
            {
                if (txtName.Text.Trim() != string.Empty)
                {
                    if (txtExistencia.Text.Trim() != string.Empty)
                    {
                        if (txtcosto.Text.Trim() != string.Empty)
                        {
                            if (txtprecio.Text.Trim() != string.Empty)
                            {
                                if (txtImpuesto.Text.Trim() != string.Empty)
                                {
                                    if (txtbarcode.Text.Trim() != string.Empty)
                                    {
                                        if (Existedata == false)
                                        {
                                            InsertarData();
                                            guardarinventario(txtProducto.Text);
                                            ActualizaSecuencia("4", txtProducto.Text);
                                            LimpiarFormulario();
                                            txtProducto.Text = busco.BuscoUltimoNumero("4");
                                            txtProducto.Focus();
                                        }

                                        else
                                        {
                                            ActualizaData();
                                            guardarinventario(txtProducto.Text);
                                            LimpiarFormulario();
                                            txtProducto.Text = busco.BuscoUltimoNumero("4");
                                            txtProducto.Focus();
                                        }

                                    }
                                    else
                                    {
                                        MessageBox.Show("Falta la barcode", "itla",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }

                                }
                                else
                                {
                                    MessageBox.Show("Falta el impuesto ", "itla",
                                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                                }


                            }
                            else
                            {
                                MessageBox.Show("Falta el precio ", "itla",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                        }
                        else
                        {
                            MessageBox.Show("Falta costo", "itla",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                    }
                    else
                    {
                        MessageBox.Show("Falta la existencia", "itla",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else
                {
                    MessageBox.Show("Falta el Nombre", "itla",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Falta el Producto", "itla",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void txtstock_Leave(object sender, EventArgs e)
        {
            if (!double.TryParse(txtstock.Text, out _))
            {
                if (!int.TryParse(txtstock.Text, out _))
                {
                    MessageBox.Show("por favor, ingrese solo numeros.", "Error de validacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtstock.Text = "";
                }
                else
                {
                    btninsertar.Focus();
                }
            }
        }
        private void EstiloDataGridViewInv()
        {
            this.dgvInv.EnableHeadersVisualStyles = false;
            this.dgvInv.AllowUserToAddRows = false;
            this.dgvInv.AllowUserToDeleteRows = false;
            this.dgvInv.ColumnHeadersVisible = true;
            this.dgvInv.RowHeadersVisible = false;
        
            this.dgvInv.Columns.Add("Col00", "Producit");
            this.dgvInv.Columns.Add("Col01", "Nombre");
            this.dgvInv.Columns.Add("Col02", "Cantidad");
        
            DataGridViewColumn
            column = dgvInv.Columns[00]; column.Width = 100;
            column = dgvInv.Columns[01]; column.Width = 300;
            column = dgvInv.Columns[02]; column.Width = 100;
        
            this.dgvInv.BorderStyle = BorderStyle.FixedSingle;
            this.dgvInv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgvInv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvInv.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgvInv.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgvInv.BackgroundColor = Color.LightGray;
        
            this.dgvInv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgvInv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgvInv.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgvInv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }
        
        
        private void EstiloDataGridViewAlm()
        {
            this.dgvAlm.EnableHeadersVisualStyles = false;
            this.dgvAlm.AllowUserToAddRows = false;
            this.dgvAlm.AllowUserToDeleteRows = false;
            this.dgvAlm.ColumnHeadersVisible = true;
            this.dgvAlm.RowHeadersVisible = false;
        
            this.dgvAlm.Columns.Add("Col00", "Almacen");
            this.dgvAlm.Columns.Add("Col01", "Nombre del Almacen");
            this.dgvAlm.Columns.Add("Col02", "Cantidades");
        
            DataGridViewColumn
            column = dgvAlm.Columns[00]; column.Width = 200;
            column = dgvAlm.Columns[01]; column.Width = 100;
            column = dgvAlm.Columns[02]; column.Width = 100;
        
            this.dgvAlm.BorderStyle = BorderStyle.FixedSingle;
            this.dgvAlm.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            this.dgvAlm.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAlm.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            this.dgvAlm.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            this.dgvAlm.BackgroundColor = Color.LightGray;
        
            this.dgvAlm.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgvAlm.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
            this.dgvAlm.ColumnHeadersDefaultCellStyle.BackColor = Color.CornflowerBlue;
            this.dgvAlm.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }
        private void txtstock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtstock.Text.Trim() != string.Empty)
                {
                    if (!char.IsNumber(e.KeyChar))
                    {
                        btninsertar.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Digite solo numeros", "Dlab",
                        MessageBoxButtons.OK, 
                        MessageBoxIcon.Exclamation);
                        e.Handled = true;
                        return;
                    }
                }
            }
        }

        private void btnAlmacen_Click(object sender, EventArgs e)
        {
            frmVENALM frmVENTALM = new frmVENALM();
            frmVENTALM.Show();
        }

        private void btnDgv_Click(object sender, EventArgs e)
        {
            limpiarDatalle();
        }
        private void limpiarDatalle()
        {
            this.dgvAlm.Rows.Clear();
            this.dgvAlm.Refresh();

            txtSucursal.Clear();
            lblSucursal.Text = "";
            txtstock.Clear();

            txtSucursal.Focus();
        }

        private void btnBorrarLn_Click(object sender, EventArgs e)
        {
            if (dgvAlm.RowCount > 0)
            {
                borrarlinea();
                CalculosTotales();
                txtSucursal.Focus();
            }
        }
        private void borrarlinea()
        {
            int cuantasLineasTengo = Convert.ToInt32(dgvAlm.RowCount);

            if (cuantasLineasTengo == 1)
            {
                dgvAlm.Rows.RemoveAt(dgvAlm.RowCount - 1);
            }
            else
            {
                dgvAlm.Rows.Remove(dgvAlm.CurrentRow);
            }
        }


        private void btnproducto_Click_1(object sender, EventArgs e)
        {
            if (dgvInv.RowCount > 0)
            {
                Var1 = dgvInv.CurrentRow.Cells[0].Value.ToString();
                txtProducto.Text = Var1;

                BuscarProducto(txtProducto.Text);
                tabcontrol.SelectedTab = tabPage2;
            }
        }

        private void dgvInv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnproducto.PerformClick();
        }

        private void picProducto_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string _imgen = openFileDialog1.FileName;
                picProducto.Image = Image.FromFile(_imgen);
            }
        }

        private void dgvInv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
