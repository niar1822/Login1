using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login1
{
    public class item { 
        public string _Nombre { get; set;}

        public int _valor { get; set;}
        
        public item (string name, int vaalue) 
        {
            _Nombre = name;
            _valor = vaalue;
        }

        public override string ToString()
        {
            return _Nombre; 
        }
    }
    public class cnn
    {
        public static string db = @"Data source=ADMINIS-HSP8ILB; initial catalog=dbpractica; integrated security = true";
        public static string ac = @"Provider=Microsoft.Jet.OleDb.4.0;Data Source=C:\Users\nasse\source\repos\Login1\ITLA\Db\reportes.mdb;User Id=Admin;Password=;";
    }



    public class busco 
    {
        public static string BuscoUltimoNumero(string MNID) 
        {
            SqlConnection cnx = new SqlConnection(cnn.db);
            cnx.Open();
            SqlCommand cmd = new SqlCommand("SELECT CONTADOR + 1 AS ULTIMO FROM SECUENCIAS WHERE ID ='" + MNID + "'", cnx);
            SqlDataReader rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {
                return rdr["ULTIMO"].ToString();
            }

            cmd.Dispose();
            cnx.Close();
            return null;
        }

        public static string BuscaNombreArticulo(string nmId)
        {
            SqlConnection cnx = new SqlConnection(cnn.db); cnx.Open();
            SqlCommand cmd = new SqlCommand("SELECT DESCRIPCION FROM PRODUCTOS WHERE IDPRODUCTO     ='" + nmId + "'", cnx);
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                return rdr["DESCRIPCION"].ToString();
            }

            cmd.Dispose();
            cnx.Close();
            return null;
        }
        public static string BuscoNombreAlmacen(string MNID)
        {
            SqlConnection cnx = new SqlConnection(cnn.db);
            cnx.Open();
            SqlCommand cmd = new SqlCommand("SELECT NOMBREALMACEN FROM ALMACENES WHERE IDALMACEN='" + MNID + "'", cnx);
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                return rdr["NOMBREALMACEN"].ToString();
            }
            cmd.Dispose();
            cnx.Close();
            return null;
        }
        public static string BuscaNombreCliente(string nmId)
        {
            SqlConnection cnx = new SqlConnection(cnn.db); cnx.Open();
            SqlCommand cmd = new SqlCommand("SELECT NOMBRECLIENTE FROM CLIENTES WHERE IDCLIENTE='" + nmId + "'", cnx);
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                return rdr["NOMBRECLIENTE"].ToString();
            }

            cmd.Dispose();
            cnx.Close();
            return null;
        }
    }
}
