using Capa_Neogcio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_Admin_BD
{
    public partial class Formulario_web15 : System.Web.UI.Page
    {
        Clase_Solicitud obj_soli = new Clase_Solicitud();

        public void cargarTabla()
        {
            gv_soli.Visible = true;
            if (!IsPostBack)
            {
                if (Session["Cedula"] != null)
                {
                    txt_cedula_ofe.Text = Session["Cedula"].ToString();
                }

                obj_soli.leer_Solicitudes(Session["Cedula"].ToString(), "Actualizar");
                gv_soli.DataSource = obj_soli.Solicitudes;
                gv_soli.DataBind();

                AsignarRowVersions();

            }

        }


        #region "Método para Asignar RowVersions"

        public void AsignarRowVersions()
        {
            foreach (GridViewRow row in gv_soli.Rows)
            {
                var rowVersion = obj_soli.Solicitudes.Rows[row.RowIndex]["RowVersion"] as byte[];
                row.Attributes["data-rowversion"] = Convert.ToBase64String(rowVersion);
            }
        }

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            cargarTabla();
        }
        protected void btn_actualizar_Click(object sender, EventArgs e)
        {
            try
            {
                obj_soli.Id_soli = int.Parse(txt_id.Text);
                obj_soli.Estado = ddl_estado.Text;
                obj_soli.Cedula_oferente = txt_cedula_ofe.Text;
                obj_soli.RowVersionOriginal = (byte[])ViewState["RowVersion"];

                string mensaje = obj_soli.actualizar_Solicitud();

                // Mostrar mensaje

                lbl_error.Text = mensaje;

                LimpiarDatos();

                // actualizar tabla

                cargarTabla();
            }
            catch (Exception ex)
            {
                lbl_error.Text = ex.Message;
            }

        }


        protected void gv_soli_SelectedIndexChanged1(object sender, EventArgs e)
        {
            txt_id.Text = gv_soli.SelectedRow.Cells[1].Text;
            txt_cedula_cli.Text = gv_soli.SelectedRow.Cells[2].Text;
            txt_descripcion.Text = gv_soli.SelectedRow.Cells[5].Text;
            txt_latitud.Text = gv_soli.SelectedRow.Cells[6].Text;
            txt_longitud.Text = gv_soli.SelectedRow.Cells[7].Text;
            txt_fecha_solicitud.Text = gv_soli.SelectedRow.Cells[4].Text;
            ddl_estado.SelectedValue = gv_soli.SelectedRow.Cells[8].Text;

            // Leer RowVersion del atributo data-rowversion

            string rowVersionBase64 = gv_soli.SelectedRow.Attributes["data-rowversion"];
            if (!string.IsNullOrEmpty(rowVersionBase64))
            {
                ViewState["RowVersion"] = Convert.FromBase64String(rowVersionBase64);
            }

        }

        protected void ddl_estado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public void LimpiarDatos()
        {

            txt_id.Text = "";
            txt_cedula_cli.Text = "";
            txt_descripcion.Text = "";
            txt_latitud.Text = "";
            txt_longitud.Text = "";
            txt_fecha_solicitud.Text = "";


        }
    }
}