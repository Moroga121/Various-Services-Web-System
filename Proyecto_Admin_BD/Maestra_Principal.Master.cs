using System;

namespace Proyecto_Admin_BD
{
    public partial class Maestra_Principal : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 1) Detecta si la página actual es FRM_Login.aspx
                string ruta = Request.AppRelativeCurrentExecutionFilePath;  // p. ej. "~/FRM_Login.aspx"
                bool esLogin = !ruta.Equals("~/FRM_Principal.aspx", StringComparison.OrdinalIgnoreCase);

                // 2) Oculta o muestra controles en la MasterPage
                btn_iniciar_sesion.Visible = !esLogin;  // NO mostrar “Iniciar Sesión” en la propia página de login
                btn_cerrar_sesion.Visible = !esLogin && Session["TipoUsuario"] != null;

                // Ocultar todo por defecto
                link_ofrecer_serv.Visible = false;
                link_solicitar_serv.Visible = false;
                link_solicitudes.Visible = false;
                link_calificaciones.Visible = false;
                link_mi_perfil.Visible = false;
                btn_administrar.Visible = false;


                // Leer el tipo de usuario de la sesión

                string tipoUsuario = Session["TipoUsuario"] != null ? Session["TipoUsuario"].ToString() : "";
                string isLogged = (!string.IsNullOrEmpty(tipoUsuario)).ToString().ToLower();
                //Ejecutar script para verificar el inicio de sesion

                if (!string.IsNullOrEmpty(tipoUsuario))
                {

                    btn_iniciar_sesion.Visible = false;
                    btn_cerrar_sesion.Visible = true;

                    // Mostrar links según el tipo de usuario

                    if (tipoUsuario == "Oferente")
                    {
                        link_calificaciones.Visible = true;
                        link_ofrecer_serv.Visible = true;
                        link_solicitudes.Visible = true;
                        link_mi_perfil.Visible = true;
                    }
                    else if (tipoUsuario == "Cliente")
                    {
                        link_calificaciones.Visible = true;
                        link_solicitar_serv.Visible = true;
                        link_ofrecer_serv.Visible = false;
                        link_mi_perfil.Visible = true;
                    }
                    else if (tipoUsuario == "Administrador")
                    {
                        btn_administrar.Visible = true;
                    }


                }


            }
        }

        protected void btn_iniciar_sesion_Click(object sender, EventArgs e)
        {

            Response.Redirect("/FRM_Login.aspx");


        }

        protected void btn_cerrar_sesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("/FRM_Principal.aspx");
        }

        protected void btn_administrar_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Interfaz_Administrador/Frm_Principal.aspx");
        }
    }
}