<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Disponibilidad.aspx.cs" Inherits="ReservasUTP.Web.Disponibilidad" ResponseEncoding="utf-8" %>

<asp:Content ID="content" ContentPlaceHolderID="MainContent" runat="server">
    <div class="avail-toolbar">
        <div class="stack">
            <label>Espacio / Salón:</label><asp:DropDownList ID="ddlEspacio" runat="server" CssClass="spacebox" AutoPostBack="true" OnSelectedIndexChanged="CambiarEspacio" /></div>
        <div class="stack">
            <label>Fecha:</label><asp:TextBox ID="txtFecha" runat="server" TextMode="Date" CssClass="datebox" /></div>
        <div class="stack">
            <label>Vista:</label><asp:DropDownList ID="ddlVista" runat="server" CssClass="viewbox">
                <asp:ListItem Value="diaria">Diaria</asp:ListItem>
                <asp:ListItem Value="semanal">Semanal</asp:ListItem>
            </asp:DropDownList></div>
        <asp:Button ID="btnConsultar" runat="server" Text="Actualizar disponibilidad" OnClick="Consultar_Click" />
        <a href="Catalogo.aspx" class="btn btn-secondary">← Volver al catálogo</a>
    </div>
    <asp:Label ID="lblError" runat="server" Visible="false" />
    <asp:Panel ID="pnlDetalle" runat="server" CssClass="detail-strip">
        <div class="detail-photo-box">
            <asp:Image ID="imgEspacio" runat="server" CssClass="detail-photo" AlternateText="Foto del espacio" /></div>
        <div class="detail-copy">
            <h2>
                <asp:Literal ID="litNombre" runat="server" /></h2>
            <p class="meta1">
                <asp:Literal ID="litCategoria" runat="server" />&nbsp;&nbsp;&nbsp;·&nbsp;&nbsp;&nbsp;<asp:Literal ID="litUbicacion" runat="server" /></p>
            <p class="meta2">
                <asp:Literal ID="litCapacidad" runat="server" />&nbsp;&nbsp;&nbsp;·&nbsp;&nbsp;&nbsp;<asp:Literal ID="litTamano" runat="server" /></p>
            <p class="meta3">
                <asp:Literal ID="litWifi" runat="server" />&nbsp;&nbsp;&nbsp;·&nbsp;&nbsp;&nbsp;<asp:Literal ID="litEnchufes" runat="server" />&nbsp;&nbsp;&nbsp;·&nbsp;&nbsp;&nbsp;<asp:Literal ID="litAC" runat="server" /></p>
            <p class="descr">
                <asp:Literal ID="litDescripcion" runat="server" /></p>
            <p class="equip">Equipamiento:
                <asp:Literal ID="litEquipo" runat="server" /></p>
        </div>
    </asp:Panel>
    <div class="matrix-wrap">
        <asp:Literal ID="litMatriz" runat="server" /></div>
    <div class="reserve-box">
        <div class="reserve-title">Solicitar y confirmar reserva</div>
        <div class="reserve-row">
            <div class="stack">
                <label>Espacio seleccionado:</label><asp:DropDownList ID="ddlReservarEspacio" runat="server" CssClass="selected-space" /></div>
            <div class="stack">
                <label>Fecha:</label><asp:TextBox ID="txtReservarFecha" runat="server" TextMode="Date" CssClass="selected-date" /></div>
            <div class="stack">
                <label>Hora de inicio:</label><asp:DropDownList ID="ddlInicio" runat="server" /></div>
            <div class="stack">
                <label>Hora de fin:</label><asp:DropDownList ID="ddlFin" runat="server" /></div>
        </div>
        <div class="reserve-bottom">
            <asp:CheckBox ID="chkFalloCorreo" runat="server" Text=" Simular fallo en servicio SMTP (EX-04, no bloqueante)" /><asp:CheckBox ID="chkFalloBD" runat="server" Text=" Simular error al consultar disponibilidad (EX-02)" /><asp:Button ID="btnReservar" runat="server" Text="Confirmar reserva" OnClick="Reservar_Click" /><span class="tip">Tip: haga clic en una celda Disponible para precargar espacio, fecha y horario.</span></div>
    </div>
</asp:Content>
