using Capa_Neogcio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_Admin_BD
{
    public partial class Formulario_web14 : System.Web.UI.Page
    {
        Clase_Usuarios obj_usuario = new Clase_Usuarios();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Cedula"] != null)
                {
                    txt_cedula.Text = Session["Cedula"].ToString();
                }

                Cargar_Servicios();
                Cargar_Provincias();

            }


        }

        #region "Método Cargar Servicios"

        public void Cargar_Servicios()
        {

            if (!IsPostBack)
            {

                // Método para Leer los Departamentos

                obj_usuario.LeeServicios();


                // Verifica que hay datos en la tabla antes de asignarlos al DropDownList

                if (obj_usuario.Tabla_Servicios != null && obj_usuario.Tabla_Servicios.Rows.Count > 0)
                {
                    // Asigna la tabla como fuente de datos

                    ddl_servicio.DataSource = obj_usuario.Tabla_Servicios;

                    // Campo para Mostrar

                    ddl_servicio.DataTextField = "Nombre_Servicio";

                    // Campo de valor

                    ddl_servicio.DataValueField = "ID_Servicio";

                    // Enlaza los datos al DropDownList

                    ddl_servicio.DataBind();
                }
                else
                {
                    // Limpia el DropDownList si no hay Datos

                    ddl_servicio.Items.Clear();

                    // Mensaje predeterminado

                    ddl_servicio.Items.Add(new ListItem("No hay datos disponibles", ""));
                }

            }
        }

        #endregion

        #region "Método Cargar Provincias"

        public void Cargar_Provincias()
        {

            if (!IsPostBack)
            {

                // Método para Leer los Departamentos

                obj_usuario.LeeProvincias();


                // Verifica que hay datos en la tabla antes de asignarlos al DropDownList

                if (obj_usuario.Tabla_Provincias != null && obj_usuario.Tabla_Provincias.Rows.Count > 0)
                {
                    // Asigna la tabla como fuente de datos

                    ddl_provincia.DataSource = obj_usuario.Tabla_Provincias;

                    // Campo para Mostrar

                    ddl_provincia.DataTextField = "Nombre_Provincia";

                    // Campo de valor

                    ddl_provincia.DataValueField = "Num_Provincia";

                    // Enlaza los datos al DropDownList

                    ddl_provincia.DataBind();
                }
                else
                {
                    // Limpia el DropDownList si no hay Datos

                    ddl_provincia.Items.Clear();

                    // Mensaje predeterminado

                    ddl_provincia.Items.Add(new ListItem("No hay datos disponibles", ""));
                }

            }
        }


        #endregion

        protected void btn_registrar_serv_Click(object sender, EventArgs e)
        {

            try
            {

                // Transferir de Interfaz a Objeto

                string cedula = txt_cedula.Text;
                int id_serv = Convert.ToInt32(ddl_servicio.SelectedValue);
                int id_provincia = Convert.ToInt32(ddl_provincia.SelectedValue);



                String mensaje = obj_usuario.Ofrecer_Serv(cedula, id_serv, id_provincia, out mensaje);

                lbl_error.Text = mensaje;

            }
            catch (Exception ex)

            {
                lbl_error.Text = ex.Message;
            }
        }
    }
}