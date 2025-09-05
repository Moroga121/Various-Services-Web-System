using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Interfaz_Administrador
{
    public partial class Frm_Principal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn_cerrar_sesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("../FRM_Principal.aspx");
        }

        protected void btn_redireccionar_Click(object sender, EventArgs e)
        {
            Response.Redirect("../FRM_Principal.aspx");
        }
    }
}