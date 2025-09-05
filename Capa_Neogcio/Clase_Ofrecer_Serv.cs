using Capa_Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Neogcio
{
    public class Clase_Ofrecer_Serv
    {
        //Identar
        Clase_Tabla_Info_Ofe obj_info = new Clase_Tabla_Info_Ofe();

        public DataTable ObtenerTarjetas(int? servicioID, int? provinciaID, bool topValorados)
        {
            return obj_info.ObtenerOferentes(servicioID, provinciaID, topValorados);
        }
    }
}
