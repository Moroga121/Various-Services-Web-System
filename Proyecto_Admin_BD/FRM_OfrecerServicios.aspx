<%@ Page Title="" Language="C#" MasterPageFile="~/Maestra_Principal.Master" AutoEventWireup="true" CodeBehind="FRM_OfrecerServicios.aspx.cs" Inherits="Proyecto_Admin_BD.Formulario_web14" %>
<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
        <link href="OfrecerServiciostyle.css" rel="stylesheet" type="text/css" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
 <div class="wrapper">

     <div class="Panel">

         <h2>Registrar Oficio</h2>


         <div id ="Cedula">

             <asp:Label ID="lbl_cedula" runat="server" Text="Cédula"></asp:Label>
             <asp:TextBox ID="txt_cedula" runat="server" Enabled="False"></asp:TextBox>


         </div>

         <div id="Servicio">

             <asp:Label ID="lbl_servicio" runat="server" Text="Servicio"></asp:Label>
             <asp:DropDownList ID="ddl_servicio" runat="server"></asp:DropDownList>


         </div>

         <div id="Provincia">

             <asp:Label ID="lbl_provincia" runat="server" Text="Provincias"></asp:Label>
             <asp:DropDownList ID="ddl_provincia" runat="server"></asp:DropDownList>


         </div>

         <div id="Botón Registrar Servicio">

             <asp:Button ID="btn_registrar_serv" runat="server" Text="Registrar Servicio" OnClick="btn_registrar_serv_Click" />


         </div>

         <div id="Label Error">

             <asp:Label ID="lbl_error" runat="server" Text=""></asp:Label>

         </div>



     </div>

 </div>
</asp:Content>
