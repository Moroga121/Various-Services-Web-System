using Capa_Neogcio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Proyecto_Admin_BD
{
    public partial class Formulario_web13 : System.Web.UI.Page
    {
        Clase_Solicitud obj_soli = new Clase_Solicitud();
        Clase_Calificaciones obj_cali = new Clase_Calificaciones();
        protected void Page_Load(object sender, EventArgs e)
        {
            string tipo = Session["TipoUsuario"]?.ToString();

            if (!string.IsNullOrEmpty(tipo))
            {

                if (tipo == "Oferente")
                {
                    pnlOferente.Visible = true;
                    pnlCliente.Visible = false;
                    cargar_tabla(gv_Cargar_Soli_Of, "Oferente");
                }
                else if (tipo == "Cliente")
                {
                    pnlOferente.Visible = false;
                    pnlCliente.Visible = true;
                    cargar_tabla(gv_Cargar_Soli_Cli, "Cliente");

                }

            }
        }
        public void cargar_tabla(GridView tabla, String usuario)
        {
            gv_Cargar_Soli_Of.Visible = true;
            if (!IsPostBack)
            {
                obj_soli.leer_Solicitudes(Session["Cedula"].ToString(), "Calificar", usuario);
                tabla.DataSource = obj_soli.Solicitudes;
                tabla.DataBind();

            }
        }
        public void VaciarCasillas()
        {
            txtCedCalificado.Text = "";
            txtCedCalificado.Text = "";
            txtCedCalificador_cli.Text = "";
            txtCedCalificado_cli.Text = "";
            txtComentario.Text = string.Empty;
            txtComentario_cli.Text = string.Empty;
            txtFechaCliente.Text = string.Empty;
            txtFechaOferente.Text = string.Empty;
            txtIdSoli.Text = string.Empty;
            txtIdSoli_cli.Text = string.Empty;
            txtServicio_cli.Text = string.Empty;
            txtTrabajo.Text = string.Empty;

        }
        protected void gv_Cargar_Soli_Of_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtIdSoli.Text = gv_Cargar_Soli_Of.SelectedRow.Cells[1].Text;
            txtCedCalificador.Text = gv_Cargar_Soli_Of.SelectedRow.Cells[3].Text;
            txtCedCalificado.Text = gv_Cargar_Soli_Of.SelectedRow.Cells[2].Text;
            txtFechaOferente.Text = gv_Cargar_Soli_Of.SelectedRow.Cells[4].Text;
            txtTrabajo.Text = gv_Cargar_Soli_Of.SelectedRow.Cells[5].Text;
        }

        protected void gv_Cargar_Soli_Cli_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtIdSoli_cli.Text = gv_Cargar_Soli_Cli.SelectedRow.Cells[1].Text;
            txtCedCalificador_cli.Text = gv_Cargar_Soli_Cli.SelectedRow.Cells[2].Text;
            txtCedCalificado_cli.Text = gv_Cargar_Soli_Cli.SelectedRow.Cells[3].Text;
            txtFechaCliente.Text = gv_Cargar_Soli_Cli.SelectedRow.Cells[4].Text;
            txtServicio_cli.Text = gv_Cargar_Soli_Cli.SelectedRow.Cells[5].Text;
        }

        protected void btnEnviarO_Click(object sender, EventArgs e)
        {
            //Crear comentario
            if (!string.IsNullOrEmpty(txtIdSoli.Text))
            {
                String comentario = "", respeto = "El cliente me trató con respeto\n", pago = "El cliente pagó el trabajo completo\n";

                obj_cali.Id_soli = int.Parse(txtIdSoli.Text);
                obj_cali.Cedula_dor = txtCedCalificador.Text;
                obj_cali.Cedula_ado = txtCedCalificado.Text;
                obj_cali.Tipo_cali = "Cliente";
                obj_cali.Fecha_soli = DateTime.Parse(txtFechaOferente.Text);
                //Crear comentario
                if (chkRespetoCliente.Checked)
                {
                    comentario += respeto;
                }
                if (chkPagoCompleto.Checked)
                {
                    comentario += pago;
                }
                comentario += txtComentario.Text;
                obj_cali.Comentario = comentario;
                // Seleccionar las estrellas que obtuvo
                int estrellas = 1;
                string estrellasSeleccionadas = Request.Form["estrellasO"];

                if (!string.IsNullOrEmpty(estrellasSeleccionadas))
                {
                    estrellas = int.Parse(estrellasSeleccionadas);
                }
                obj_cali.Estrellas = estrellas;
                //Llamar al metodo
                obj_cali.Cargar_Cal();
                //Vaciar casillas
                VaciarCasillas();
            }
            else
            {
                lblError.Text = "Debes seleccionar primero.";
            }

        }

        protected void btnEnviarC_Click(object sender, EventArgs e)
        {
            //Crear comentario
            if (!string.IsNullOrEmpty(txtIdSoli_cli.Text))
            {
                String comentario = "", respeto = "El oferente me trató con respeto\n", costo = "El costo fue justo\n", cumplio = "Cumplió con lo solicitado\n";

                obj_cali.Id_soli = int.Parse(txtIdSoli_cli.Text);
                obj_cali.Cedula_dor = txtCedCalificador_cli.Text;
                obj_cali.Cedula_ado = txtCedCalificado_cli.Text;
                obj_cali.Tipo_cali = "Oferente";
                obj_cali.Fecha_soli = DateTime.Parse(txtFechaCliente.Text);
                //Crear comentario
                if (chkRespetoOferente.Checked)
                {
                    comentario += respeto;
                }
                if (chkCostoJusto.Checked)
                {
                    comentario += costo;
                }
                if (chkCumplio.Checked)
                {
                    comentario += cumplio;
                }
                comentario += txtComentario_cli.Text;
                obj_cali.Comentario = comentario;
                // Seleccionar las estrellas que obtuvo
                int estrellas = 1;
                string estrellasSeleccionadas = Request.Form["estrellasC"];

                if (!string.IsNullOrEmpty(estrellasSeleccionadas))
                {
                    estrellas = int.Parse(estrellasSeleccionadas);
                }
                obj_cali.Estrellas = estrellas;
                //Llamar al metodo
                obj_cali.Cargar_Cal();
                //Vaciar casillas
                VaciarCasillas();
            }
            else
            {
                lblError_cli.Text = "Debes seleccionar primero.";
            }

        }
    }
}