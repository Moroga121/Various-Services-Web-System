<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Frm_Principal.aspx.cs" Inherits="Interfaz_Administrador.Frm_Principal" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <link href="../Principal_style.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">

        <div>
    <div class="wrapper">
        <nav class="nav">
            <div class="nav-left-group">
                <div id="Links" class="nav-menu">
                    <ul>
                        <li>
                            <a href="#" class="link">
                                <img src="../imagenes/home.png" alt="Imagen Home" class="nav-home" />
                            </a>
                            <ul>
                                <li><a href="/Interfaz_Administrador/Frm_Mantenimiento_Usuarios.aspx">M.Usuarios</a></li>
                                <li><a href="/Interfaz_Administrador/Frm_Mantenimientos_Servi.aspx">M.Servicios</a></li>
                               <li><a href="/Interfaz_Administrador/Frm_Manejo_Calificaciones.aspx">M.Comentarios</a></li>
                            </ul>
                        </li>
                    </ul>
                </div>
                <div class="nav-logo">
                    <img src="../imagenes/logo_f.jpg" alt="Logo del sitio" class="nav-logo" />
                </div>
            </div>
            <div class="search-container">
                <form action="/buscar" method="GET">
                    <input type="text" name="q" class="search-box" placeholder="Buscar...">
                    <button type="submit" class="search-button">Buscar</button>
                </form>
            </div>
            <div id="Botones" class="nav-button">

                <asp:Button CssClass="btn" ID="btn_cerrar_sesion" runat="server" Text="Cerrar Sesion" OnClick="btn_cerrar_sesion_Click" />
               <asp:Button  CssClass="btn" ID="btn_redireccionar" runat="server" Text="Inicio" OnClick="btn_redireccionar_Click" />
            </div>

        </nav>
    </div>
</div>


    </form>
</body>
</html>
