using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Login1.Clases;

namespace Login1.formularios
{
    public partial class Formclientecs : Form
    {
        public Formclientecs()
        {
            InitializeComponent();
        }

        Boolean ExisteData; 

        private void Formclientecs_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.Text = "usuario";

            ExisteData = false;

            /*cbopaga.Items.Clear();
            cbopaga.Items.Add("Paga impuesto");
            cbopaga.Items.Add("No paga impuesto");*/

            /*cbotipo.Items.Clear();
            cbotipo.Items.Add("Persona");
            cbotipo.Items.Add("Empresa");
            cbotipo.Items.Add("No aplica");*/

            List<item> lista = new List<item> { };

            lista.Add(new item("persona", 1));
            lista.Add(new item("Empresa", 2));

            cbotipo.DisplayMember = "_Nombre";
            cbotipo.ValueMember = "_Value";
            cbotipo.DataSource = lista;

            List<item> listo = new List<item>();

            listo.Add(new item("Paga IMpuestos", 1));
            listo.Add(new item("No Paga Impuestos", 2));

            cbotipo.DisplayMember = "_Nombre";
            cbotipo.ValueMember = "_Value";
            cbotipo.DataSource = listo;
            pictureBox1.Image = Image.FromFile(@"C:\Users\nasse\source\repos\Login1\Login1\Resources\descargar.png");
        }

