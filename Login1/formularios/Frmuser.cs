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
using Login1.Clases;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Login1
{
    public partial class Frmuser : Form
    {
        public Frmuser()
        {
            InitializeComponent();
        }

        bool existeData;

        private void BuscarUsuario(string nomusuario) {

            existeData = false;
        
            SqlConnection cnx = new SqlConnection(cnn.db);
            cnx.Open();

            string stquery = "SELECT NOMBRECORTO, NOMBRE, CORREO, CLAVE, POSICION, FOTO " +
                        "  FROM USUARIO" +
                        "     WHERE ACTIVO = '1' " +
                        "  AND NOMBRECORTO = @A1";

            SqlCommand cnd = new SqlCommand(stquery, cnx);
            cnd.Parameters.AddWithValue("@A1", nomusuario);
            SqlDataReader rcd = cnd.ExecuteReader();

            if (rcd.Read())
            {
                existeData = true;

                txtusuario.Text = rcd["NOMBRECORTO"].ToString();
                txtnombre.Text = rcd["NOMBRE"].ToString();
                txtcorreo.Text = rcd["CORREO"].ToString();
                txtpassword.Text = rcd["CLAVE"].ToString();
                txtpuesto.Text = rcd["POSICION"].ToString();
            }
            if (rcd.Read())
            {
                try 
                {
                    pictureBox1.Image = Convierteimg.bytearraytoimage((byte[])rcd["FOTO"]); 
                }
                catch { }
            }
        }

        private int Calcularedad(string data)
        {
            int _day = Convert.ToInt32(data.Substring(0, 2));
            int _month = Convert.ToInt32(data.Substring(2, 2));
            int _year = Convert.ToInt32(data.Substring(4, 4));

            int edad = DateTime.Today.Year - _year;

            if (DateTime.Today.Month < _year)
            {
                --edad;
            }
            else  if(DateTime.Today.Month == _month && DateTime.Today.Day <_day) 
            {
                --edad;   
            }

            return edad;
        }



        private void LimpiarFormulrio()
        {
            existeData = true;

            txtusuario.Clear();
            txtnombre.Clear();
            txtpassword.Clear();
            txtpuesto.Clear();
            txtcorreo.Clear();
            txtfecha.Clear();

            pictureBox1.Image  = null;

            lbledad.Text = "";
            lblpuesto .Text = "";
        }

        private void txtusuario_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtusuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)  // aqui que si la tecla que presionaste es igual a ENTER
            {
                e.Handled = true;
                if (txtusuario.Text.Trim() != string.Empty)  // aqui pregunta que si el el textbox es diferente de vacio
                {
                    txtnombre.Focus();  // mueve el cursor hacia el textbox txtPassword
                }
            }

        }

        private void txtusuario_Leave(object sender, EventArgs e)
        {

        }

        private void txtpuesto_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void txtpuesto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)  // aqui que si la tecla que presionaste es igual a ENTER
            {
                e.Handled = true;
                if (txtpuesto.Text.Trim() != string.Empty)  // aqui pregunta que si el el textbox es diferente de vacio
                {
                    txtfecha.Focus();  // mueve el cursor hacia el textbox txtPassword
                }
            }

        }

        private void txtpuesto_Leave(object sender, EventArgs e)
        {

        }
        private void ActualizaData()
        {
            byte[] byteArrayImage = Convierteimg.imagetobytearray(pictureBox1.Image);

            string tQuery = "UPDATE USUARIO " +
                            "  SET NOMBRE    = @A1, " +
                            "      CLAVE     = @A3, " +
                            "      POSICION  = @A4, " +
                            "      CORREO    = @A5  " +
                            "      FOTO      = " + byteArrayImage +
                            " WHERE NOMBRECORTO = @A2";

            SqlConnection cxn = new SqlConnection(cnn.db); cxn.Open();
            SqlCommand cmd = new SqlCommand(tQuery, cxn);

            cmd.Parameters.AddWithValue("@A1", txtnombre.Text);
            cmd.Parameters.AddWithValue("@A2", txtusuario.Text);
            cmd.Parameters.AddWithValue("@A3", txtpassword.Text);
            cmd.Parameters.AddWithValue("@A4", txtpuesto.Text);
            cmd.Parameters.AddWithValue("@A5", txtcorreo.Text);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            cxn.Close();

        }

        private void txtnombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)  // aqui que si la tecla que presionaste es igual a ENTER
            {
                e.Handled = true;
                if (txtnombre.Text.Trim() != string.Empty)  // aqui pregunta que si el el textbox es diferente de vacio
                {
                    txtcorreo.Focus();  // mueve el cursor hacia el textbox txtPassword
                }
            }

        }

        private void txtcorreo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)  // aqui que si la tecla que presionaste es igual a ENTER
            {
                e.Handled = true;
                if (txtcorreo.Text.Trim() != string.Empty)  // aqui pregunta que si el el textbox es diferente de vacio
                {
                    txtpassword.Focus();  // mueve el cursor hacia el textbox txtPassword
                }
            }

        }
        private void InsertarData()
        {
            byte[] byteArrayImage = Convierteimg.imagetobytearray(pictureBox1.Image);

            string tQuery = "INSERT INTO USUARIO (NOMBRE, NOMBRECORTO, CLAVE, POSICION, CORREO, FOTO) " +
                            "     VALUES(@A1, @A2, @A3, @A4, @A5, @A6)";

            SqlConnection cxn = new SqlConnection(cnn.db); cxn.Open();
            SqlCommand cmd = new SqlCommand(tQuery, cxn);

            cmd.Parameters.AddWithValue("@A1", txtnombre.Text);
            cmd.Parameters.AddWithValue("@A2", txtusuario.Text);
            cmd.Parameters.AddWithValue("@A3", txtpassword.Text);
            cmd.Parameters.AddWithValue("@A4", txtpuesto.Text);
            cmd.Parameters.AddWithValue("@A5", txtcorreo.Text);
            cmd.Parameters.AddWithValue("@A6", byteArrayImage);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            cxn.Close();

        }
        private void txtpassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)  // aqui que si la tecla que presionaste es igual a ENTER
            {
                e.Handled = true;
                if (txtpassword.Text.Trim() != string.Empty)  // aqui pregunta que si el el textbox es diferente de vacio
                {
                    txtpuesto.Focus();  // mueve el cursor hacia el textbox txtPassword
                }
            }
        }

        private void txtfecha_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)  // aqui que si la tecla que presionaste es igual a ENTER
            {
                e.Handled = true;
                if (txtfecha.Text.Trim() != string.Empty)  // aqui pregunta que si el el textbox es diferente de vacio
                {
                    btngurdar.Focus();  // mueve el cursor hacia el textbox txtPassword
                }
            }

        }

        private void Frmuser_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.Text = "usuario";
            pictureBox1.Image = Image.FromFile(@"C:\Users\nasse\source\repos\Login1\Login1\Resources\descargar.png");
        }

        private void Frmuser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulrio();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btngurdar_Click(object sender, EventArgs e)
        {
            if (txtusuario.Text.Trim() != string.Empty)
            {
                if (txtnombre.Text.Trim() != string.Empty)
                {
                    if (txtcorreo.Text.Trim() != string.Empty)
                    {
                        if (txtpassword.Text.Trim() != string.Empty)
                        {
                            if (txtpuesto.Text.Trim() != string.Empty)
                            {
                                if (existeData == false)
                                {
                                    InsertarData();
                                    MessageBox.Show("Registro guardado", "Codeame", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    ActualizaData();
                                    MessageBox.Show("Registro actualizado", "Codeame", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Falta la posicion", "Codeame", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Falta la contraseña", "Codeame", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Falta el correo", "Codeame", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Falta el nombre", "Codeame", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Falta el usuario", "Codeame", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnconusr_Click(object sender, EventArgs e)
        {
            BuscarUsuario(txtusuario.Text);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string _imgen = openFileDialog1.FileName;
                pictureBox1.Image = Image.FromFile(_imgen);
            }
        }
    }
}

