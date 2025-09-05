<%@ Page Title="" Language="C#" MasterPageFile="~/Maestra_Principal.Master" AutoEventWireup="true" CodeBehind="FRM_Principal.aspx.cs" Inherits="Proyecto_Admin_BD.Formulario_web1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
    <asp:Literal ID="litScript" runat="server" />
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div>
        <div class="wrapper">
            <!-- Mejor Valorados -->
            <div class="contenido-principal">
                <h4>Mejor Valorados</h4>
                <asp:Repeater ID="rptMejorV" runat="server">
                    <HeaderTemplate>
                        <div class="categorias-container">
                    </HeaderTemplate>

                    <ItemTemplate>
                        <a class="tarjeta"
                            href='<%# Eval("Cedula", "Frm_Solicitar_Servicio.aspx?cedOferente={0}") %>'
                            onclick="return requireLoginAndClient();">

                            <!-- Imagen -->
                            <div class="thumb"
                                style='<%# String.Format("background-image:url(/imagenes/21104.png);", Eval("Cedula")) %>'>
                            </div>

                            <!-- Cuerpo de la tarjeta -->
                            <div class="body">
                                <!-- Nombre -->
                                <h5><%# Eval("Nombre Completo") %></h5>

                                <!-- Meta -->
                                <div class="meta">
                                    Servicio: <%# Eval("Nombre_Servicio") %><br />
                                    Provincia: <%# Eval("Nombre_Provincia") %>
                                </div>

                                <!-- Estrellas -->
                                <div class="stars">
                                    <%# GenerarEstrellas(Eval("PromedioValoracion")) %>
                                </div>

                                <!-- Botón -->
                                <span class="btn">Ver perfil</span>
                            </div>
                        </a>
                    </ItemTemplate>

                    <FooterTemplate>
                        </div>
                    </FooterTemplate>
                </asp:Repeater>
            </div>
             <!-- Mejor Pintores -->
 <div class="contenido-principal">
     <h4>Pintor</h4>
     <asp:Repeater ID="rptPintores" runat="server">
         <HeaderTemplate>
             <div class="categorias-container">
         </HeaderTemplate>

         <ItemTemplate>
             <a class="tarjeta"
                 href='<%# Eval("Cedula", "Frm_Solicitar_Servicio.aspx?cedOferente={0}") %>'
                 onclick="return requireLoginAndClient();">

                 <!-- Badge en esquina -->
                 <span class="badge">Mejor</span>

                 <!-- Imagen -->
                 <div class="thumb"
                     style='<%# String.Format("background-image:url(/imagenes/21104.png);", Eval("Cedula")) %>'>
                 </div>

                 <!-- Cuerpo de la tarjeta -->
                 <div class="body">
                     <!-- Nombre -->
                     <h5><%# Eval("Nombre Completo") %></h5>

                     <!-- Meta -->
                     <div class="meta">
                         Servicio: <%# Eval("Nombre_Servicio") %><br />
                         Provincia: <%# Eval("Nombre_Provincia") %>
                     </div>

                     <!-- Estrellas -->
                     <div class="stars">
                         <%# GenerarEstrellas(Eval("PromedioValoracion")) %>
                     </div>

                     <!-- Botón -->
                     <span class="btn">Ver perfil</span>
                 </div>
             </a>
         </ItemTemplate>

         <FooterTemplate>
             </div>
         </FooterTemplate>
     </asp:Repeater>
 </div>
                        <!-- Mejor Pintores --> 
<div class="contenido-principal">
    <h4>Fontaneros</h4>
    <asp:Repeater ID="rptFontaneros" runat="server">
        <HeaderTemplate>
            <div class="categorias-container">
        </HeaderTemplate>

        <ItemTemplate>
            <a class="tarjeta"
                href='<%# Eval("Cedula", "Frm_Solicitar_Servicio.aspx?cedOferente={0}") %>'
                onclick="return requireLoginAndClient();">

                <!-- Badge en esquina -->
                <span class="badge">Mejor</span>

                <!-- Imagen -->
                <div class="thumb"
                    style='<%# String.Format("background-image:url(/imagenes/21104.png);", Eval("Cedula")) %>'>
                </div>

                <!-- Cuerpo de la tarjeta -->
                <div class="body">
                    <!-- Nombre -->
                    <h5><%# Eval("Nombre Completo") %></h5>

                    <!-- Meta -->
                    <div class="meta">
                        Servicio: <%# Eval("Nombre_Servicio") %><br />
                        Provincia: <%# Eval("Nombre_Provincia") %>
                    </div>

                    <!-- Estrellas -->
                    <div class="stars">
                        <%# GenerarEstrellas(Eval("PromedioValoracion")) %>
                    </div>

                    <!-- Botón -->
                    <span class="btn">Ver perfil</span>
                </div>
            </a>
        </ItemTemplate>

        <FooterTemplate>
            </div>
        </FooterTemplate>
    </asp:Repeater>
</div>
                                    <!-- Mejor Pintores --> 
<div class="contenido-principal">
    <h4>Empleadas domesticas</h4>
    <asp:Repeater ID="rptEmplDomes" runat="server">
        <HeaderTemplate>
            <div class="categorias-container">
        </HeaderTemplate>

        <ItemTemplate>
            <a class="tarjeta"
                href='<%# Eval("Cedula", "Frm_Solicitar_Servicio.aspx?cedOferente={0}") %>'
                onclick="return requireLoginAndClient();">

                <!-- Badge en esquina -->
                <span class="badge">Mejor</span>

                <!-- Imagen -->
                <div class="thumb"
                    style='<%# String.Format("background-image:url(/imagenes/21104.png);", Eval("Cedula")) %>'>
                </div>

                <!-- Cuerpo de la tarjeta -->
                <div class="body">
                    <!-- Nombre -->
                    <h5><%# Eval("Nombre Completo") %></h5>

                    <!-- Meta -->
                    <div class="meta">
                        Servicio: <%# Eval("Nombre_Servicio") %><br />
                        Provincia: <%# Eval("Nombre_Provincia") %>
                    </div>

                    <!-- Estrellas -->
                    <div class="stars">
                        <%# GenerarEstrellas(Eval("PromedioValoracion")) %>
                    </div>

                    <!-- Botón -->
                    <span class="btn">Ver perfil</span>
                </div>
            </a>
        </ItemTemplate>

        <FooterTemplate>
            </div>
        </FooterTemplate>
    </asp:Repeater>
</div>



        </div>
    </div>
</asp:Content>
