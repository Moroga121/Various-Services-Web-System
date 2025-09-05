using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Datos
{
    public class Clase_Tabla_Calificaciones
    {
        DataTable _tabla_calificaciones;
        DataSet _dsTablas = new DataSet();
        SqlConnection _conexion;

     

        #region "Propiedades"

        public DataTable Tabla_Calificaciones { get => _tabla_calificaciones; set => _tabla_calificaciones = value; }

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

            _instruccionSQL = new SqlCommand("Mostrar_Info_Calificaciones", _conexion);
            _instruccionSQL.CommandType = CommandType.StoredProcedure;

            _adaptador = new SqlDataAdapter(_instruccionSQL);
            _adaptador.Fill(_dsTablas);

            if (_dsTablas.Tables.Count > 0)
            {
                _tabla_calificaciones = _dsTablas.Tables[0];
            }

            _conexion.Close();
        }

        #endregion

        #region "Método Solicitar Servicios"

        public void Agregar_Calificacion( int ID_Soli, string ced_dor, string ced_ado, string Tipo_Cali, DateTime fecha_soli, string comentario, int estrellas)
        {
            SqlCommand _instruccionSQL;


            try 
            {
                // Establece Conexión

                EstablecerConexion();



                // Instrucciones SQL

                _instruccionSQL = new SqlCommand("SP_Insertar_Calificacion", _conexion);

                _instruccionSQL.CommandType = CommandType.StoredProcedure;

                // Asignar Valores

                _instruccionSQL.Parameters.AddWithValue("@ID_Soli", ID_Soli);
                _instruccionSQL.Parameters.AddWithValue("@ced_calificador", ced_dor);
                _instruccionSQL.Parameters.AddWithValue("@ced_calificado", ced_ado);
                _instruccionSQL.Parameters.AddWithValue("@Tipo_Cali", Tipo_Cali);
                _instruccionSQL.Parameters.AddWithValue("@fecha_cali", fecha_soli);
                _instruccionSQL.Parameters.AddWithValue("@comentario", comentario);
                _instruccionSQL.Parameters.AddWithValue("@estrelas", estrellas);


                // Ejecuta la Instrucción

                _instruccionSQL.ExecuteNonQuery();

                // Cierra la Conexión

                _conexion.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error insertando datos:" + ex.Message);
            }
        }

        #endregion


        #region "Método Eliminar Calificaciones"

        public void EliminarCalificacion(int ID_Cali)
        {
            SqlCommand _instruccionSQL;


            try
            {
                // Establece Conexión

                EstablecerConexion();



                // Instrucciones SQL

                _instruccionSQL = new SqlCommand("SP_Manejo_Calificaciones", _conexion);

                _instruccionSQL.CommandType = CommandType.StoredProcedure;

                // Asignar Valores

                _instruccionSQL.Parameters.AddWithValue("@ID_Calificacion", ID_Cali);
                


                // Ejecuta la Instrucción

                _instruccionSQL.ExecuteNonQuery();

                // Cierra la Conexión

                _conexion.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error insertando datos:" + ex.Message);
            }
        }



        #endregion

    }
}
