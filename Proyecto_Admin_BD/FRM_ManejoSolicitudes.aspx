<%@ Page Title="" Language="C#" MasterPageFile="~/Maestra_Principal.Master" AutoEventWireup="true" CodeBehind="FRM_ManejoSolicitudes.aspx.cs" Inherits="Proyecto_Admin_BD.Formulario_web15" %>
<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
        <link href="Manejo_Solicitudes.css" rel="stylesheet" type="text/css" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<!-- Contenedor principal que aplica el fondo y centra todo -->
<div class="contenedor-formulario">
  <!-- Título fijo arriba -->
  <!-- Flex que contiene formulario y tabla -->
  <div id="contenedor-flex">
     <div id="Título">
   <p>Manejo de Solicitudes</p>
 </div>
    <!-- Formulario de solicitud -->
    <div class="formulario-solicitud">
      <div class="formulario-campos">
        <!-- Cada campo ocupa una celda del grid -->
        <div class="campo">
          <label for="txt_id">ID Solicitud</label>
          <asp:TextBox ID="txt_id" runat="server" CssClass="input-text" Enabled="false" />
        </div>
        <div class="campo">
          <label for="txt_cedula_cli">Cédula Cliente</label>
          <asp:TextBox ID="txt_cedula_cli" runat="server" CssClass="input-text" Enabled="false" />
        </div>
        <div class="campo">
          <label for="txt_cedula_ofe">Cédula Oferente</label>
          <asp:TextBox ID="txt_cedula_ofe" runat="server" CssClass="input-text" Enabled="false" />
        </div>
        <div class="campo">
          <label for="cld_fecha_soli">Fecha Solicitud</label>
          <asp:TextBox ID="txt_fecha_solicitud" runat="server" CssClass="input-text" Enabled="false"></asp:TextBox>
        </div>
        <div class="campo">
          <label for="txt_descripcion">Descripción</label>
          <asp:TextBox ID="txt_descripcion" runat="server" CssClass="input-text" TextMode="MultiLine" Enabled="false" />
        </div>
        <div class="campo">
          <label for="txt_latitud">Latitud</label>
          <asp:TextBox ID="txt_latitud" runat="server" CssClass="input-text" Enabled="false" />
        </div>
        <div class="campo">
          <label for="txt_longitud">Longitud</label>
          <asp:TextBox ID="txt_longitud" runat="server" CssClass="input-text" Enabled="false" />
        </div>
        <div class="campo">
          <label for="ddl_estado">Estado</label>
          <asp:DropDownList ID="ddl_estado" runat="server" CssClass="input-text" OnSelectedIndexChanged="ddl_estado_SelectedIndexChanged">
            <asp:ListItem>En Revision</asp:ListItem>
            <asp:ListItem>Aceptar</asp:ListItem>
            <asp:ListItem>Rechazar</asp:ListItem>
              <asp:ListItem>Finalizado</asp:ListItem>
          </asp:DropDownList>
        </div>
      </div>

      <!-- Botones y mensaje de error -->
      <div class="botones">
        <asp:Button ID="btn_actualizar" runat="server" Text="Actualizar Estado" CssClass="aspNet-Button" OnClick="btn_actualizar_Click" />
        <asp:Label ID="lbl_error" runat="server" CssClass="labelerror" />
      </div>
    </div>

    <!-- Tabla de solicitudes -->
    <div id="Tabla" class="campo">
    <asp:GridView ID="gv_soli" runat="server" AutoGenerateSelectButton="True" CssClass="gridview-estilo" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" OnSelectedIndexChanged="gv_soli_SelectedIndexChanged1">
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
</div>
  </div>
</div>

</asp:Content>
