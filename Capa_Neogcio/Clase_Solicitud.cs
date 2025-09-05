using Capa_Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Neogcio
{
    public class Clase_Solicitud
    {

        // Variables de Trabajo

        int id_soli = 0;
        String _cedula_cliente = "";
        String _cedula_oferente = "";
        String _descripcion = "";
        DateTime _fecha_soli;
        float _latitud = 0;
        float _longitud = 0;
        String _estado = "";
        String _operacion = "";
        int _ID_servicio = 0;

        byte[] _rowVersionOriginal;

        Clase_Tabla_Info_Ofe tabla_info_ofe = new Clase_Tabla_Info_Ofe();
        Clase_Tabla_Solicitudes tabla_soli = new Clase_Tabla_Solicitudes();

        public DataTable Info_Ofe { get => tabla_info_ofe.Tabla_info_ofe; }

        public DataTable Solicitudes { get => tabla_soli.Tabla_Solicitud; }


        public string Cedula_cliente { get => _cedula_cliente; set => _cedula_cliente = value; }
        public string Cedula_oferente { get => _cedula_oferente; set => _cedula_oferente = value; }
        public DateTime Fecha_soli { get => _fecha_soli; set => _fecha_soli = value; }
        public float Latitud { get => _latitud; set => _latitud = value; }
        public float Longitud { get => _longitud; set => _longitud = value; }
        public int Id_soli { get => id_soli; set => id_soli = value; }
        public string Estado { get => _estado; set => _estado = value; }
        public string Operacion { get => _operacion; set => _operacion = value; }
        public string Descripcion { get => _descripcion; set => _descripcion = value; }
        public byte[] RowVersionOriginal { get => _rowVersionOriginal; set => _rowVersionOriginal = value; }
        public int ID_Servicio { get => _ID_servicio; set => _ID_servicio = value; }

        public void LeerInfo_Ofe(String cedula = null)
        {

            tabla_info_ofe.LecturaBD_Info_Ofe(cedula);


        }

        public string Solictar()
        {

            string mensaje;

            tabla_soli.Solicitar_Servicio(Operacion, Id_soli, Cedula_cliente, Cedula_oferente, Descripcion, Latitud, Longitud, Estado, Fecha_soli, ID_Servicio, out mensaje);

            return mensaje;
        }


        // Leer solicitudes para aceptar 
        public void leer_Solicitudes(String cedula_of,String operacion,String usuario = null)
        {
            tabla_soli.LecturaBD(cedula_of,operacion,usuario);
        }
        // Actualizar solicitud
        public string actualizar_Solicitud()
        {

            try
            {

                string mensaje;
                byte[] nuevaRowVersion;

                tabla_soli.Actualizar_Estado_Solicitud(id_soli, Estado, Cedula_oferente, RowVersionOriginal, out mensaje, out nuevaRowVersion);

                // Si hubo una actualización exitosa, actualiza la RowVersion original para uso posterior

                if (nuevaRowVersion != null)
                {
                    RowVersionOriginal = nuevaRowVersion;
                }

                return mensaje;

            } catch (Exception ex)
            {

                throw new Exception(ex.Message);

            }
            
            
        }
    }
}
