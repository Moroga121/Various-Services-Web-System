using Capa_Neogcio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_Admin_BD
{
    public partial class Formulario_web16 : System.Web.UI.Page
    {
        Clase_Usuarios obj_usuarios = new Clase_Usuarios();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                if (Session["Cedula"] != null)
                    txt_cedula.Text = Session["Cedula"].ToString();

                if (Session["Nombre"] != null)
                    txt_nombre.Text = Session["Nombre"].ToString();

                if (Session["Apellidos"] != null)
                    txt_apellidos.Text = Session["Apellidos"].ToString();

                if (Session["Telefono"] != null)
                    txt_telefono.Text = Session["Telefono"].ToString();

                if (Session["Correo"] != null)
                    txt_correo.Text = Session["Correo"].ToString();

                if (Session["Contraseña"] != null)
                    txt_contraseña.Text = Session["Contraseña"].ToString();

                if (Session["Fecha_Nacimiento"] != null)
                    txt_fecha_nacimiento.Text = Session["Fecha_Nacimiento"].ToString();

                // Guardar RowVersion en ViewState temporalmente si lo necesitas

                if (Session["RowVersionUsuario"] != null)
                {
                    ViewState["RowVersion"] = Session["RowVersionUsuario"];

                }



                //Cargar tabla historial
                cargarHistorialTrabajos();

            }

        }

        protected void btn_editar_Click(object sender, EventArgs e)
        {
            try
            {
                int estado = 1;

                // Transferir de Interfaz a Objeto

                obj_usuarios.Operacion = "Actualizar";
                obj_usuarios.Cedula = txt_cedula.Text;
                obj_usuarios.Nombre = txt_nombre.Text;
                obj_usuarios.Apellidos = txt_apellidos.Text;
                obj_usuarios.Telefono = txt_telefono.Text;
                obj_usuarios.Correo = txt_correo.Text;
                obj_usuarios.Contraseña = txt_contraseña.Text;
                obj_usuarios.Fecha_Nacimiento = DateTime.Parse(txt_fecha_nacimiento.Text);
                obj_usuarios.Tipo_usuario = Session["TipoUsuario"].ToString();
                obj_usuarios.RowVersionOriginal = (byte[])Session["RowVersionUsuario"];
                obj_usuarios.Estado = estado;




                // Validar en la Base de Datos

                obj_usuarios.ValidarDatos();

                // Escribir en la Base de Datos

                string mensaje = obj_usuarios.CrudBD();

                // Mostrar mensaje

                lbl_error.Text = mensaje;

                // Actualizar RowVersion en sesión después de editar

                Session["RowVersionUsuario"] = obj_usuarios.RowVersionOriginal;



            }
            catch (Exception ex)
            {
                lbl_error.Text = ex.Message;
            }


        }

        public void cargarHistorialTrabajos()
        {
            string cedula = Session["Cedula"]?.ToString();
            string tipo = Session["TipoUsuario"]?.ToString();

            if (!string.IsNullOrEmpty(cedula) && !string.IsNullOrEmpty(tipo))
            {
                DataTable historial = obj_usuarios.ConsultarHistorial(cedula, tipo);
                gv_historial.DataSource = historial;
                gv_historial.DataBind();
            }
        }
        public void LimpiarDatos()
        {
            txt_nombre.Text = "";
            txt_apellidos.Text = "";
            txt_telefono.Text = "";
            txt_correo.Text = "";
            txt_contraseña.Text = "";



        }
        protected string GenerarEstrellas()
        {
            object objPromedio = Session["Estrellas"];
            decimal prom = 0;
            if (objPromedio != null)
                prom = Convert.ToDecimal(objPromedio);

            int fullStars = (int)Math.Floor(prom);
            bool halfStar = (prom - fullStars) >= 0.5m;
            int emptyStars = 5 - fullStars - (halfStar ? 1 : 0);

            var sb = new System.Text.StringBuilder();
            sb.Append(new string('★', fullStars));
            if (halfStar) sb.Append('☆');
            sb.Append(new string('☆', emptyStars));
            return sb.ToString();
        }
    }
}