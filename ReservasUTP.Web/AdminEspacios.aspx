<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="AdminEspacios.aspx.cs" Inherits="ReservasUTP.Web.AdminEspacios" ResponseEncoding="utf-8" %>

<%@ Import Namespace="ReservasUTP.Web" %>
<asp:Content ID="content" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-tabs"><a href="AdminUsuarios.aspx" class="">Usuarios</a><a href="AdminEspacios.aspx" class="active">Espacios</a><a href="AdminReservas.aspx" class="">Reservas</a></div>
    <asp:Label ID="lblAviso" runat="server" Visible="false" /><div class="grid-toolbar"><a href="EspacioEdit.aspx" class="btn">Nuevo espacio</a></div>
    <div class="grid-page">
        <asp:GridView ID="gvEspacios" runat="server" AutoGenerateColumns="false" CssClass="data" GridLines="None" OnRowCommand="AccionFila">
            <Columns>
                <asp:BoundField DataField="IdEspacio" HeaderText="ID" />
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="Categoria" HeaderText="Categoría" />
                <asp:BoundField DataField="Capacidad" HeaderText="Capacidad" />
                <asp:BoundField DataField="TamanoM2" HeaderText="m²" />
                <asp:TemplateField HeaderText="Wi-Fi">
                    <ItemTemplate><%# (bool)Eval("Wifi")?"Sí":"No" %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Enchufes">
                    <ItemTemplate><%# (bool)Eval("Enchufes")?"Sí":"No" %></ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="A/C">
                    <ItemTemplate><%# (bool)Eval("AireAcondicionado")?"Sí":"No" %></ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Estado" HeaderText="Estado" />
                <asp:BoundField DataField="Ubicacion" HeaderText="Ubicación" />
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:HyperLink runat="server" NavigateUrl='<%# WebUtil.UrlEditarEspacio(Eval("IdEspacio")) %>' CssClass="btn btn-sm btn-secondary">Editar</asp:HyperLink><asp:Button runat="server" Text='<%# Eval("Estado").ToString()=="Habilitado"?"Inhabilitar":"Habilitar" %>' CssClass="btn btn-sm btn-secondary" CommandName="CambiarEstado" CommandArgument='<%# Eval("IdEspacio") %>' CausesValidation="false" /></ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <div class="admin-bottom"><a href="Catalogo.aspx" class="btn btn-secondary">Volver al catálogo</a></div>
</asp:Content>
