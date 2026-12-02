<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="MisReservas.aspx.cs" Inherits="ReservasUTP.Web.MisReservas" ResponseEncoding="utf-8" %>

<%@ Import Namespace="ReservasUTP.Web" %>
<asp:Content ID="content" ContentPlaceHolderID="MainContent" runat="server">
    <div class="grid-toolbar"><a href="Catalogo.aspx" class="btn btn-secondary">Volver al menú principal</a><a href="Catalogo.aspx" class="btn">Nueva reserva</a></div>
    <asp:Label ID="lblAviso" runat="server" Visible="false" />
    <div class="grid-page">
        <div class="grid-shell">
            <asp:GridView ID="gvReservas" runat="server" AutoGenerateColumns="false" CssClass="data" GridLines="None" OnRowCommand="AccionFila">
                <Columns>
                    <asp:BoundField DataField="IdReserva" HeaderText="ID" />
                    <asp:BoundField DataField="EspacioNombre" HeaderText="Espacio" />
                    <asp:BoundField DataField="Categoria" HeaderText="Categoría" />
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:TemplateField HeaderText="Horario">
                        <ItemTemplate><%# ((TimeSpan)Eval("HoraInicio")).ToString(@"hh\:mm") %> - <%# ((TimeSpan)Eval("HoraFin")).ToString(@"hh\:mm") %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    <asp:BoundField DataField="Observacion" HeaderText="Observación" />
                    <asp:BoundField DataField="FechaRegistro" HeaderText="Registrada" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" CssClass="btn btn-sm btn-secondary" Visible='<%# Eval("Estado").ToString()=="Activa" %>' NavigateUrl='<%# WebUtil.UrlEditarReserva(Eval("IdReserva")) %>'>Modificar reserva</asp:HyperLink><asp:Button runat="server" Text="Cancelar reserva" CssClass="btn btn-sm btn-danger" Visible='<%# Eval("Estado").ToString()=="Activa" %>' CommandName="Cancelar" CommandArgument='<%# Eval("IdReserva") %>' CausesValidation="false" OnClientClick="return confirm('¿Cancelar esta reserva? El horario quedará libre.');" /></ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="alert alert-warn">Aún no tienes reservas registradas.</div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
