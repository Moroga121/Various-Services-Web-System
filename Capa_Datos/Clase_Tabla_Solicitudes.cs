using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Datos
{
    public class Clase_Tabla_Solicitudes
    {

        DataTable _tabla_solicitudes;
        DataSet _dsTablas = new DataSet();
        SqlConnection _conexion;

 
        #region "Propiedades"

        public DataTable Tabla_Solicitud { get => _tabla_solicitudes; set => _tabla_solicitudes = value; }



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

        public void LecturaBD(String ced_Oferente, String operacion,String usuario = null)
        {
            SqlDataAdapter _adaptador;
            SqlCommand _instruccionSQL;

            if (_dsTablas.Tables.Count > 0)
            {
                _dsTablas.Tables.Clear();
            }

            EstablecerConexion();

            // Usar procedimiento almacenado

            _instruccionSQL = new SqlCommand("SP_Mostrar_Solicitud", _conexion);
            _instruccionSQL.CommandType = CommandType.StoredProcedure;
            _instruccionSQL.Parameters.AddWithValue("@Ced", ced_Oferente);
            _instruccionSQL.Parameters.AddWithValue("@usuario", usuario);
            _instruccionSQL.Parameters.AddWithValue("@operacion", operacion);
            _adaptador = new SqlDataAdapter(_instruccionSQL);
            _adaptador.Fill(_dsTablas);

            if (_dsTablas.Tables.Count > 0)
            {
                _tabla_solicitudes = _dsTablas.Tables[0];
            }

            _conexion.Close();
        }

        #endregion

        #region "Método Solicitar Servicios"

        public void Solicitar_Servicio(string metodo, int ID_Soli, string ced_cli, string ced_ofe, string descripcion, float latitud, float longitud, string estado, DateTime FechaSoli, int id_servcicio ,out string mensaje)
        {
            SqlCommand _instruccionSQL;

            mensaje = "";

            try
            {
                // Establece Conexión

                EstablecerConexion();



                // Instrucciones SQL

                _instruccionSQL = new SqlCommand("SP_Solicitud_Servicio", _conexion);

                _instruccionSQL.CommandType = CommandType.StoredProcedure;

                // Asignar Valores

                _instruccionSQL.Parameters.AddWithValue("@Operacion", metodo);
                _instruccionSQL.Parameters.AddWithValue("@ID_Solicitud", ID_Soli);
                _instruccionSQL.Parameters.AddWithValue("@Cedula_Cliente", ced_cli);
                _instruccionSQL.Parameters.AddWithValue("@Cedula_Oferente", ced_ofe);
                _instruccionSQL.Parameters.AddWithValue("@Descrip", descripcion);
                _instruccionSQL.Parameters.AddWithValue("@Latitud", latitud);
                _instruccionSQL.Parameters.AddWithValue("@Longitud", longitud);
                _instruccionSQL.Parameters.AddWithValue("@Estado", estado);
                _instruccionSQL.Parameters.AddWithValue("@FechaSoli", FechaSoli);
                _instruccionSQL.Parameters.AddWithValue("@ID_Servicio", id_servcicio);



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
                throw new Exception("Error insertando datos:" + ex.Message);
            }
        }

        #endregion

        #region actualizar solicitud
        public void Actualizar_Estado_Solicitud(int ID_Soli, String estado, string cedula, byte[] rowVersionOriginal, out string mensaje, out byte[] nuevaVersion)
        {
            SqlCommand _instruccionSQL;
            mensaje = "";
            nuevaVersion = null;

            try
            {
                // Establece Conexión

                EstablecerConexion();



                // Instrucciones SQL

                _instruccionSQL = new SqlCommand("SP_Actualizar_Solicitud", _conexion);

                _instruccionSQL.CommandType = CommandType.StoredProcedure;

                // Asignar Valores


                _instruccionSQL.Parameters.AddWithValue("@Id_soli", ID_Soli);
                _instruccionSQL.Parameters.AddWithValue("@Cedula_Oferente", cedula);
                _instruccionSQL.Parameters.AddWithValue("@Estado", estado);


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
                throw new Exception("Error Actualizando datos:" + ex.Message);
            }
        }
        #endregion
    }
}
