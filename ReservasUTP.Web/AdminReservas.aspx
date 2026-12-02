<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="AdminReservas.aspx.cs" Inherits="ReservasUTP.Web.AdminReservas" ResponseEncoding="utf-8" %>

<%@ Import Namespace="ReservasUTP.Web" %>
<asp:Content ID="content" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-tabs"><a href="AdminUsuarios.aspx" class="">Usuarios</a><a href="AdminEspacios.aspx" class="">Espacios</a><a href="AdminReservas.aspx" class="active">Reservas</a></div>
    <asp:Label ID="lblAviso" runat="server" Visible="false" /><div class="grid-toolbar"><span>Reservas de todos los usuarios</span></div>
    <div class="grid-page">
        <asp:GridView ID="gvReservas" runat="server" AutoGenerateColumns="false" CssClass="data" GridLines="None" OnRowCommand="AccionFila">
            <Columns>
                <asp:BoundField DataField="IdReserva" HeaderText="ID" />
                <asp:BoundField DataField="UsuarioNombre" HeaderText="Usuario" />
                <asp:BoundField DataField="EspacioNombre" HeaderText="Espacio" />
                <asp:BoundField DataField="Categoria" HeaderText="Categoría" />
                <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:TemplateField HeaderText="Horario">
                    <ItemTemplate><%# ((TimeSpan)Eval("HoraInicio")).ToString(@"hh\:mm") %> - <%# ((TimeSpan)Eval("HoraFin")).ToString(@"hh\:mm") %></ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Estado" HeaderText="Estado" />
                <asp:BoundField DataField="Observacion" HeaderText="Observación" />
                <asp:TemplateField HeaderText="Acciones">
                    <ItemTemplate>
                        <asp:HyperLink runat="server" Visible='<%# Eval("Estado").ToString()=="Activa" %>' NavigateUrl='<%# WebUtil.UrlEditarReserva(Eval("IdReserva")) %>' CssClass="btn btn-sm btn-secondary">Modificar</asp:HyperLink><asp:Button runat="server" Visible='<%# Eval("Estado").ToString()=="Activa" %>' Text="Cancelar" CommandName="Cancelar" CommandArgument='<%# Eval("IdReserva") %>' CssClass="btn btn-sm btn-danger" CausesValidation="false" /></ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <div class="admin-bottom"><a href="Catalogo.aspx" class="btn btn-secondary">Volver al catálogo</a></div>
</asp:Content>
