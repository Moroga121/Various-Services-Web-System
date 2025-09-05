using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_Datos;

namespace Capa_Neogcio
{
    public class Clase_Conexion_Negocio
    {

        
        String _tipo_usuario = "";

        #region "Propiedades"


        
        public string Tipo_usuario { get => _tipo_usuario; set => _tipo_usuario = value; }


        #endregion

        // Instancia



        #region "Métodos"

        public void EstablecerTipoUsuario(string tipoUsuario)
        {
            Tipo_usuario = tipoUsuario;  
            Clase_Conexion.Tipo_Usuario = tipoUsuario;
        }

        #endregion

    }
}
