<!-- Frm_Mantenimiento_Usuarios.aspx -->

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Frm_Mantenimiento_Usuarios.aspx.cs" Inherits="Interfaz_Administrador.Frm_Mantenimiento_Usuarios" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Mantenimiento de Usuarios</title>
    <!-- Enlaza el CSS principal de mantenimiento -->
    <link href="../Mentenimiento_Admin_Style.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <!-- Botón de inicio fijo -->
    <a href="/Interfaz_Administrador/Frm_Principal.aspx" class="btn-home">Inicio</a>

    <form id="form1" runat="server">
        <!-- Contenedor Flex para formulario y GridView -->
        <div id="contenedor-flex">

            <!-- Sección de Formulario -->
            <div class="contenedor-formulario">
                <div id="Título">
                    <p>Mantenimiento Usuarios</p>
                </div>
                <div class="formulario-solicitud">
                    <div class="formulario-campos">
                        <div class="campo">
                            <asp:Label ID="lbl_cedula" runat="server" CssClass="etiqueta" Text="Cédula" />
                            <asp:TextBox ID="txt_cedula" runat="server" CssClass="input-text" />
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
                            <asp:TextBox ID="txt_contraseña" runat="server" CssClass="input-text"/>
                        </div>
                        <div class="campo">

                            <asp:Label ID="lbl_fecha" runat="server" Text="Fecha Nacimiento" CssClass="etiqueta"></asp:Label>
                            <asp:TextBox CssClass="input-text" ID="txt_fecha_nacimiento" runat="server" TextMode="DateTime" placeholder="Ingrese la Fecha de Nacimiento"></asp:TextBox>

                        </div>
                        <div class="campo">
                            <asp:Label ID="lbl_tipo" runat="server" CssClass="etiqueta" Text="Tipo de Usuario" />
                            <asp:DropDownList ID="ddl_tipo_usuario" runat="server" CssClass="input-text">
                                <asp:ListItem>Administrador</asp:ListItem>
                                <asp:ListItem>Oferente</asp:ListItem>
                                <asp:ListItem>Cliente</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="campo">
                            <asp:Label ID="lbl_estado" runat="server" CssClass="etiqueta" Text="Estado" />
                            <asp:DropDownList ID="ddl_estado_usu" runat="server" CssClass="input-text">
                                <asp:ListItem>Activo</asp:ListItem>
                                <asp:ListItem>Inactivo</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="botones">
                        <asp:Button ID="btn_registrar" runat="server" CssClass="aspNet-Button" Text="Registrar" OnClick="btn_registrar_Click" />
                        <asp:Button ID="btn_actualizar" runat="server" CssClass="aspNet-Button" Text="Actualizar" OnClick="btn_actualizar_Click" />
                        <asp:Button ID="btn_eliminar" runat="server" CssClass="aspNet-Button" Text="Eliminar" OnClick="btn_eliminar_Click" />
                        <asp:Button ID="btn_limpiar" runat="server" CssClass="aspNet-Button" Text="Limpiar" OnClick="btn_limpiar_Click" />
                    </div>

                    <div class="labelerror">
                        <asp:Label ID="lbl_error" runat="server" CssClass="labelerror" />
                    </div>
                </div>
            </div>

            <!-- Sección de GridView -->
            <div id="Tabla">
                <asp:GridView ID="gv_usuarios" runat="server" CssClass="gridview-estilo" AutoGenerateSelectButton="True" OnSelectedIndexChanged="gv_usuarios_SelectedIndexChanged">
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
