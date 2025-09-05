using Capa_Datos;
using Capa_Neogcio;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Capa_Neogcio
{
    public class Clase_Usuarios
    {

        // Variables de Trabajo

        String _cedula = "";
        String _nombre = "";
        String _apellidos = "";
        String _telefono = "";
        String _correo = "";
        String _contraseña = "";
        String _tipo_usuario = "";
        int _estado;
        String _operacion = "";
        DateTime _fecha_nacimiento;
        Byte[] _RowVersionOriginal;

        //----------------------------------------Apartado Servicios para no hacer Clase Aparte----------------------------------------//

        int _id_servicio = 0;
        int _id_provincia = 0;

        public int Id_servicio { get => _id_servicio; set => _id_servicio = value; }
        public int Id_provincia { get => _id_provincia; set => _id_provincia = value; }
        public DateTime Fecha_Nacimiento { get => _fecha_nacimiento; set => _fecha_nacimiento = value; }
        public DataTable Tabla_Servicios { get => obj_tabla_usuarios.TablaServicios; }
        public DataTable Tabla_Provincias { get => obj_tabla_usuarios.TablaProvincias; }

        //----------------------------------------Apartado Servicios para no hacer Clase Aparte----------------------------------------//

        // Intancia Capa_datos

        Clase_Tabla_Usuarios obj_tabla_usuarios = new Clase_Tabla_Usuarios();


        #region "Propiedades"

        public string Cedula { get => _cedula; set => _cedula = value; }
        public string Nombre { get => _nombre; set => _nombre = value; }
        public string Apellidos { get => _apellidos; set => _apellidos = value; }
        public string Telefono { get => _telefono; set => _telefono = value; }
        public string Correo { get => _correo; set => _correo = value; }
        public string Contraseña { get => _contraseña; set => _contraseña = value; }
        public string Tipo_usuario { get => _tipo_usuario; set => _tipo_usuario = value; }
        public int Estado { get => _estado; set => _estado = value; }
        public string Operacion { get => _operacion; set => _operacion = value; }

        public DataTable TablaUsuarios { get => obj_tabla_usuarios.TablaUsuarios; }

        public byte[] RowVersionOriginal { get => _RowVersionOriginal; set => _RowVersionOriginal = value; }

        #endregion

        #region "Método para Validar Datos"

        public void ValidarDatos()
        {

            #region "Validación Cédula"

            if (String.IsNullOrEmpty(Cedula))
            {

                throw new Exception("La cédula no puede estar vacia");

            }

            if (Cedula.Trim().Length == 0)
            {

                throw new Exception("La cédula no puede tener espacios en blanco");

            }

            if (Cedula.Any(char.IsLetter))
            {

                throw new Exception("La cédula no debe tener letras");

            }

            if (Regex.IsMatch(Cedula, @"^[a-zA-Z\s]+$"))
            {

                throw new Exception("La cédula no debe tener ningún caracter especial");

            }

            if (Cedula.Length < 9 || Cedula.Length > 9)
            {

                throw new Exception("La cédula no puede ser mayor a 9 dígitos ni menor a 9 dígitos");

            }

            #endregion

            #region "Validación Nombre"

            if (String.IsNullOrEmpty(Nombre))
            {
                throw new Exception("El nombre no puede estar vacio");
            }

            if (Nombre.Trim().Length == 0)
            {
                throw new Exception("El nombre no puede tener espacios en blanco");
            }

            if (Nombre.Any(char.IsDigit))
            {
                throw new Exception("El nombre no puede tener dígitos");
            }


            if (!Regex.IsMatch(Nombre, @"^[a-zA-Z\s]+$"))
            {
                throw new Exception("El campo 'Nombre' no debe contener caracteres especiales.");
            }


            #endregion

            #region "Validación Apellido"

            if (String.IsNullOrEmpty(Apellidos))
            {
                throw new Exception("El apellido no puede estar vacio");
            }

            if (Apellidos.Trim().Length == 0)
            {
                throw new Exception("El apellido no debe tener espacios en blanco ");
            }

            if (Apellidos.Any(char.IsDigit))
            {
                throw new Exception("Los apellidos no puede tener dígitos");
            }

            if (!Regex.IsMatch(Apellidos, @"^[a-zA-Z\s]+$"))
            {
                throw new Exception("El campo 'Apellidos' no debe contener caracteres especiales.");
            }

            #endregion

            #region "Validación Teléfono"

            if (String.IsNullOrEmpty(Telefono))
            {
                throw new Exception("El teléfono no puede estar vacio");
            }

            if (Telefono.Trim().Length == 0)
            {
                throw new Exception("El teléfono no debe tener espacios en blanco ");
            }

            if (Telefono.Any(char.IsLetter))
            {
                throw new Exception("Los C no puede tener letras");
            }

            if (Regex.IsMatch(Telefono, @"^[a-zA-Z\s]+$"))
            {
                throw new Exception("El campo 'teléfono' no debe contener caracteres especiales.");
            }

            #endregion

            #region "Validación Correo"

            if (String.IsNullOrEmpty(Correo))
            {
                throw new Exception("El correo no puede estar vacio");
            }

            if (Correo.Trim().Length == 0)
            {
                throw new Exception("El correo no puede tener espacios en blanco");
            }

            if (!Regex.IsMatch(Correo, @"[@]"))
            {
                throw new Exception("El correo debe contener un @");
            }

            #endregion

            #region "Validación Contraseña"

            if (Contraseña.Length <= 8)
            {
                throw new Exception("La contraseña no puede ser menor a 8 dígitos");
            }
            if (!Contraseña.Any(char.IsUpper))
            {
                throw new Exception("La contraseña debe tener al menos una letra Mayúscula");
            }
            if (!Contraseña.Any(char.IsLower))
            {
                throw new Exception("La contraseña debe tener al menos una letra Minúscula");
            }
            if (!Contraseña.Any(char.IsDigit))
            {
                throw new Exception("La contraseña debe tener al menos un número");
            }
            if (!Regex.IsMatch(Contraseña, @"[(¡!$%&/.*-+#]"))
            {
                throw new Exception("La contraseña debe contener al menos un caracter especial");
            }

            #endregion

            

            #region "Validación Estado"

            

            #endregion


        }


        #endregion

        #region "Método Crud Base de Datos"

        public string CrudBD()
        {

            try
            {

                string mensaje;
                byte[] nuevaVersion;

                obj_tabla_usuarios.Crud_Usuarios(Operacion, Cedula, Nombre, Apellidos, Telefono, Correo, Contraseña, Fecha_Nacimiento, Tipo_usuario, Estado, RowVersionOriginal, out nuevaVersion, out mensaje);
                if (nuevaVersion != null)
                {
                    _RowVersionOriginal = nuevaVersion;
                }

                return mensaje;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);

            }

        }


        #endregion

        #region "Método Leer Datos"

        // Método para Leer Usuarios 

        public void LeeDatosUsuarios()
        {
            obj_tabla_usuarios.LecturaBD();
        }

        // Método para Leer Servicios

        public void LeeServicios()
        {

            obj_tabla_usuarios.LecturaBDNombreServicios();

        }

        // Método para Leer Provincias

        public void LeeProvincias()
        {

            obj_tabla_usuarios.LecturaProvincias();

        }

        #endregion

        #region "Método Login"

        public string Login(string correo, string contraseña, out string tipo_usu, out string ced_usu, out string nombre, out string apellidos, out string telefono, out DateTime fecha_nacimiento, out int estrellas, out byte[] rowVersion)
        {

            return obj_tabla_usuarios.Login(correo, contraseña, out tipo_usu, out ced_usu, out nombre, out apellidos, out telefono, out fecha_nacimiento,out estrellas, out rowVersion);

        }


        #endregion

        #region "Método Ofrecer Servicios"

        public string Ofrecer_Serv(string cedula, int id_servicio, int id_provincia, out string mensaje)
        {

            return obj_tabla_usuarios.Ofrecer_Servicios(cedula, id_servicio, id_provincia, out mensaje);

        }


        #endregion

        #region "Método para Consultar Historiañ"
        public DataTable ConsultarHistorial(string cedula, string tipoUsuario)
        {
            return obj_tabla_usuarios.ObtenerHistorial(cedula, tipoUsuario);
        }

        #endregion


    }
}
