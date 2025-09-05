<%@ Page Title="" Language="C#" MasterPageFile="~/Maestra_Principal.Master" AutoEventWireup="true" CodeBehind="FRM_MiPerfil.aspx.cs" Inherits="Proyecto_Admin_BD.Formulario_web16" %>

<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
    <link href="MiperfilStyle.css" rel="stylesheet" type="text/css" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div id="contenedor-flex">

        <!-- FORMULARIO PERFIL -->
        <div class="contenedor-formulario">
            <div id="Título">
                <p>Mi Perfil</p>
            </div>

            <div class="formulario-solicitud">
                <div class="campo">
                    <asp:Label ID="lbl_cedula" runat="server" CssClass="etiqueta" Text="Cédula" />
                    <asp:TextBox ID="txt_cedula" runat="server" CssClass="input-text" Enabled="False" />
                </div>
                <div class="campo">
                    <asp:Label ID="lbl_nombre" runat="server" CssClass="etiqueta" Text="Nombre" />
                    <asp:TextBox ID="txt_nombre" runat="server" CssClass="input-text" />
                </div>
                <div class="campo">
                    <asp:Label ID="lbl_apellidos" runat="server" CssClass="etiqueta" Text="Apellidos" />
                    <asp:TextBox ID="txt_apellidos" runat="server" CssClass="input-text" />
                </div>
                <div class="campo">
                    <asp:Label ID="lbl_telefono" runat="server" CssClass="etiqueta" Text="Teléfono" />
                    <asp:TextBox ID="txt_telefono" runat="server" CssClass="input-text" />
                </div>
                <div class="campo">
                    <asp:Label ID="lbl_correo" runat="server" CssClass="etiqueta" Text="Correo" />
                    <asp:TextBox ID="txt_correo" runat="server" CssClass="input-text" />
                </div>
                <div class="campo">
                    <asp:Label ID="lbl_contraseña" runat="server" CssClass="etiqueta" Text="Contraseña" />
                    <asp:TextBox ID="txt_contraseña" runat="server" CssClass="input-text" />
                </div>
                <div class="campo">

                    <asp:Label ID="lbl_fecha_nacimiento" runat="server" Text="Fecha_Nacimiento"></asp:Label>
                    <asp:TextBox ID="txt_fecha_nacimiento" runat="server" CssClass="input-text"></asp:TextBox>

                </div>

                <asp:HiddenField ID="hfRowVersion" runat="server" />

                <!-- Estrellas -->


                <div class="stars">
                    <%= GenerarEstrellas() %>
                </div>
                <div class="botones">
                    <asp:Button ID="btn_editar" runat="server" CssClass="aspNet-Button" Text="Editar" OnClick="btn_editar_Click" />
                </div>

                <div class="labelerror">
                    <asp:Label ID="lbl_error" runat="server" Text="" />
                </div>
            </div>
        </div>

        <!-- TABLA DE HISTORIAL -->
        <div class="Tabla">
            <div id="Título">
                <p>Historial Calificaciones</p>
            </div>
            <asp:GridView ID="gv_historial" runat="server" CssClass="gridview-estilo" />
        </div>

    </div>
</asp:Content>
