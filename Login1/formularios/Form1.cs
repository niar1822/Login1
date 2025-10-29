using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace Login1
{
    public partial class Form1 : Form
    {
        private string password;

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (txtuser.Text == "USUARIO") {
                txtuser.Text = "";
                txtuser.ForeColor = Color.LightGray;
            }
        }

        private void txtpass_Enter(object sender, EventArgs e)
        {
            if (txtpass.Text == "CONTRASEÑA") {
                txtpass.Text = "";
                txtpass.PasswordChar = '*';
                txtpass.ForeColor = Color.LightGray;
            }
        }

        private void txtuser_Leave(object sender, EventArgs e)
        {
            if (txtuser.Text == "")
            {
                txtuser.Text = "USUARIO";
                txtuser.ForeColor = Color.Silver;
            }
            if (txtuser.Text.Trim() != string.Empty)  // aqui pregunta que si el textbox es diferente de vacio
            {
                Buscausuario(txtuser.Text); 
            }
        }

        private void txtpass_Leave(object sender, EventArgs e)
        {
            Buscausuario(txtuser.Text);
            if (txtpass.Text == "")
            {
                txtpass.Text = "CONTRASEÑA";
                txtpass.ForeColor = Color.Silver;
                txtpass.PasswordChar = '\0';
            }
            if (txtpass.Text.Trim() != string.Empty)  // aqui pregunta que si el el textbox es diferente de vacio
            {
                btnacceder.PerformClick();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.Text = "Inicio de sesion";
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        }

        private void imgsalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {

            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void txtuser_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)  // aqui que si la tecla que presionaste es igual a ENTER
            {
                e.Handled = true;
                if (txtuser.Text.Trim() != string.Empty)  // aqui pregunta que si el el textbox es diferente de vacio
                {
                    txtpass.Focus();  // mueve el cursor hacia el textbox txtPassword
                }
            }
        }

        private void txtpass_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)e.KeyChar == (int)Keys.Enter)  // aqui que si la tecla que presionaste es igual a ENTER
            {
                e.Handled = true;
                if (txtpass.Text.Trim() != string.Empty)  // aqui pregunta que si el el textbox es diferente de vacio
                {
                    btnacceder.Focus();  // mueve el cursor hacia el textbox txtPassword
                }
            }
        }
        private void Buscausuario(string cualUsuario) {
            // select clave from usuario where nombrecorto = 'juanc'

            string miquiery = "Select CLAVE " +
                "FROM USUARIO " +
                "WHERE NOMBRECORTO = '" + cualUsuario + "'";

            SqlConnection cnxn = new SqlConnection(cnn.db); // le indico la conexion a utilizar para la base de datos
            cnxn.Open(); // abro la base de datos

            SqlCommand cmnd = new SqlCommand(miquiery, cnxn); //le indicamos el script de sql a utilizar
            SqlDataReader rcd = cmnd.ExecuteReader(); //ejecutar el script de sql

            if (rcd.Read())
            {
                password = rcd["CLAVE"].ToString(); 
            }
        }

        private void btnacceder_Click_1(object sender, EventArgs e)
        {
            if (txtpass.Text.Trim() != string.Empty)
            {
                if (txtpass.Text.Trim() != string.Empty)
                {
                    if (txtpass.Text.Trim() == password)
                    {
                        frmMenu frm = new frmMenu(); // le asiga al objeto frm el formulario llamado frmMenu\
                        frm.Show(); // muestra o carga el formulario del Menu

                        this.Hide(); //aqui esconde el formulario frmStart
                    }
                }
            }
        }
    }
}
