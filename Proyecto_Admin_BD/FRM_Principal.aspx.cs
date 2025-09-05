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
    public partial class Formulario_web1 : System.Web.UI.Page
    {
        Clase_Ofrecer_Serv objOfServ = new Clase_Ofrecer_Serv();
        Clase_Conexion_Negocio objConNegocio = new Clase_Conexion_Negocio();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                MostrarTarjetas();
            
                // Leer el tipo de usuario de la sesión

                string tipoUsuario = Session["TipoUsuario"] != null ? Session["TipoUsuario"].ToString() : "";
                string isLogged = (!string.IsNullOrEmpty(tipoUsuario)).ToString().ToLower();
                //Ejecutar script para verificar el inicio de sesion
                VerificarInisioSesion(isLogged, tipoUsuario);

                //mandar el tipo de usuario para el tipo de conexion
                objConNegocio.EstablecerTipoUsuario(tipoUsuario);


            }

        }
        public void VerificarInisioSesion(String isLogged, string tipoUsuario)
        {
            string script = $@"
        <script type='text/javascript'>
            var isLogged = {isLogged};
            var userType = '{tipoUsuario}';

            function requireLoginAndClient() {{
                if (!isLogged) {{
                    alert('Debe iniciar sesión primero.');
                    return false;
                }}
                if (userType !== 'Cliente') {{
                    alert('Solo los clientes pueden acceder a este enlace.');
                    return false;
                }}
                return true;
            }}
        </script>";

            litScript.Text = script;
        }

        public void MostrarTarjetas()
        {
            //Mostrar mejor valorados
            DataTable dt_MV = objOfServ.ObtenerTarjetas(null, null, true);
            rptMejorV.DataSource = dt_MV;
            rptMejorV.DataBind();
            //Mostrar pintores mejor valorados
            DataTable dt_P = objOfServ.ObtenerTarjetas(2, null, true);
            rptPintores.DataSource = dt_P;
            rptPintores.DataSource = dt_P;
            rptPintores.DataBind();
            ////Mostrar Fontaneros mejor valorados
            DataTable dt_F = objOfServ.ObtenerTarjetas(3, null, true);
            rptFontaneros.DataSource = dt_F;
            rptFontaneros.DataBind();
            ////Mostrar empleadas mejor valorados
            DataTable dt_Em = objOfServ.ObtenerTarjetas(4, null, true);
            rptEmplDomes.DataSource = dt_Em;
            rptEmplDomes.DataBind();

        }

        protected void btn_registro_Click(object sender, EventArgs e)
        {
            Response.Redirect("Frm_Registro.aspx");
        }
        protected void btn_inicio_Click(object sender, EventArgs e)
        {
            Response.Redirect("Frm_InicioSesion.aspx");
        }

        protected void btn_cerrar_sesion_Click(object sender, EventArgs e)
        {

            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");

        }

        protected void btn_administrar_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Interfaz_Administrador/Frm_Principal.aspx");
        }
       
        protected string GenerarEstrellas(object objPromedio)
        {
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