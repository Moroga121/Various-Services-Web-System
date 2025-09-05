using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Datos
{
    public class Clase_Conexion
    {
        static string _tipo_Usuario;

        public static string Tipo_Usuario { get => _tipo_Usuario; set => _tipo_Usuario = value; }

        public SqlConnection ObtenerConexionUsu()
        {
            // Partes fijas de la cadena de conexión  DESKTOP-GL5BP93\MSSQLSERVER01     IFernandez
            string servidor = "Data Source=DESKTOP-GL5BP93;";
            string basedatos = "Initial Catalog=Proyecto_Admin_BD;";
            string seguridad = "Integrated Security=False;";

            // Construcción de la cadena completa según el tipo de usuario
            string cadenaCompleta;

            if (Tipo_Usuario == "Administrador")
            {
                cadenaCompleta = $"{servidor}User ID=UsuarioEmpleados;Password=Usuario_E1;{basedatos}{seguridad}";
            }
            else if (Tipo_Usuario == "Oferente")
            {
                cadenaCompleta = $"{servidor}User ID=UsuarioOferente;Password=Usuario_O1;{basedatos}{seguridad}";
            }
            else if (Tipo_Usuario == "Cliente")
            {
                cadenaCompleta = $"{servidor}User ID=UsuarioCliente;Password=Usuario_C1;{basedatos}{seguridad}";
            }
            else
            {
                // Conexión por defecto (Usuario Genérico)
                cadenaCompleta = $"{servidor}User ID=UsuarioGenerico;Password=Usuario_G1;{basedatos}{seguridad}";
            }

            return new SqlConnection(cadenaCompleta);
        }


    }
}
