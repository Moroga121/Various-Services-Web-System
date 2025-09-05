<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Frm_Mantenimientos_Servi.aspx.cs" Inherits="Interfaz_Administrador.Frm_Mantenimientos_Servi" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Mantenimiento Servicios</title>
    <link href="../Mentenimiento_Admin_Style.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <!-- Botón para volver a la página principal -->
    <a href="/Interfaz_Administrador/Frm_Principal.aspx" class="btn-home">Inicio</a>

    <form id="form1" runat="server">
       <div id="contenedor-flex">

        <div class="contenedor-formulario">
            <!-- Título -->
            <div id="Título">
                <p>Mantenimiento Servicios</p>
            </div>

                <!-- Formulario -->
                <div class="formulario-solicitud">

                    <div class="campo">
                        <asp:Label ID="lbl_id_servi" runat="server" CssClass="etiqueta" Text="ID Servicio"></asp:Label>
                        <asp:TextBox ID="txt_id_servi" runat="server" CssClass="input-text" Enabled="False"></asp:TextBox>
                    </div>

                    <div class="campo">
                        <asp:Label ID="lbl_nombre_servi" runat="server" CssClass="etiqueta" Text="Nombre del Servicio"></asp:Label>
                        <asp:TextBox ID="txt_nombre_servicio" runat="server" CssClass="input-text"></asp:TextBox>
                    </div>

                    <!-- Botones -->
                    <div class="botones">
                        <asp:Button ID="btn_registrar" runat="server" Text="Registrar" CssClass="aspNet-Button" OnClick="btn_registrar_Click" />
                        <asp:Button ID="btn_actualizar" runat="server" CssClass="aspNet-Button" Text="Actualizar" OnClick="btn_actualizar_Click" />
                        <asp:Button ID="btn_eliminar" runat="server" CssClass="aspNet-Button" Text="Eliminar" OnClick="btn_eliminar_Click" />
                        <asp:Button ID="btn_limpiar" runat="server" CssClass="aspNet-Button" Text="Limpiar" OnClick="btn_limpiar_Click" />
                    </div>

                    <!-- Error -->
                    <div class="labelerror">
                        <asp:Label ID="lbl_error" runat="server" CssClass="labelerror" Text=""></asp:Label>
                    </div>

                </div>
            </div>


            <!-- Tabla -->
            <div id="Tabla" >
                <asp:GridView ID="gv_servicios" runat="server" CssClass="gridview-estilo" BackColor="#CCCCCC" BorderColor="#999999" BorderStyle="Solid" BorderWidth="3px" CellPadding="4" CellSpacing="2" ForeColor="Black" AutoGenerateSelectButton="True" OnSelectedIndexChanged="gv_servicios_SelectedIndexChanged">
                    <FooterStyle BackColor="#CCCCCC" />
                    <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#CCCCCC" ForeColor="Black" HorizontalAlign="Left" />
                    <RowStyle BackColor="White" />
                    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                    <SortedAscendingHeaderStyle BackColor="#808080" />
                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                    <SortedDescendingHeaderStyle BackColor="#383838" />
                </asp:GridView>
            </div>
                   </div>
    </form>
</body>
</html>
