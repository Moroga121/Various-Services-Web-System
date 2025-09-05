using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Capa_Neogcio;

namespace Interfaz_Administrador
{
    public partial class Frm_Mantenimiento_Usuarios : System.Web.UI.Page
    {
       Clase_Usuarios obj_usuarios = new Clase_Usuarios();

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                obj_usuarios.LeeDatosUsuarios();
                gv_usuarios.DataSource = obj_usuarios.TablaUsuarios;
                gv_usuarios.DataBind();

                btn_actualizar.Visible = false;
                btn_eliminar.Visible = false;
                btn_registrar.Visible = true;
            }

        }

        protected void gv_usuarios_SelectedIndexChanged(object sender, EventArgs e)
        {


            // Se Asignan los Datos a las Celdas para Seleccionar

            btn_actualizar.Visible = true;
            btn_eliminar.Visible = true;
            btn_registrar.Visible = false;

            txt_cedula.Text = gv_usuarios.SelectedRow.Cells[1].Text;
            txt_nombre.Text = gv_usuarios.SelectedRow.Cells[2].Text;
            txt_apellidos.Text = gv_usuarios.SelectedRow.Cells[3].Text;
            txt_telefono.Text = gv_usuarios.SelectedRow.Cells[4].Text;
            txt_correo.Text = gv_usuarios.SelectedRow.Cells[5].Text;
            txt_contraseña.Text = gv_usuarios.SelectedRow.Cells[6].Text;
            ddl_tipo_usuario.Text = gv_usuarios.SelectedRow.Cells[7].Text;
            ddl_estado_usu.Text = gv_usuarios.SelectedRow.Cells[8].Text;



        }

        protected void btn_registrar_Click(object sender, EventArgs e)
        {
            try
            {

                int estado = 0;

                // Transferir de Interfaz a Objeto

                obj_usuarios.Operacion = "Registrar";
                obj_usuarios.Cedula = txt_cedula.Text;
                obj_usuarios.Nombre = txt_nombre.Text;
                obj_usuarios.Apellidos = txt_apellidos.Text;
                obj_usuarios.Telefono = txt_telefono.Text;
                obj_usuarios.Correo = txt_correo.Text;
                obj_usuarios.Contraseña = txt_contraseña.Text;
                obj_usuarios.Tipo_usuario = ddl_tipo_usuario.Text;

                if (ddl_estado_usu.Text == "Activo")
                {

                    estado = 1;

                }

                else
                {

                    estado = 0;

                }

                obj_usuarios.Estado = estado;

                // Validar en la Base de Datos

                    obj_usuarios.ValidarDatos();

                // Escribir en la Base de Datos

                obj_usuarios.CrudBD();

                // Limpia los Datos Después de Registrar

                LimpiarDatos();

                //Recupera los Datos de la Base de Datos

                obj_usuarios.LeeDatosUsuarios();
                gv_usuarios.DataSource = obj_usuarios.TablaUsuarios;
                gv_usuarios.DataBind();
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


        }

        protected void btn_actualizar_Click(object sender, EventArgs e)
        {
            try
            {
                int estado = 0;

                // Transferir de Interfaz a Objeto

                obj_usuarios.Operacion = "Actualizar";
                obj_usuarios.Cedula = txt_cedula.Text;
                obj_usuarios.Nombre = txt_nombre.Text;
                obj_usuarios.Apellidos = txt_apellidos.Text;
                obj_usuarios.Telefono = txt_telefono.Text;
                obj_usuarios.Correo = txt_correo.Text;
                obj_usuarios.Contraseña = txt_contraseña.Text;
                obj_usuarios.Tipo_usuario = ddl_tipo_usuario.Text;
                if (ddl_estado_usu.Text == "Activo")
                {

                    estado = 1;

                }

                else
                {

                    estado = 0;

                }

                obj_usuarios.Estado = estado;

                // Validar en la Base de Datos

                obj_usuarios.ValidarDatos();

                // Escribir en la Base de Datos

                obj_usuarios.CrudBD();

                // Limpia los Datos Después de Registrar

                LimpiarDatos();

                //Recupera los Datos de la Base de Datos

                obj_usuarios.LeeDatosUsuarios();
                gv_usuarios.DataSource = obj_usuarios.TablaUsuarios;
                gv_usuarios.DataBind();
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
                int estado = 0;

                // Transferir de Interfaz a Objeto

                obj_usuarios.Operacion = "Eliminar";
                obj_usuarios.Cedula = txt_cedula.Text;
                obj_usuarios.Nombre = txt_nombre.Text;
                obj_usuarios.Apellidos = txt_apellidos.Text;
                obj_usuarios.Telefono = txt_telefono.Text;
                obj_usuarios.Correo = txt_correo.Text;
                obj_usuarios.Contraseña = txt_contraseña.Text;
                obj_usuarios.Tipo_usuario = ddl_tipo_usuario.Text;
                if (ddl_estado_usu.Text == "Activo")
                {

                    estado = 1;

                }

                else
                {

                    estado = 0;

                }

                obj_usuarios.Estado = estado;

                // Validar en la Base de Datos

                obj_usuarios.ValidarDatos();

                // Escribir en la Base de Datos

                obj_usuarios.CrudBD();

                // Limpia los Datos Después de Registrar

                LimpiarDatos();

                //Recupera los Datos de la Base de Datos

                obj_usuarios.LeeDatosUsuarios();
                gv_usuarios.DataSource = obj_usuarios.TablaUsuarios;
                gv_usuarios.DataBind();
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
            LimpiarDatos();
        }
    }
}