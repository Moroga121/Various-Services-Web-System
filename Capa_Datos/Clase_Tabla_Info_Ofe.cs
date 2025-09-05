using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Datos
{
    public class Clase_Tabla_Info_Ofe
    {
        
        DataTable _tabla_info_ofe;
        DataSet _dsTablas = new DataSet();
        SqlConnection _conexion;

        // Server                // Conexión de Confianza      // Base de Datos 
        

        #region "Propiedades"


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

        #region "Método de Lectura Info Oferente"

        public void LecturaBD_Info_Ofe(String cedula = null)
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
            _instruccionSQL.Parameters.AddWithValue("@ced_ofe",cedula);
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

        #region Metodo Cargar tarjetas
        public DataTable ObtenerOferentes(int? servicioID, int? provinciaID, bool topValorados)
        {
            // Establece Conexión

            EstablecerConexion();

            SqlCommand cmd = new SqlCommand("SP_MostrarOferentes", _conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ServicioID", (object)servicioID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProvinciaID", (object)provinciaID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TopValorados", topValorados);


               cmd.ExecuteNonQuery();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;

            
        }

        #endregion

    }
}
