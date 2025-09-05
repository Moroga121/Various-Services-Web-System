using Capa_Neogcio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_Admin_BD
{
    public partial class Formulario_web11 : System.Web.UI.Page
    {
        Clase_Usuarios obj_usuarios = new Clase_Usuarios();
        Clase_Conexion_Negocio objConNegocio = new Clase_Conexion_Negocio();
        protected void Page_Load(object sender, EventArgs e)
        {
            

        }


        protected void btn_iniciar_Click(object sender, EventArgs e)
        {
            String correo = txt_correo.Text;
            String contraseña = txt_contraseña.Text;

            String tipo_usu ="";
            String ced;
            String nombre;
            String apellidos;
            String telefono;
            DateTime fecha_nacimiento;
            int estrellas;
            byte[] rowVersion;

            String mensaje = obj_usuarios.Login(correo, contraseña, out nombre, out apellidos, out telefono, out tipo_usu, out ced, out fecha_nacimiento,out estrellas, out rowVersion);

            lbl_error.Text = mensaje;
            objConNegocio.EstablecerTipoUsuario(tipo_usu);
            if (mensaje == "Bienvenido al Sistema")
            {
                Session["Nombre"] = nombre;
                Session["Apellidos"] = apellidos;
                Session["Telefono"] = telefono;
                Session["Correo"] = correo;
                Session["Contraseña"] = contraseña;
                Session["TipoUsuario"] = tipo_usu;
                Session["Cedula"] = ced;
                Session["Fecha_Nacimiento"] = fecha_nacimiento;
                Session["Estrellas"] = estrellas;
                Session["RowVersionUsuario"] = rowVersion;


                if (tipo_usu == "Administrador")
                {

                    Response.Redirect("http://localhost:52741/Interfaz_Administrador/Frm_Principal.aspx");


                }

                else if (tipo_usu == "Cliente" || tipo_usu == "Oferente")
                {

                    Response.Redirect("http://localhost:52741/Frm_Principal.aspx");

                }

                else
                {
                    lbl_error.Text = "Tipo de Usuario no Existente";
                }

            }
        }

        protected void btn_registro_Click(object sender, EventArgs e)
        {
            Response.Redirect("/FRM_Registrarse.aspx");
        }
    }
}