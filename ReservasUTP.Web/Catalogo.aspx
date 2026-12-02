<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Catalogo.aspx.cs" Inherits="ReservasUTP.Web.Catalogo" ResponseEncoding="utf-8" %>

<%@ Import Namespace="ReservasUTP.Web" %>
<asp:Content ID="content" ContentPlaceHolderID="MainContent" runat="server">
    <div class="whitebar">
        <div class="toolbar-field">
            <label>Buscar:</label><asp:TextBox ID="txtBuscar" runat="server" CssClass="searchbox" /></div>
        <div class="toolbar-field">
            <label>Categoría:</label><asp:DropDownList ID="ddlCategoria" runat="server" CssClass="categorybox" /></div>
        <asp:Button ID="btnFiltrar" runat="server" Text="Buscar" OnClick="Filtrar_Click" />
        <asp:Button ID="btnLimpiar" runat="server" Text="Actualizar" CssClass="btn btn-secondary" OnClick="Limpiar_Click" />
        <a href="MisReservas.aspx" class="btn btn-secondary">Mis reservas</a>
        <asp:PlaceHolder ID="phAdminLocal" runat="server"><a href="AdminUsuarios.aspx" class="btn">Panel administrativo</a></asp:PlaceHolder>
        <asp:LinkButton ID="btnSalirLocal" runat="server" CssClass="btn btn-secondary" OnClick="Salir_Click" CausesValidation="false">Cerrar sesión</asp:LinkButton>
    </div>
    <asp:Label ID="lblError" runat="server" Visible="false" />
    <div class="summary">
        <asp:Literal ID="litTotal" runat="server" />
        espacio(s) disponible(s) · Selecciona uno para ver sus detalles y reservar.</div>
    <div class="catalog-wrap">
        <asp:Repeater ID="repEspacios" runat="server">
            <ItemTemplate>
                <article class="spacecard">
                    <asp:Image runat="server" CssClass="space-photo" ImageUrl='<%# WebUtil.UrlImagen(Convert.ToString(Eval("Imagen"))) %>' AlternateText="Foto del espacio" />
                    <div class="category"><%#: Eval("Categoria") %></div>
                    <h3><%#: Eval("Nombre") %></h3>
                    <p class="location">Ubicación: <%#: Eval("Ubicacion") %></p>
                    <p class="amenity-text">Capacidad: <%#: Eval("Capacidad") %>&nbsp;&nbsp;&nbsp;·&nbsp;&nbsp;&nbsp;Tamaño: <%#: Eval("TamanoM2","{0:0.#}") %> m²<br />
                        Wi-Fi: <%# Convert.ToBoolean(Eval("Wifi"))?"Sí":"No" %>&nbsp;&nbsp;&nbsp;·&nbsp;&nbsp;&nbsp;Enchufes: <%# Convert.ToBoolean(Eval("Enchufes"))?"Sí":"No" %>&nbsp;&nbsp;&nbsp;·&nbsp;&nbsp;&nbsp;A/C: <%# Convert.ToBoolean(Eval("AireAcondicionado"))?"Sí":"No" %></p>
                    <p class="desc"><%#: Eval("Descripcion") %></p>
                    <asp:HyperLink runat="server" CssClass="btn reserve-link" NavigateUrl='<%# WebUtil.UrlEspacio(Eval("IdEspacio")) %>'>Ver disponibilidad y reservar</asp:HyperLink>
                </article>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
