using Capa_Neogcio;
using System;
using System.Web.UI.WebControls;

namespace Interfaz_Administrador
{
    public partial class Frm_Mantenimientos_Servi : System.Web.UI.Page
    {

        Clase_Servicios obj_servicio = new Clase_Servicios();

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                obj_servicio.LeeDatosServicios();
                gv_servicios.DataSource = obj_servicio.TablaServicios;
                gv_servicios.DataBind();

                AsignarRowVersions();

                btn_actualizar.Visible = false;
                btn_eliminar.Visible = false;
                btn_registrar.Visible = true;
                lbl_id_servi.Visible = false;
                txt_id_servi.Visible = false;

            }

        }

        #region "Método para Asignar RowVersions"

        public void AsignarRowVersions()
        {
            foreach (GridViewRow row in gv_servicios.Rows)
            {
                var rowVersion = obj_servicio.TablaServicios.Rows[row.RowIndex]["RowVersion"] as byte[];
                row.Attributes["data-rowversion"] = Convert.ToBase64String(rowVersion);
            }
        }

        #endregion

        protected void btn_registrar_Click(object sender, EventArgs e)
        {

            try
            {

                // Transferir de Interfaz a Objeto

                obj_servicio.Operacion = "Registrar";
                obj_servicio.Nombre_servicio = txt_nombre_servicio.Text;
                obj_servicio.RowVersionOriginal = null;


                // Validar en la Base de Datos

                obj_servicio.Validacion();

                // Escribir en la Base de Datos

                obj_servicio.CrudBD();

                // Limpia los Datos Después de Registrar

                LimpiarDatos();

                //Recupera los Datos de la Base de Datos

                obj_servicio.LeeDatosServicios();
                gv_servicios.DataSource = obj_servicio.TablaServicios;
                gv_servicios.DataBind();

                AsignarRowVersions();

            }
            catch (Exception ex)
            {
                lbl_error.Text = ex.Message;
            }

        }

        protected void btn_actualizar_Click(object sender, EventArgs e)
        {

            try
            {

                // Transferir de Interfaz a Objeto

                obj_servicio.Operacion = "Actualizar";
                obj_servicio.Nombre_servicio = txt_nombre_servicio.Text;
                obj_servicio.IDServicio = int.Parse(txt_id_servi.Text);
                obj_servicio.RowVersionOriginal = (byte[])ViewState["RowVersion"];


                // Validar en la Base de Datos

                obj_servicio.Validacion();

                // Escribir en la Base de Datos

                 string mensaje = obj_servicio.CrudBD();

                // Mostrar mensaje

                lbl_error.Text = mensaje;

                // Limpia los Datos Después de Registrar

                LimpiarDatos();

                //Recupera los Datos de la Base de Datos

                obj_servicio.LeeDatosServicios();
                gv_servicios.DataSource = obj_servicio.TablaServicios;
                gv_servicios.DataBind();

                AsignarRowVersions();

            }
            catch (Exception ex)
            {
                lbl_error.Text = ex.Message;
            }

        }

        protected void btn_eliminar_Click(object sender, EventArgs e)
        {

            try
            {

                // Transferir de Interfaz a Objeto

                obj_servicio.Operacion = "Eliminar";
                obj_servicio.Nombre_servicio = txt_nombre_servicio.Text;
                obj_servicio.IDServicio = int.Parse(txt_id_servi.Text);
                obj_servicio.RowVersionOriginal = (byte[])ViewState["RowVersion"];

                // Validar en la Base de Datos

                obj_servicio.Validacion();

                // Escribir en la Base de Datos

                obj_servicio.CrudBD();

                // Limpia los Datos Después de Registrar

                LimpiarDatos();

                //Recupera los Datos de la Base de Datos

                obj_servicio.LeeDatosServicios();
                gv_servicios.DataSource = obj_servicio.TablaServicios;
                gv_servicios.DataBind();

                AsignarRowVersions();

            }
            catch (Exception ex)
            {
                lbl_error.Text = ex.Message;
            }

        }

        protected void btn_limpiar_Click(object sender, EventArgs e)
        {

            btn_registrar.Visible = true;
            btn_actualizar.Visible = false;
            btn_eliminar.Visible = false;
            lbl_id_servi.Visible = false;
            txt_id_servi.Visible = false;

            LimpiarDatos();

        }

        public void LimpiarDatos()
        {
            txt_nombre_servicio.Text = "";
            txt_id_servi.Text = "";

        }

        protected void gv_servicios_SelectedIndexChanged(object sender, EventArgs e)
        {
            btn_actualizar.Visible = true;
            btn_eliminar.Visible = true;
            btn_registrar.Visible = false;
            lbl_id_servi.Visible = true;
            txt_id_servi.Visible = true;

            ViewState["ID_Servicio"] = gv_servicios.SelectedRow.Cells[1].Text;
            txt_id_servi.Text = gv_servicios.SelectedRow.Cells[1].Text;
            txt_nombre_servicio.Text = gv_servicios.SelectedRow.Cells[2].Text;

            // Leer RowVersion del atributo data-rowversion

            string rowVersionBase64 = gv_servicios.SelectedRow.Attributes["data-rowversion"];
            if (!string.IsNullOrEmpty(rowVersionBase64))
            {
                ViewState["RowVersion"] = Convert.FromBase64String(rowVersionBase64);
            }

        }
    }
}