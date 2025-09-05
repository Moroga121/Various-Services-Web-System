<%@ Page Title="" Language="C#" MasterPageFile="~/Maestra_Principal.Master" AutoEventWireup="true" CodeBehind="FRM_Login.aspx.cs" Inherits="Proyecto_Admin_BD.Formulario_web11" %>
<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
     <link href="InicioSesion_style.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div>
    <div class="wrapper">
        <div class="casillas">

             <header class="form-title">Inicio Sesion</header>

            <div id="Correo" class="input-box">

                <asp:TextBox CssClass="input-field" ID="txt_correo" runat="server" TextMode="Email" placeholder="Ingrese su Email"></asp:TextBox>

            </div>

            <div id="Contraseña" class="input-box">

                <asp:TextBox CssClass="input-field" ID="txt_contraseña" runat="server" TextMode="Password" placeholder="Ingrese una Contraseña"></asp:TextBox>

            </div>
            <div id="Botones" class="nav-button">
                <asp:Button CssClass="btn" ID="btn_iniciar" runat="server" Text="Iniciar Sesion" OnClick="btn_iniciar_Click" />
                <asp:Button CssClass="btn" ID="btn_registro" runat="server" Text="Registrarse" OnClick="btn_registro_Click" />

            </div>
            <div id="Label Error" class="labelerror">
                <asp:Label ID="lbl_error" runat="server" Text=""></asp:Label>
            </div>
        </div>

        <div class="mensaje-bienvenida">
            <h1 class="form-title">¡Bienvenido!</h1>
            <p>Iniciá sesión para acceder a todas las funciones y servicios que hemos preparado para vos.</p>
            <p>Desde aquí podrás gestionar tu perfil, consultar información personalizada y aprovechar al máximo nuestra plataforma.</p>
            <p><strong>¡Tu experiencia comienza ahora!</strong></p>
        </div>
    </div>


</div>
</asp:Content>
