using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Datos
{
    public class Clase_Tabla_Servicios
    {

        DataTable _tabla_servicios;
        DataTable _tabla_info_ofe;
        DataSet _dsTablas = new DataSet();
        SqlConnection _conexion;

        

        #region "Propiedades"

        public DataTable TablaServicios { get => _tabla_servicios; set => _tabla_servicios = value; }
        public DataTable Tabla_info_ofe { get => _tabla_info_ofe; set => _tabla_info_ofe = value; }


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

            _instruccionSQL = new SqlCommand("SP_Mostrar_Servicios", _conexion);
            _instruccionSQL.CommandType = CommandType.StoredProcedure;

            _adaptador = new SqlDataAdapter(_instruccionSQL);
            _adaptador.Fill(_dsTablas);

            if (_dsTablas.Tables.Count > 0)
            {
                _tabla_servicios = _dsTablas.Tables[0];
            }

            _conexion.Close();
        }

        #endregion

        #region "Método de Lectura Info Oferente"

        public void LecturaBD_Info_Ofe()
        {
            SqlDataAdapter _adaptador;
            SqlCommand _instruccionSQL;

            if (_dsTablas.Tables.Count > 0)
            {
                _dsTablas.Tables.Clear();
            }

            EstablecerConexion();

            // Usar procedimiento almacenado

            _instruccionSQL = new SqlCommand("SP_Info_Oferentes", _conexion);
            _instruccionSQL.CommandType = CommandType.StoredProcedure;

            _adaptador = new SqlDataAdapter(_instruccionSQL);
            _adaptador.Fill(_dsTablas);

            if (_dsTablas.Tables.Count > 0)
            {
                _tabla_info_ofe = _dsTablas.Tables[0];
            }

            _conexion.Close();
        }

        #endregion

        #region "Método Crud Servicios"

        public void Crud_Servicios(string metodo, string nombre_servicio, int ID_Servicio, byte[] rowVersionOriginal, out string mensaje, out byte[] nuevaVersion)
        {
            SqlCommand _instruccionSQL;
            mensaje = "";
            nuevaVersion = null;

            try
            {
                // Establecer conexión
                EstablecerConexion();

                // Crear y configurar el comando
                _instruccionSQL = new SqlCommand("SP_Crud_Servicios", _conexion);
                _instruccionSQL.CommandType = CommandType.StoredProcedure;

                // Asignar parámetros
                _instruccionSQL.Parameters.AddWithValue("@Operacion", metodo);
                _instruccionSQL.Parameters.AddWithValue("@ID_Servicio", ID_Servicio);
                _instruccionSQL.Parameters.AddWithValue("@Nombre_Servicio", nombre_servicio);

                // RowVersion (manejo nulo)
                if (rowVersionOriginal == null)
                {
                    _instruccionSQL.Parameters.Add("@RowVersionOriginal", SqlDbType.VarBinary, 8).Value = DBNull.Value;
                }
                else
                {
                    _instruccionSQL.Parameters.Add("@RowVersionOriginal", SqlDbType.VarBinary, 8).Value = rowVersionOriginal;
                }

                // Parámetro de salida
                var outputParam = new SqlParameter("@nueva_version", SqlDbType.VarBinary, 8)
                {
                    Direction = ParameterDirection.Output
                };
                _instruccionSQL.Parameters.Add(outputParam);

                // Ejecutar y leer resultados
                SqlDataReader reader = _instruccionSQL.ExecuteReader();

                if (reader.Read())
                {
                    mensaje = reader["Mensaje"].ToString();
                }

                reader.Close();

                // Obtener la nueva versión después de cerrar el reader
                if (outputParam.Value != DBNull.Value)
                {
                    nuevaVersion = (byte[])outputParam.Value;
                }

                _conexion.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error insertando datos: " + ex.Message);
            }
        }

        #endregion

    }
}
