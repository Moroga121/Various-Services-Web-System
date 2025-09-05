using Capa_Neogcio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_Admin_BD.Interfaz_Administrador
{
    public partial class Frm_Manejo_Calificaciones : System.Web.UI.Page
    {
        Clase_Calificaciones obj_calificaion = new Clase_Calificaciones();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                obj_calificaion.LeeDatosCalificacion();
                gv_calificaciones.DataSource = obj_calificaion.Tabla_Calificaciones;
                gv_calificaciones.DataBind();


            }
        }

        protected void btn_eliminar_Click(object sender, EventArgs e)
        {
            try
            {

                obj_calificaion.Id_soli = int.Parse(txt_calificacion.Text);

                obj_calificaion.EliminarCali();

                obj_calificaion.LeeDatosCalificacion();
                gv_calificaciones.DataSource = obj_calificaion.Tabla_Calificaciones;
                gv_calificaciones.DataBind();



            }
            catch (Exception ex)
            {
                lbl_error.Text = ex.Message;
            }
        }

        protected void gv_calificaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            txt_calificacion.Text = gv_calificaciones.SelectedRow.Cells[1].Text;
            txt_solicitud.Text = gv_calificaciones.SelectedRow.Cells[2].Text;
            txt_cedula_calificador.Text = gv_calificaciones.SelectedRow.Cells[3].Text;
            txt_cedula_calificado.Text = gv_calificaciones.SelectedRow.Cells[4].Text;
            txt_tipo_calificado.Text = gv_calificaciones.SelectedRow.Cells[5].Text;
            cld_fecha_calificacion.SelectedDate = DateTime.Parse(gv_calificaciones.SelectedRow.Cells[6].Text);
            txt_comentario.Text = gv_calificaciones.SelectedRow.Cells[7].Text;
            rblEstrellas.SelectedValue = gv_calificaciones.SelectedRow.Cells[8].Text;
        }
    }
}