<%@ Page Title="" Language="C#" MasterPageFile="~/Maestra_Principal.Master" AutoEventWireup="true" CodeBehind="FRM_Registrarse.aspx.cs" Inherits="Proyecto_Admin_BD.Formulario_web12" %>

<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
    <link href="Registro_Style.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div>

        <div class="wrapper">

            <div id="Cont_casillas" class="casillas">
                <header class="form-title">Registrarse</header>
                <div class="two-forms">

                    <div id="Nombre" class="input-box">

                        <asp:TextBox CssClass="input-field" ID="txt_nombre" runat="server" placeholder="Ingrese su Nombre"></asp:TextBox>

                    </div>

                    <div id="Apellidos" class="input-box">

                        <asp:TextBox CssClass="input-field" ID="txt_apellidos" runat="server" placeholder="Ingrese sus Apellidos"></asp:TextBox>

                    </div>



                </div>

                <div id="Cedula" class="input-box">

                    <asp:TextBox CssClass="input-field" ID="txt_cedula" runat="server" placeholder="Ingrese su Cedula"></asp:TextBox>

                </div>

                <div id="Telefono" class="input-box">

                    <asp:TextBox CssClass="input-field" ID="txt_telefono" runat="server" placeholder="Ingrese su Teléfono"></asp:TextBox>

                </div>

                <div id="Correo" class="input-box">

                    <asp:TextBox CssClass="input-field" ID="txt_correo" runat="server" TextMode="Email" placeholder="Ingrese su Email"></asp:TextBox>

                </div>

                <div id="Contraseña" class="input-box">

                    <asp:TextBox CssClass="input-field" ID="txt_contraseña" runat="server" TextMode="Password" placeholder="Ingrese una Contraseña"></asp:TextBox>

                </div>
                <div id="Fecha_Nacimiento">

<asp:TextBox CssClass="input-field" ID="txt_fecha_nacimiento" runat="server" TextMode="DateTime" placeholder="Ingrese la Fecha de Nacimiento"></asp:TextBox>
                </div>

                <div id="Tipo de Usuario" class="input-box">

                    <%--<asp:TextBox CssClass="input-field" ID="txt_tipo_usuario" runat="server" placeholder="Ingrese su Tipo_Usuario"></asp:TextBox>--%>
                    <asp:DropDownList CssClass="input-field" ID="ddl_tipo_usuario" runat="server">
                        <asp:ListItem>Cliente</asp:ListItem>
                        <asp:ListItem>Oferente</asp:ListItem>
                    </asp:DropDownList>

                </div>

                <div id="Botón Registro" class="input-box">
                    <asp:Button ID="btn_registrase" runat="server" Text="Registrarse" OnClick="btn_registrase_Click" />
                    <br />
                    <br />


                </div>
                <div id="Label Error" class="labelerror">
                    <asp:Label ID="lbl_error" runat="server" Text=""></asp:Label>
                </div>

            </div>
            <div class="logo">

                <img src="imagenes/logo.png" alt="Logo del sitio" class="logo_imagen" />
            </div>

        </div>
    </div>
</asp:Content>
