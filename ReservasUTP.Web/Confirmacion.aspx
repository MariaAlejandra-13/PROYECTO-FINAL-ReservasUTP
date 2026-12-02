<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="Confirmacion.aspx.cs" Inherits="ReservasUTP.Web.Confirmacion" ResponseEncoding="utf-8" %>

<asp:Content ID="content" ContentPlaceHolderID="MainContent" runat="server">
    <div class="confirm-window">
        <div class="success-band">✔ Reserva Realizada con Éxito</div>
        <asp:Literal ID="litDatos" runat="server" /><asp:Label ID="lblCorreo" runat="server" /><div class="confirm-actions"><a href="Catalogo.aspx" class="btn">Aceptar</a></div>
    </div>
</asp:Content>
