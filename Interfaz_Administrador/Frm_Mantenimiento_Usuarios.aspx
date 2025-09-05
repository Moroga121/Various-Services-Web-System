<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Frm_Mantenimiento_Usuarios.aspx.cs" Inherits="Interfaz_Administrador.Frm_Mantenimiento_Usuarios" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div id="RegistrarUsuarios" class="BodyFuncionarios">
            <div id="Datos" class="DivDatos">

                <div id="Cedula">

                    <asp:Label ID="lbl_cedula" runat="server" Text="Cedula"></asp:Label>
                    <asp:TextBox ID="txt_cedula" runat="server"></asp:TextBox>

                </div>

                <div id="Nombre">
                    <asp:Label ID="lbl_nombre" runat="server" Text="Nombre"></asp:Label>
                    <asp:TextBox ID="txt_nombre" runat="server"></asp:TextBox>
                </div>

                <div id="Apellidos">

                    <asp:Label ID="lbl_apellidos" runat="server" Text="Apellidos"></asp:Label>
                    <asp:TextBox ID="txt_apellidos" runat="server"></asp:TextBox>

                </div>

                <div id="Telefono">
                    <asp:Label ID="lbl_telefono" runat="server" Text="Teléfono"></asp:Label>
                    <asp:TextBox ID="txt_telefono" runat="server"></asp:TextBox>
                </div>

                <div id="Correo">
                    <asp:Label ID="lbl_correo" runat="server" Text="Correo"></asp:Label>
                    <asp:TextBox ID="txt_correo" runat="server"></asp:TextBox>
                </div>
                <div id="Contraseña">
                    <asp:Label ID="lbl_contraseña" runat="server" Text="Contraseña"></asp:Label>
                    <asp:TextBox ID="txt_contraseña" runat="server"></asp:TextBox>
                </div>

                <div id="Tipo de Usuario">
                    <asp:Label ID="lbl_tipo" runat="server" Text="Tipo de Usuario"></asp:Label>
                    <asp:DropDownList ID="ddl_tipo_usuario" runat="server">
                        <asp:ListItem>Administrador</asp:ListItem>
                        <asp:ListItem>Oferente</asp:ListItem>
                        <asp:ListItem>Cliente</asp:ListItem>
                    </asp:DropDownList>

                </div>

                <div id="Estado">
                    <asp:Label ID="lbl_estado" runat="server" Text="Estado"></asp:Label>
                    <asp:DropDownList ID="ddl_estado_usu" runat="server">
                        <asp:ListItem>Activo</asp:ListItem>
                        <asp:ListItem>Inactivo</asp:ListItem>
                    </asp:DropDownList>
                </div>



                <div id="Registar">

                    <asp:Button ID="btn_registrar" runat="server" Text="Registrar" OnClick="btn_registrar_Click"  />

             
                    &nbsp;

             
                    <asp:Button ID="btn_actualizar" runat="server" Text="Actualizar" OnClick="btn_actualizar_Click" />

                    &nbsp;

                    <asp:Button ID="btn_eliminar" runat="server" Text="Eliminar" OnClick="btn_eliminar_Click" />

                    &nbsp;

                    <asp:Button ID="btn_limpiar" runat="server" Text="Limpiar" OnClick="btn_limpiar_Click" />

                </div>

            </div>
            <div id="GridView">

                <asp:GridView ID="gv_usuarios" runat="server" BackColor="#CCCCCC" BorderColor="#999999" BorderStyle="Solid" BorderWidth="3px" CellPadding="4" CellSpacing="2" ForeColor="Black" AutoGenerateSelectButton="True" OnSelectedIndexChanged="gv_usuarios_SelectedIndexChanged">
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

            <div id="Label Error" class="labelerror">
                <asp:Label ID="lbl_error" runat="server" Text=""></asp:Label>
            </div>      
                
            
        </div>
    </form>
</body>
</html>
