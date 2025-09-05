<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Frm_Manejo_Calificaciones.aspx.cs" Inherits="Proyecto_Admin_BD.Interfaz_Administrador.Frm_Manejo_Calificaciones" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Manejo de Comentarios</title>
    <!-- Enlaza el CSS actualizado -->
    <link href="../Mentenimiento_Admin_Style.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <!-- Botón de inicio fijo -->
    <a href="/Interfaz_Administrador/Frm_Principal.aspx" class="btn-home">Inicio</a>

    <form id="form1" runat="server">
        <!-- Contenedor flex para formulario y tabla -->
        <div id="contenedor-flex">

            <!-- 1. Formulario de Manejo de Comentarios -->
            <div class="contenedor-formulario">
                <!-- Título del formulario -->
                <div id="Título">
                    <p>Manejo de Comentarios</p>
                </div>

                <!-- Campos del formulario -->
                <div class="formulario-solicitud">
                    <div>
                        <asp:Label ID="lbl_id_ca" runat="server" CssClass="etiqueta" Text="ID Calificacion" />
                        <asp:TextBox ID="txt_calificacion" runat="server" CssClass="input-text" Enabled="False" />
                    </div>
                    <div>
                        <asp:Label ID="lbl_solicitud" runat="server" CssClass="etiqueta" Text="ID Solicitud" />
                        <asp:TextBox ID="txt_solicitud" runat="server" CssClass="input-text" Enabled="False" />
                    </div>
                    <div>
                        <asp:Label ID="lbl_cedula_calificador" runat="server" CssClass="etiqueta" Text="Cedula Calificador" />
                        <asp:TextBox ID="txt_cedula_calificador" runat="server" CssClass="input-text" Enabled="False" />
                    </div>
                    <div>
                        <asp:Label ID="lbl_cedula_calificado" runat="server" CssClass="etiqueta" Text="Cedula Calificado" />
                        <asp:TextBox ID="txt_cedula_calificado" runat="server" CssClass="input-text" Enabled="False" />
                    </div>
                    <div>
                        <asp:Label ID="lbl_tipo_calificado" runat="server" CssClass="etiqueta" Text="Tipo Calificado" />
                        <asp:TextBox ID="txt_tipo_calificado" runat="server" CssClass="input-text" Enabled="False" />
                    </div>
                    <div>
                        <asp:Label ID="lbl_fecha_calificacion" runat="server" CssClass="etiqueta" Text="Fecha Calificación" />
                        <asp:Calendar ID="cld_fecha_calificacion" runat="server" CssClass="aspNet-Calendar" Enabled="False" />
                    </div>
                    <div>
                        <asp:Label ID="lbl_comentario" runat="server" CssClass="etiqueta" Text="Comentario" /><br />
                        <asp:TextBox ID="txt_comentario" runat="server" CssClass="input-text" TextMode="MultiLine" Rows="3" Enabled="False" />
                    </div>
                    <!-- Lista de estrellas -->
                    <asp:RadioButtonList ID="rblEstrellas" runat="server" CssClass="rating" RepeatDirection="Horizontal" RepeatLayout="Flow">
                        <asp:ListItem Value="5">★</asp:ListItem>
                        <asp:ListItem Value="4">★</asp:ListItem>
                        <asp:ListItem Value="3">★</asp:ListItem>
                        <asp:ListItem Value="2">★</asp:ListItem>
                        <asp:ListItem Value="1">★</asp:ListItem>
                    </asp:RadioButtonList>

                    <div class="botones">
                        <asp:Button ID="btn_eliminar" runat="server" Text="Eliminar Comentario" CssClass="aspNet-Button" OnClick="btn_eliminar_Click" />
                    </div>
                </div>
            </div>

            <!-- 2. Tabla de Calificaciones -->
            <div id="Tabla">
                <asp:GridView ID="gv_calificaciones" runat="server" AutoGenerateSelectButton="True" CssClass="gridview-estilo" OnSelectedIndexChanged="gv_calificaciones_SelectedIndexChanged">
                    <AlternatingRowStyle BackColor="#CCCCCC" />
                    <FooterStyle BackColor="#CCCCCC" />
                    <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                    <SortedAscendingHeaderStyle BackColor="#808080" />
                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                    <SortedDescendingHeaderStyle BackColor="#383838" />
                </asp:GridView>
                <asp:Label ID="lbl_error" runat="server" CssClass="labelerror" />
            </div>

        </div>
    </form>
</body>
</html>
