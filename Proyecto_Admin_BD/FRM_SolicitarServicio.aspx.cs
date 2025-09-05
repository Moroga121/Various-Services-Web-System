using Capa_Neogcio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_Admin_BD
{
    public partial class Formulario_web17 : System.Web.UI.Page
    {
        Clase_Solicitud obj_soli = new Clase_Solicitud();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                

                // 1) Cargo la cédula del cliente desde sesión:
                if (Session["Cedula"] != null)
                    txt_ced_client.Text = Session["Cedula"].ToString();

                // 2) Si vengo del link y traigo cedOferente, coloco directamente:
                var qs = Request.QueryString["cedOferente"];
                if (!string.IsNullOrEmpty(qs))
                {
                    txt_ced_oferente.Text = qs;



                    obj_soli.LeerInfo_Ofe(qs);
                    gv_ofe.DataSource = obj_soli.Info_Ofe;
                    gv_ofe.DataBind();
                }
                else
                {
                    // 3) Si no viene querystring, muestro todo el GridView
                    obj_soli.LeerInfo_Ofe();
                    gv_ofe.DataSource = obj_soli.Info_Ofe;
                    gv_ofe.DataBind();
                }
            }

        }

        protected void gv_ofe_SelectedIndexChanged(object sender, EventArgs e)
        {
            txt_ced_oferente.Text = gv_ofe.SelectedRow.Cells[1].Text;
            txt_latitud.Text = gv_ofe.SelectedRow.Cells[6].Text;
            txt_longitud.Text = gv_ofe.SelectedRow.Cells[7].Text;
            lblOficio.Text = gv_ofe.SelectedRow.Cells[3].Text;
            txt_id_Servicio.Text = gv_ofe.SelectedRow.Cells[4].Text;


        }

        protected void btn_solicitar_Click(object sender, EventArgs e)
        {
            try
            {

                obj_soli.Operacion = "Registrar";
                obj_soli.Cedula_cliente = txt_ced_client.Text;
                obj_soli.Cedula_oferente = txt_ced_oferente.Text;
                obj_soli.Descripcion = txt_desc_soli.Text;
                obj_soli.Latitud = float.Parse(txt_latitud.Text);
                obj_soli.Longitud = float.Parse(txt_longitud.Text);
                obj_soli.Fecha_soli = DateTime.Parse(txt_fecha_soli.Text);
                obj_soli.ID_Servicio = int.Parse(txt_id_Servicio.Text);

                obj_soli.Estado = "En Revision";


                // Escribir en la Base de Datos

                string mensaje = obj_soli.Solictar();

                // Mostrar mensaje

                lbl_error.Text = mensaje;

                // Limpia los Datos Después de Registrar

                LimpiarDatos();
            }
            catch (Exception ex)
            {
                lbl_error.Text = ex.Message;
            }
        }

        public void LimpiarDatos()
        {
            txt_ced_oferente.Text = "";
            txt_desc_soli.Text = "";
            txt_latitud.Text = "";
            txt_longitud.Text = "";
            txt_fecha_soli.Text = "";
            txt_id_Servicio.Text = "";
        }

        protected void btn_limpiar_datos_Click(object sender, EventArgs e)
        {
            LimpiarDatos();
        }
    }
}