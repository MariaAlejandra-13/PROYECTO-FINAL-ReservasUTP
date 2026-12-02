<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="AdminUsuarios.aspx.cs" Inherits="ReservasUTP.Web.AdminUsuarios" ResponseEncoding="utf-8" %>

<%@ Import Namespace="ReservasUTP.Web" %>
<asp:Content ID="content" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-tabs"><a href="AdminUsuarios.aspx" class="active">Usuarios</a><a href="AdminEspacios.aspx" class="">Espacios</a><a href="AdminReservas.aspx" class="">Reservas</a></div>
    <asp:Label ID="lblAviso" runat="server" Visible="false" /><div class="grid-toolbar"><span>Buscar:</span><asp:TextBox ID="txtBuscar" runat="server" CssClass="searchbox" /><asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="Buscar_Click" /><a href="UsuarioEdit.aspx" class="btn">Nuevo usuario</a></div>
    <div class="grid-page">
        <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="false" CssClass="data" GridLines="None" OnRowCommand="AccionFila">
            <Columns>
                <asp:BoundField DataField="IdUsuario" HeaderText="ID" />
                <asp:BoundField DataField="Cedula" HeaderText="Cédula" />
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="Correo" HeaderText="Correo" />
                <asp:BoundField DataField="Rol" HeaderText="Rol" />
                <asp:TemplateField HeaderText="Estado">
                    <ItemTemplate><%# (bool)Eval("Activo")?"Activo":"Inactivo" %></ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="FechaCreacion" HeaderText="Creado" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:HyperLink runat="server" NavigateUrl='<%# WebUtil.UrlEditarUsuario(Eval("IdUsuario")) %>' CssClass="btn btn-sm btn-secondary">Editar</asp:HyperLink><asp:Button runat="server" Text='<%# (bool)Eval("Activo")?"Inactivar":"Activar" %>' CssClass="btn btn-sm btn-secondary" CommandName="CambiarActivo" CommandArgument='<%# Eval("IdUsuario") %>' CausesValidation="false" /></ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <div class="admin-bottom"><a href="Catalogo.aspx" class="btn btn-secondary">Volver al catálogo</a></div>
</asp:Content>
