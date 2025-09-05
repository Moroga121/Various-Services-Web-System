using Capa_Neogcio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_Admin_BD
{
    public partial class Formulario_web12 : System.Web.UI.Page
    {
        //Instancias 
        Clase_Usuarios obj_usuarios = new Clase_Usuarios();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn_registrase_Click(object sender, EventArgs e)
        {
            try
            {



                // Transferir de Interfaz a Objeto
                obj_usuarios.Operacion = "Registrar"; ;
                obj_usuarios.Cedula = txt_cedula.Text;
                obj_usuarios.Nombre = txt_nombre.Text;
                obj_usuarios.Apellidos = txt_apellidos.Text;
                obj_usuarios.Telefono = txt_telefono.Text;
                obj_usuarios.Correo = txt_correo.Text;
                obj_usuarios.Contraseña = txt_contraseña.Text;
                obj_usuarios.Fecha_Nacimiento = DateTime.Parse(txt_fecha_nacimiento.Text);
                obj_usuarios.Tipo_usuario = ddl_tipo_usuario.Text;
                obj_usuarios.Estado = 1;



                // Validar en la Base de Datos

                obj_usuarios.ValidarDatos();

                // Escribir en la Base de Datos

                string mensaje = obj_usuarios.CrudBD();

                // Mostrar mensaje

                lbl_error.Text = mensaje;

                // Limpia los Datos Después de Registrar

                LimpiarDatos();

                if (lbl_error.Text == "Registrado con Éxito")
                {

                    Response.Redirect("FRM_Login.aspx");

                }





            }
            catch (Exception ex)
            {

                lbl_error.Text = ex.Message;

            }

        }
        public void LimpiarDatos()
        {

            txt_cedula.Text = "";
            txt_nombre.Text = "";
            txt_apellidos.Text = "";
            txt_telefono.Text = "";
            txt_correo.Text = "";
            txt_contraseña.Text = "";
            ddl_tipo_usuario.Text = "";
            txt_fecha_nacimiento.Text = "";

        }

    
    }
}