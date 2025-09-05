<%@ Page Title="" Language="C#" MasterPageFile="~/Maestra_Principal.Master" AutoEventWireup="true" CodeBehind="FRM_SolicitarServicio.aspx.cs" Inherits="Proyecto_Admin_BD.Formulario_web17" %>

<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
    <link href="MiperfilStyle.css" rel="stylesheet" type="text/css" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="contenedor-formulario">
        <!-- Título -->
        <div id="Título">
            <p>Solicitar Servicio</p>
        </div>

        <!-- Formulario principal -->
        <div id="contenedor-flex">
            <div class="formulario-solicitud">

                <div class="campo">
                    <asp:Label ID="lbl_ced_cliente" runat="server" Text="Cédula Cliente" CssClass="etiqueta"></asp:Label>
                    <asp:TextBox ID="txt_ced_client" runat="server" Enabled="False" CssClass="input-text"></asp:TextBox>
                </div>

                <div class="campo">
                    <asp:Label ID="lbl_ced_oferente" runat="server" Text="Cédula del Oferente" CssClass="etiqueta"></asp:Label>
                    <asp:TextBox ID="txt_ced_oferente" runat="server" Enabled="False" CssClass="input-text"></asp:TextBox>
                </div>

                <div class="campo">
                    <asp:Label ID="lbl_latitud" runat="server" Text="Latitud" CssClass="etiqueta"></asp:Label>
                    <asp:TextBox ID="txt_latitud" runat="server" Enabled="False" CssClass="input-text"></asp:TextBox>
                </div>

                <div class="campo">
                    <asp:Label ID="lbl_longitud" runat="server" Text="Longitud" CssClass="etiqueta"></asp:Label>
                    <asp:TextBox ID="txt_longitud" runat="server" Enabled="False" CssClass="input-text"></asp:TextBox>
                </div>
                <div class="campo">
                    <asp:Label ID="lbl_fecha_soli" runat="server" Text="Fecha de Solicitud" CssClass="etiqueta"></asp:Label>
                    <asp:TextBox CssClass="input-text" ID="txt_fecha_soli" runat="server" TextMode="DateTime" placeholder="Ingrese la Fecha de Solicitud"></asp:TextBox>
                </div>
                <div class="labelerror">
                    <asp:Label ID="lblOficio" runat="server" CssClass="labelerror" Text=""></asp:Label>
                </div>

                <div class="campo">

                    <asp:Label ID="lbl_id_servicio" runat="server" Text="ID Servicio" CssClass="etiqueta"></asp:Label>
                    <asp:TextBox ID="txt_id_Servicio" runat="server" CssClass="input-text" Enabled="False"></asp:TextBox>

                </div>

                <div class="campo">
                    <asp:Label ID="lbl_desc_soli" runat="server" Text="Descripción" CssClass="etiqueta"></asp:Label>
                    <asp:TextBox ID="txt_desc_soli" runat="server" CssClass="input-text" TextMode="MultiLine" Rows="3" Height="65px" Width="439px"></asp:TextBox>
                </div>

                <!-- Botones -->
                <div class="botones">
                    <asp:Button ID="btn_solicitar" runat="server" Text="Solicitar" CssClass="aspNet-Button" OnClick="btn_solicitar_Click" />
                    <asp:Button ID="btn_limpiar_datos" runat="server" Text="Limpiar" CssClass="aspNet-Button" OnClick="btn_limpiar_datos_Click" />
                </div>
                <!-- Label de errores -->
                <div class="labelerror">
                    <asp:Label ID="lbl_error" runat="server" CssClass="labelerror" Text=""></asp:Label>
                </div>
            </div>
        </div>
    </div>
    <!-- Tabla de oferentes -->
    <div>
        <asp:GridView ID="gv_ofe" runat="server" AutoGenerateSelectButton="True" CssClass="gridview-estilo" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black" GridLines="Vertical" OnSelectedIndexChanged="gv_ofe_SelectedIndexChanged">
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


</asp:Content>
