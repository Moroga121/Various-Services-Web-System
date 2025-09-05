<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Frm_Mantenimientos_Servi.aspx.cs" Inherits="Interfaz_Administrador.Frm_Mantenimientos_Servi" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <div id="ID_Servicio">

                <asp:Label ID="lbl_id_servi" runat="server" Text="ID Servicio"></asp:Label>
                <asp:TextBox ID="txt_id_servi" runat="server"></asp:TextBox>

            </div>

            <div id="Nombre Servi">

                <asp:Label ID="lbl_nombre_servi" runat="server" Text="Nombre del Servicio"></asp:Label>
                <asp:TextBox ID="txt_nombre_servicio" runat="server"></asp:TextBox>
            </div>



            <div id="Registrar">

                <asp:Button ID="btn_registrar" runat="server" Text="Registrar" OnClick="btn_registrar_Click" />


                &nbsp;<asp:Button ID="btn_actualizar" runat="server" Text="Actualizar" OnClick="btn_actualizar_Click" />
                &nbsp;<asp:Button ID="btn_eliminar" runat="server" Text="Eliminar" OnClick="btn_eliminar_Click" />
                &nbsp;<asp:Button ID="btn_limpiar" runat="server" Text="Limpiar" OnClick="btn_limpiar_Click" />


            </div>

            <div id="Label Error">

                <asp:Label ID="lbl_error" runat="server" Text=""></asp:Label>

            </div>

            <div id="GV">

                <asp:GridView ID="gv_servicios" runat="server" BackColor="#CCCCCC" BorderColor="#999999" BorderStyle="Solid" BorderWidth="3px" CellPadding="4" CellSpacing="2" ForeColor="Black" AutoGenerateSelectButton="True" OnSelectedIndexChanged="gv_servicios_SelectedIndexChanged">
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