        private void Formclientecs_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }

        }

        private void txtIdentifica_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter) 
            {
                e.Handled = true;
                if (txtIdentifica.Text.Trim() != string.Empty)  
                {
                    txtNombre.Focus(); 
                }
            }
        }

        private void txtIdentifica_Leave(object sender, EventArgs e)
        {
            if (txtIdentifica.Text.Trim() != string.Empty)
            {
                BuscarCliente(txtIdentifica.Text);
            }
        }

        private void txtIdentifica_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtNombre.Text.Trim() != string.Empty)
                {
                    textdireccion.Focus();
                }
            }

        }

        private void textdireccion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (textdireccion.Text.Trim() != string.Empty)
                {
                    txtsector.Focus();
                }
            }
        }

        private void txtenvio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtIdentifica.Text.Trim() != string.Empty)
                {
                    txtenvio.Focus();
                }
            }
        }
        private void txtsector_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtsector.Text.Trim() != string.Empty)
                {
                    txtciudad.Focus();
                }
            }
        }

        private void txtciudad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtciudad.Text.Trim() != string.Empty)
                {
                    txttelefono.Focus();
                }
            }
        }

        private void txttelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txttelefono.Text.Trim() != string.Empty)
                {
                    txtmovil.Focus();
                }
            }
        }

        private void txtmovil_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtmovil.Text.Trim() != string.Empty)
                {
                    txtcorreo.Focus();
                }
            }
        }

        private void txtenvio_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (txtenvio.Text.Trim() != string.Empty)
                {
                    cbopaga.Focus();
                }
            }
        }

        private void cbopaga_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (cbopaga.Text.Trim() != string.Empty)
                {
                    btngurdar.Focus();
                }
            }
        }

        private void cbotipo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                e.Handled = true;
                if (cbotipo.Text.Trim() != string.Empty)
                {
                    txtIdentifica.Focus();
                }
            }
        }

        private void BuscarCliente(string nomusuario)
        {

            ExisteData = false;

            SqlConnection cnx = new SqlConnection(cnn.db);
            cnx.Open();

            string stquery = "SELECT IDCLIENTE, NOMBRECLIENTE, IDENTIFICACION, " +
                        " TIPOCLIENTE, DIRECCION, SECTOR,  CIUDAD, TELEFONO,    " +
                        "     MOVIL, CORREO, BALANCEPENDIENTE, IMPUESTOPAGA,    " +
                        "  ESTATUS   " +
                        "  FROM CLIENTES  " +
                        "  WHERE IDENTIFICACION = @A1   " +
                        "  AND ESTATUS       = 1";

            SqlCommand cxn = new SqlCommand(stquery, cnx);
            cxn.Parameters.AddWithValue("@A1", nomusuario);
            SqlDataReader dr = cxn.ExecuteReader();

            if (dr.Read())
            {
                ExisteData = true;

                lblIdentifica.Text = dr["IDIDENTIFICA"].ToString();
                txtNombre.Text = dr["NOMBRECLIENTE"].ToString();
                txtIdentifica .Text = dr["IDENTIFICACIOM"].ToString();
                cbotipo.Text = dr["TIPOCLIENTE"].ToString();
                txtsector.Text = dr["DIRECCION"].ToString();
                txtciudad.Text = dr["SECTOR"].ToString();
                txttelefono.Text = dr["CIUDAD"].ToString();
                txtmovil.Text = dr["MOVIL"].ToString();
                txtcorreo.Text = dr["COREO"].ToString();
                lblbalance.Text = dr["BALANCEPENDIENTE"].ToString();
                cbopaga.Text = dr["IMPUESTOPAGA"].ToString();
            }
            if (dr.Read())
            {
                try
                {
                    pictureBox1.Image = Convierteimg.bytearraytoimage((byte[])dr["foto"]);
                }
                catch { }
            }
        }
        private void BorrarData(string NUM)
        {

            string tQuery = "UPDATE CLIENTES " +
                            " SET ESTATUS  = @ " +
                            " WHERE IDENTIFICACION = @A2";

            SqlConnection cxn = new SqlConnection(cnn.db); cxn.Open();
            SqlCommand cmd = new SqlCommand(tQuery, cxn);

            cmd.Parameters.AddWithValue("@A2", NUM);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            cxn.Close();
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            if (ExisteData == true)
            {
                BorrarData(txtIdentifica.Text);
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string _imgen = openFileDialog1.FileName;
                pictureBox1.Image = Image.FromFile(_imgen);
            }
        }

        private void ActualizaDAta()
        { 
            byte[] byteArrayimagen = Convierteimg.imagetobytearray(pictureBox1.Image);

            string tQuery = "UPDATE CLIENTES" +
                          "   SET NOMBRECLIENTE = @a01," +
                          "     TIPOCLIENTE = @A03, " +
                          "     DIRECCION = @A04, " +
                          "     SECTOR = @A05, " +
                          "     CIUDAD = @A06, " +
                          "     TELEFONO = @A07, " +
                          "     MOVIL = @A08, " +
                          "     CORREO = @A09, " +
                          "     ENVIODIRECCION = @10,  " +
                          "     BALANCEPENDIENTE = @11, " +
                          "     IMPUESTOPAGA = @12, " +
                          "     ESTATUS = @13, " +
                          "     FOTO = @A14" +
                          " WHERE INDENTIFICACION = @A02";


            SqlConnection cxn = new SqlConnection(cnn.db); 
            cxn.Open();
            SqlCommand cmd = new SqlCommand(tQuery, cxn);

            cmd.Parameters.AddWithValue("@A01", txtNombre.Text);
            cmd.Parameters.AddWithValue("@A03", cbotipo.Text);
            cmd.Parameters.AddWithValue("@A04", textdireccion.Text);
            cmd.Parameters.AddWithValue("@A05", txtsector.Text);
            cmd.Parameters.AddWithValue("@A06", txtciudad.Text);
            cmd.Parameters.AddWithValue("@A07", txttelefono.Text);
            cmd.Parameters.AddWithValue("@A08", txtmovil.Text);
            cmd.Parameters.AddWithValue("@A09", txtcorreo.Text);
            cmd.Parameters.AddWithValue("@A10", txtenvio.Text);
            cmd.Parameters.AddWithValue("@A11", lblbalance.Text);
            cmd.Parameters.AddWithValue("@A12", cbopaga.Text);
            cmd.Parameters.AddWithValue("@A13", "1");
            cmd.Parameters.AddWithValue("@A14", byteArrayimagen);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            cxn.Close();

        }

        private void InsertarData()
        {
            byte[] byteArrayimagen = Convierteimg.imagetobytearray(pictureBox1.Image);

            string tQuery = " INSERT INTO CLIENTES (NOMBRECLIENTE, IDENTIFICACION, TIPOCLIENTE, DIRECCION, SECTOR, CIUDAD, TELEFONO, " +
                            "MOVIL, CORREO, ENVIOsDIRECCION, BALANCEPENDIENTE, IMPUESTOPAGA, ESTATUS, FOTO) " +
                            "       VALUES (@A01, @A02, @A03, @A04, @A05, @A06, @A07, @A08, @A09, @A10, @A11, @A12, @A13, @A14)";

            SqlConnection cxn = new SqlConnection(cnn.db);
            cxn.Open();
            SqlCommand cmd = new SqlCommand(tQuery, cxn);

            cmd.Parameters.AddWithValue("@A01", txtNombre.Text);
            cmd.Parameters.AddWithValue("@A02", txtIdentifica.Text);
            cmd.Parameters.AddWithValue("@A03", cbotipo.Text);
            cmd.Parameters.AddWithValue("@A04", textdireccion.Text);
            cmd.Parameters.AddWithValue("@A05", txtsector.Text);
            cmd.Parameters.AddWithValue("@A06", txtciudad.Text);
            cmd.Parameters.AddWithValue("@A07", txttelefono.Text);
            cmd.Parameters.AddWithValue("@A08", txtmovil.Text);
            cmd.Parameters.AddWithValue("@A09", txtcorreo.Text);
            cmd.Parameters.AddWithValue("@A10", txtenvio.Text);
            cmd.Parameters.AddWithValue("@A11", lblbalance.Text);
            cmd.Parameters.AddWithValue("@A12", cbotipo.Text);
            cmd.Parameters.AddWithValue("@A13", "1");
            cmd.Parameters.AddWithValue("@A14", byteArrayimagen);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            cxn.Close();
        }

        private void btngurdar_Click(object sender, EventArgs e)
        {
            if (txtIdentifica.Text.Trim() != string.Empty)
            {
                if (txtNombre.Text.Trim() != string.Empty) 
                {
                    if (textdireccion.Text.Trim() != string.Empty) 
                    {
                        if (txtsector.Text.Trim() != string.Empty) 
                        {
                            if (txtciudad.Text.Trim() != string.Empty)
                            {
                                if (txttelefono.Text.Trim() != string.Empty)
                                {
                                    if (txtmovil.Text.Trim() != string.Empty)
                                    {
                                        if (txtcorreo.Text.Trim() != string.Empty)
                                        {
                                            if (txtenvio.Text.Trim() != string.Empty)
                                            {
                                                if (ExisteData == false)
                                                {
                                                    InsertarData();
                                                    btnlimpiar.PerformClick();
                                                }
                                                else
                                                {
                                                    ActualizaDAta();
                                                    btnlimpiar.PerformClick();
                                                }
                                            }
                                            else
                                            {
                                                MessageBox.Show("Falta la direccion de invion " , "ITLA",
                                                MessageBoxButtons.OK , MessageBoxIcon.Information);
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("Falta rl correo ", "ITLA",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                    }
                                    else
                                    {
                                        MessageBox.Show("Falta el telefono movil ", "ITLA",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Falta el telfono ", "ITLA",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                }
                            }
                            else 
                            {  
                                MessageBox.Show("Falta la ciudad ", "ITLA",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            }
                        }
                        else
                        {
                            MessageBox.Show("Falta el sector ", "ITLA",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Falta la direccion ", "ITLA",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Falta wl nombre ", "ITLA",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Falta la identificacion ", "ITLA",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtIdentifica.Clear();
            txtNombre.Clear(); 
            textdireccion.Clear();
            txtmovil.Clear();
            txtsector.Clear();
            txtciudad.Clear();
            txttelefono.Clear();
            txtenvio.Clear();
            txtcorreo.Clear();
            cbopaga.Text = "";
            cbotipo.Text = "";

            pictureBox1.Image = null;
            pictureBox1.Image = Image.FromFile(@"C:\Users\nasse\source\repos\Login1\Login1\Resources\descargar.png");
        }

    }
}
