<%@ Page Title="" Language="C#" MasterPageFile="~/Maestra_Principal.Master" AutoEventWireup="true" CodeBehind="FRM_Calificaciones.aspx.cs" Inherits="Proyecto_Admin_BD.Formulario_web13" %>
<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
    <link href="Calificar_style.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="wrapper">
        <!-- Panel Oferente -->
    
        <asp:Panel ID="pnlOferente" runat="server" Visible="false" CssClass="Panel">
            <h2>Oferente califica al Cliente</h2>

            <asp:Label AssociatedControlID="txtIdSoli" runat="server" Text="ID Solicitud:" />
            <asp:TextBox ID="txtIdSoli" runat="server" Enabled="false" />

            <asp:Label AssociatedControlID="txtCedCalificador" runat="server" Text="Cédula Calificador:" />
            <asp:TextBox ID="txtCedCalificador" runat="server" Enabled="false" />

            <asp:Label AssociatedControlID="txtCedCalificado" runat="server" Text="Cédula Calificado:" />
            <asp:TextBox ID="txtCedCalificado" runat="server" Enabled="false" />

            <asp:Label AssociatedControlID="txtFechaOferente" runat="server" Text="Fecha de atención:" />
            <asp:TextBox ID="txtFechaOferente" runat="server" Enabled="false" TextMode="DateTime" />

            <asp:Label AssociatedControlID="txtTrabajo" runat="server" Text="Trabajo realizado:" />
            <asp:TextBox ID="txtTrabajo" runat="server" Enabled="false" TextMode="MultiLine" Rows="4" />

            <asp:CheckBox ID="chkRespetoCliente" runat="server" Text="El cliente me trató con respeto" />
            <asp:CheckBox ID="chkPagoCompleto" runat="server" Text="El cliente pagó el trabajo completo" />

            <asp:Label AssociatedControlID="txtComentario" runat="server" Text="Comentario extra:" />
            <asp:TextBox ID="txtComentario" runat="server" TextMode="MultiLine" Rows="4" />

            <asp:Label ID="lblDivEstrellas" runat="server" Text="Estrellas:" />
            <div class="estrellas">
                <input type="radio" id="estrella5" name="estrellasO" value="5" />
                <label for="estrella5">★</label>
                <input type="radio" id="estrella4" name="estrellasO" value="4" />
                <label for="estrella4">★</label>
                <input type="radio" id="estrella3" name="estrellasO" value="3" />
                <label for="estrella3">★</label>
                <input type="radio" id="estrella2" name="estrellasO" value="2" />
                <label for="estrella2">★</label>
                <input type="radio" id="estrella1" name="estrellasO" value="1" checked="true" />
                <label for="estrella1">★</label>
            </div>

            <asp:GridView ID="gv_Cargar_Soli_Of" runat="server" AutoGenerateSelectButton="True" OnSelectedIndexChanged="gv_Cargar_Soli_Of_SelectedIndexChanged" />

            <asp:Button ID="btnEnviarO" runat="server" Text="Enviar" OnClick="btnEnviarO_Click" />
            <asp:Label ID="lblError" runat="server" ForeColor="Red" />
        </asp:Panel>
    
        

        <!-- Panel Cliente -->
        <asp:Panel ID="pnlCliente" runat="server" Visible="false" CssClass="Panel">
            <h2>Cliente califica al Oferente</h2>

            <asp:Label AssociatedControlID="txtIdSoli_cli" runat="server" Text="ID Solicitud:" />
            <asp:TextBox ID="txtIdSoli_cli" runat="server" Enabled="false" />

            <asp:Label AssociatedControlID="txtCedCalificador_cli" runat="server" Text="Cédula Calificador:" />
            <asp:TextBox ID="txtCedCalificador_cli" runat="server" Enabled="false" />

            <asp:Label AssociatedControlID="txtCedCalificado_cli" runat="server" Text="Cédula Calificado:" />
            <asp:TextBox ID="txtCedCalificado_cli" runat="server" Enabled="false" />

            <asp:Label AssociatedControlID="txtFechaCliente" runat="server" Text="Fecha del servicio:" />
            <asp:TextBox ID="txtFechaCliente" runat="server" Enabled="false" TextMode="DateTime" />

            <asp:Label AssociatedControlID="txtServicio_cli" runat="server" Text="Servicio recibido:" />
            <asp:TextBox ID="txtServicio_cli" runat="server" Enabled="false" TextMode="MultiLine" Rows="4" />

            <asp:CheckBox ID="chkCostoJusto" runat="server" Text="El costo fue justo" />
            <asp:CheckBox ID="chkRespetoOferente" runat="server" Text="El oferente me trató con respeto" />
            <asp:CheckBox ID="chkCumplio" runat="server" Text="Cumplió con lo solicitado" />

            <asp:Label AssociatedControlID="txtComentario_cli" runat="server" Text="Comentario extra:" />
            <asp:TextBox ID="txtComentario_cli" runat="server" TextMode="MultiLine" Rows="4" />

            <asp:Label ID="lblDivEstrellas_cli" runat="server" Text="Estrellas:" />
            <div class="estrellas">
                <input type="radio" id="estrella5_cli" name="estrellasC" value="5" />
                <label for="estrella5_cli">★</label>
                <input type="radio" id="estrella4_cli" name="estrellasC" value="4" />
                <label for="estrella4_cli">★</label>
                <input type="radio" id="estrella3_cli" name="estrellasC" value="3" />
                <label for="estrella3_cli">★</label>
                <input type="radio" id="estrella2_cli" name="estrellasC" value="2" />
                <label for="estrella2_cli">★</label>
                <input type="radio" id="estrella1_cli" name="estrellasC" value="1" checked="true" />
                <label for="estrella1_cli">★</label>
            </div>

            <asp:GridView ID="gv_Cargar_Soli_Cli" runat="server" AutoGenerateSelectButton="True" OnSelectedIndexChanged="gv_Cargar_Soli_Cli_SelectedIndexChanged" />

            <asp:Button ID="btnEnviarC" runat="server" Text="Enviar" OnClick="btnEnviarC_Click" />
            <asp:Label ID="lblError_cli" runat="server" ForeColor="Red" />
        </asp:Panel>
              

    </div>
</asp:Content>
