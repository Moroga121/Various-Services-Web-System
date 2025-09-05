using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Datos
{
    public class Clase_Tabla_Usuarios
    {

        DataTable _tabla_usuarios;
        DataTable _servicios;
        DataTable _provincias;
        DataSet _dsTablas = new DataSet();
        SqlConnection _conexion;

       

 

        #region "Propiedades"

        public DataTable TablaUsuarios { get => _tabla_usuarios; set => _tabla_usuarios = value; }
        public DataTable TablaServicios { get => _servicios; set => _servicios = value; }
        public DataTable TablaProvincias { get => _provincias; set => _provincias = value; }


        #endregion

        // Agrega esto como variable miembro:
        private readonly Clase_Conexion _conexionManager = new Clase_Conexion();

        #region "Método Establece Conexión"

        private void EstablecerConexion()
        {
            _conexion = _conexionManager.ObtenerConexionUsu();
            _conexion.Open();
        }

        #endregion

        #region "Método de Lectura"

        // Metodo para Hacer Selec de la Tabla

        // Devuelve una Tabla en el Dataset

        public void LecturaBD()
        {
            SqlDataAdapter _adaptador;
            SqlCommand _instruccionSQL;

            if (_dsTablas.Tables.Count > 0)
            {
                _dsTablas.Tables.Clear();
            }

            EstablecerConexion();

            // Usar procedimiento almacenado

            _instruccionSQL = new SqlCommand("SP_Mostrar_Usuarios", _conexion);
            _instruccionSQL.CommandType = CommandType.StoredProcedure;

            _adaptador = new SqlDataAdapter(_instruccionSQL);
            _adaptador.Fill(_dsTablas);

            if (_dsTablas.Tables.Count > 0)
            {
                _tabla_usuarios = _dsTablas.Tables[0];
            }

            _conexion.Close();
        }

        #endregion

        #region "Cargar Nombre Servicio"


        public void LecturaBDNombreServicios()
        {
            SqlDataAdapter _adaptador;

            SqlCommand _instruccionSQL;

            if (_dsTablas.Tables.Count > 0)
            {
                _dsTablas.Tables.Clear();
            }
            EstablecerConexion();

            // Insruccion SQL

            _instruccionSQL = new SqlCommand("SP_Mostrar_Servicios", _conexion);
            _instruccionSQL.CommandType = CommandType.StoredProcedure;
            _adaptador = new SqlDataAdapter(_instruccionSQL);

            _adaptador.Fill(_dsTablas);

            if (_dsTablas.Tables.Count > 0)
            {
                _servicios = _dsTablas.Tables[0];
            }

            _conexion.Close();
        }


        #endregion

        #region "Cargar Provincias"

        public void LecturaProvincias()
        {
            SqlDataAdapter _adaptador;

            SqlCommand _instruccionSQL;

            if (_dsTablas.Tables.Count > 0)
            {
                _dsTablas.Tables.Clear();
            }
            EstablecerConexion();

            // Insruccion SQL

            // Usar procedimiento almacenado

            _instruccionSQL = new SqlCommand("SP_Mostrar_Provincias", _conexion);
            _instruccionSQL.CommandType = CommandType.StoredProcedure;
            _adaptador = new SqlDataAdapter(_instruccionSQL);

            _adaptador.Fill(_dsTablas);

            if (_dsTablas.Tables.Count > 0)
            {
                _provincias = _dsTablas.Tables[0];
            }

            _conexion.Close();
        }


        #endregion

        #region "Método Crud Usuarios"

        public void Crud_Usuarios(string metodo, string cedula, string nombre, string apellidos, string telefono, string correo, string contraseña, DateTime fecha_nacimiento, string tipo_usuario, int estado, byte[] RowVersionOriginal, out byte[] nuevaVersion, out string mensaje)
        {
            SqlCommand _instruccionSQL;
            mensaje = "";
            nuevaVersion = null;


            try
            {
                // Establece Conexión

                EstablecerConexion();

                
                // Instrucciones SQL

                _instruccionSQL = new SqlCommand("SP_Crud_Usuarios", _conexion);

                _instruccionSQL.CommandType = CommandType.StoredProcedure;

                // Asignar Valores

                _instruccionSQL.Parameters.AddWithValue("@Operacion", metodo);
                _instruccionSQL.Parameters.AddWithValue("@Cedula", cedula);
                _instruccionSQL.Parameters.AddWithValue("@Nombre", nombre);
                _instruccionSQL.Parameters.AddWithValue("@Apellidos", apellidos);
                _instruccionSQL.Parameters.AddWithValue("@Telefono", telefono);
                _instruccionSQL.Parameters.AddWithValue("@Correo", correo);
                _instruccionSQL.Parameters.AddWithValue("@Contraseña", contraseña);
                _instruccionSQL.Parameters.AddWithValue("@Fecha_Nacimiento", fecha_nacimiento);
                _instruccionSQL.Parameters.AddWithValue("@Tipo_Usuario", tipo_usuario);
                _instruccionSQL.Parameters.AddWithValue("@Estado", estado);

                // RowVersion (manejo nulo)
                if (RowVersionOriginal == null)
                {
                    _instruccionSQL.Parameters.Add("@RowVersionOriginal", SqlDbType.VarBinary, 8).Value = DBNull.Value;
                }
                else
                {
                    _instruccionSQL.Parameters.Add("@RowVersionOriginal", SqlDbType.VarBinary, 8).Value = RowVersionOriginal;
                }

                var outNversion = new SqlParameter("@nueva_version", SqlDbType.VarBinary, 8)
                {
                    Direction = ParameterDirection.Output
                };

                _instruccionSQL.Parameters.Add(outNversion);



                SqlDataReader reader = _instruccionSQL.ExecuteReader();

                if (reader.Read())
                {
                    mensaje = reader["Mensaje"].ToString();
                }

                reader.Close();

                if (outNversion.Value != DBNull.Value)
                {
                    nuevaVersion = (byte[])outNversion.Value;
                }

                _conexion.Close();


            }
            catch (Exception ex)
            {
                throw new Exception("Error insertando datos:" + ex.Message);
            }
        }

        #endregion

        #region "Método Login"

        public string Login(string correo, string contraseña, out string nombre, out string apellidos, out string telefono, out string tipo_usu, out string ced_usu, out DateTime fecha_nacimiento, out int estrellas, out byte[] rowVersion)
        {
            SqlCommand _instruccionSQL;
            String result = "";
            tipo_usu = "";
            ced_usu = "";
            nombre = "";
            apellidos = "";
            telefono = "";
            fecha_nacimiento = DateTime.MinValue;
            estrellas = 0;
            rowVersion = null;


            try
            {
                // Establece Conexión

                EstablecerConexion();



                // Instrucciones SQL

                _instruccionSQL = new SqlCommand("SP_Login_Usuario", _conexion);

                _instruccionSQL.CommandType = CommandType.StoredProcedure;

                // Asignar Valores


                _instruccionSQL.Parameters.AddWithValue("@Correo", correo);
                _instruccionSQL.Parameters.AddWithValue("@Contraseña", contraseña);

                SqlDataReader reader = _instruccionSQL.ExecuteReader();

                if (reader.Read())
                {

                    result = reader["Mensaje"].ToString();
                    tipo_usu = reader["Tipo_Usuario"]?.ToString();
                    ced_usu = reader["Cedula"]?.ToString();
                    nombre = reader["Nombre"]?.ToString();
                    apellidos = reader["Apellidos"]?.ToString();
                    telefono = reader["Telefono"]?.ToString();

                    if (DateTime.TryParse(reader["Fecha_Nacimiento"]?.ToString(), out DateTime fecha))
                    {
                        fecha_nacimiento = fecha;
                    }
                    if (int.TryParse(reader["Estrellas"]?.ToString(), out int est))
                    {
                        estrellas = est;
                    }

                    // Tomar RowVersion
                    if (reader["RowVersion"] != DBNull.Value)
                        rowVersion = (byte[])reader["RowVersion"];

                }

                reader.Close();
                _conexion.Close();



            }
            catch (Exception ex)
            {
                result = "Error al Validar" + ex.Message;
            }

            return result;
        }

        #endregion

        #region "Método Ofrecer Servicios"

        public string Ofrecer_Servicios(string cedula, int id_servicio, int id_provincia, out string mensaje)
        {
            SqlCommand _instruccionSQL;

            mensaje = "";


            try
            {
                // Establece Conexión

                EstablecerConexion();



                // Instrucciones SQL

                _instruccionSQL = new SqlCommand("Disp_Oferente", _conexion);

                _instruccionSQL.CommandType = CommandType.StoredProcedure;

                // Asignar Valores

                
                _instruccionSQL.Parameters.AddWithValue("@Cedula", cedula);
                _instruccionSQL.Parameters.AddWithValue("@ID_Servicio", id_servicio);
                _instruccionSQL.Parameters.AddWithValue("@Num_Provincia", id_provincia);



                SqlDataReader reader = _instruccionSQL.ExecuteReader();

                if (reader.Read())
                {

                    mensaje = reader["Mensaje"].ToString();

                }

                reader.Close();
                _conexion.Close();


            }


            catch (Exception ex)
            {
                mensaje = ("Error insertando datos:" + ex.Message);
            }

            return mensaje;

        }

        #endregion

        #region "Método Historial"

        public DataTable ObtenerHistorial(string cedula, string tipoUsuario)
        {
            SqlCommand _instruccionSQL;
            SqlDataAdapter adaptador;
            DataTable tabla = new DataTable();

            try
            {
                EstablecerConexion();

                _instruccionSQL = new SqlCommand("SP_Historial", _conexion);
                _instruccionSQL.CommandType = CommandType.StoredProcedure;

                _instruccionSQL.Parameters.AddWithValue("@Cedula", cedula);
                _instruccionSQL.Parameters.AddWithValue("@Tipo_Usuario", tipoUsuario);

                adaptador = new SqlDataAdapter(_instruccionSQL);
                adaptador.Fill(tabla);

                _conexion.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener historial: " + ex.Message);
            }

            return tabla;
        }


        #endregion

    }
}
