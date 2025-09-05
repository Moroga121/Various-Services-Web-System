<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Frm_Principal.aspx.cs" Inherits="Interfaz_Administrador.Frm_Principal" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">

        <div>
            <div class="wrapper">
                <nav class="nav">
                    <div class="nav-logo">
                        <p>Sistema de Servicios Varios</p>
                    </div>

                    <div id="Links" class="nav-menu">
                        <ul>
                            <li><a href="#" class="link active">Home</a></li>

                            <li>
                                <a href="#" class="link">Mantenimientos</a>
                                <ul>
                                    <li><a href="Frm_Mantenimiento_Usuarios.aspx">Mantenimiento Usuarios</a></li>
                                    <li><a href="Frm_Mantenimientos_Servi.aspx">Mantenimiento de Servicios</a></li>
                                    <li><a href="#">Mantenimineto de Comentarios</a></li>
                                    <li><a href="#">Mantenimiento de Calificaciones</a></li>
                                </ul>
                            </li>

                            
                            <li><a href="#" class="link">Acerca de</a></li>
                        </ul>
                    </div>
                    
                </nav>
            </div>

        </div>


    </form>
</body>
</html>
