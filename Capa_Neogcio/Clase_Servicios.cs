using Capa_Datos;
using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace Capa_Neogcio
{
    public class Clase_Servicios
    {

        // Variables de Trabajo

        String _nombre_servicio = "";
        int _id_servicio = 0;
        String _operacion = "";
        byte[] _rowVersionOriginal;

        // Instancia

        Clase_Tabla_Servicios obj_servicios = new Clase_Tabla_Servicios();

        #region "Propiedades"

        public string Nombre_servicio { get => _nombre_servicio; set => _nombre_servicio = value; }

        public int IDServicio { get => _id_servicio; set => _id_servicio = value; }
        public string Operacion { get => _operacion; set => _operacion = value; }

        public byte[] RowVersionOriginal { get => _rowVersionOriginal; set => _rowVersionOriginal = value; }

        public DataTable TablaServicios { get => obj_servicios.TablaServicios; }

        #endregion

        #region "Método para Validar"

        public void Validacion()
        {
            if (String.IsNullOrEmpty(Nombre_servicio))
            {
                throw new Exception("El nombre del servicio no puede estar vacio");
            }

            if (Nombre_servicio.Trim().Length == 0)
            {
                throw new Exception("El nombre del servicio no puede tener espacios en blanco");
            }

            if (Nombre_servicio.Any(char.IsDigit))
            {
                throw new Exception("El nombre del servicio no puede tener dígitos");
            }


            if (!Regex.IsMatch(Nombre_servicio, @"^[a-zA-Z\s]+$"))
            {
                throw new Exception("El campo 'Nombre del Servicio' no debe contener caracteres especiales.");
            }


        }

        #endregion

        #region "Método Leer BD"

        public void LeeDatosServicios()
        {
            obj_servicios.LecturaBD();
        }

        #endregion

        #region "Método Crud Base de Datos"

        public string CrudBD()
        {

            try
            {

                string mensaje;
                byte[] nuevaRowVersion;

                obj_servicios.Crud_Servicios(Operacion, Nombre_servicio, IDServicio, RowVersionOriginal, out mensaje, out nuevaRowVersion);

                // Si hubo una actualización exitosa, actualiza la RowVersion original para uso posterior

                if (nuevaRowVersion != null)
                {
                    RowVersionOriginal = nuevaRowVersion;  
                }

                return mensaje;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);

            }

        }


        #endregion



    }
}
