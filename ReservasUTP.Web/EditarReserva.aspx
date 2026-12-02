<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="EditarReserva.aspx.cs" Inherits="ReservasUTP.Web.EditarReserva" ResponseEncoding="utf-8" %>

<asp:Content ID="content" ContentPlaceHolderID="MainContent" runat="server">
    <div class="dialog dialog-620">
        <div class="dialog-header">Modificar reserva</div>
        <asp:Label ID="lblAviso" runat="server" Visible="false" /><div class="dialog-body">
            <asp:Literal ID="litReserva" runat="server" />
            <div class="form-row">
                <label>Espacio:</label><asp:DropDownList ID="ddlEspacio" runat="server" /></div>
            <div class="form-row">
                <label>Fecha:</label><asp:TextBox ID="txtFecha" runat="server" TextMode="Date" /></div>
            <div class="form-row">
                <label>Hora inicio:</label><asp:DropDownList ID="ddlInicio" runat="server" /></div>
            <div class="form-row">
                <label>Hora fin:</label><asp:DropDownList ID="ddlFin" runat="server" /></div>
            <div class="form-row">
                <label>Observación:</label><asp:TextBox ID="txtObs" runat="server" TextMode="MultiLine" MaxLength="300" Rows="3" /></div>
            <div class="form-actions">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar cambios" OnClick="Guardar_Click" /><a href="MisReservas.aspx" class="btn btn-secondary">Cerrar</a></div>
        </div>
    </div>
</asp:Content>
