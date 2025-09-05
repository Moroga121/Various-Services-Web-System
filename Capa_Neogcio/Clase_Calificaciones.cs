using Capa_Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Neogcio
{
    public class Clase_Calificaciones
    {
        // Variables de Trabajo

        int id_soli = 0;
        String _cedula_dor = "";
        String _cedula_ado = "";
        String _tipo_cali = "";
        DateTime _fecha_soli;
        String _comentario = "";
        int estrellas = 0;

        Clase_Tabla_Calificaciones obj_Cal = new Clase_Tabla_Calificaciones();  
 
        #region Propiedades 
        public int Id_soli { get => id_soli; set => id_soli = value; }
        public string Cedula_dor { get => _cedula_dor; set => _cedula_dor = value; }
        public string Cedula_ado { get => _cedula_ado; set => _cedula_ado = value; }
        public string Tipo_cali { get => _tipo_cali; set => _tipo_cali = value; }
        public DateTime Fecha_soli { get => _fecha_soli; set => _fecha_soli = value; }
        public string Comentario { get => _comentario; set => _comentario = value; }
        public int Estrellas { get => estrellas; set => estrellas = value; }
        public DataTable Tabla_Calificaciones { get => obj_Cal.Tabla_Calificaciones; }
        #endregion
        #region Metodo cargar calificacion
        public void Cargar_Cal()
        {
            obj_Cal.Agregar_Calificacion(Id_soli,Cedula_dor,Cedula_ado,Tipo_cali,Fecha_soli,Comentario,Estrellas);
        }


        #endregion

        #region "Método para Leer Calificación"

        public void LeeDatosCalificacion()
        {
            obj_Cal.LecturaBD();
        }

        #endregion

        #region "Método para Eliminar Calificaciones"


        public void EliminarCali()
        {

            obj_Cal.EliminarCalificacion(Id_soli);

        }


        #endregion
    }
}
