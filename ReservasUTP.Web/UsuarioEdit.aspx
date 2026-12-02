<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="UsuarioEdit.aspx.cs" Inherits="ReservasUTP.Web.UsuarioEdit" ResponseEncoding="utf-8" %>

<asp:Content ID="content" ContentPlaceHolderID="MainContent" runat="server">
    <div class="dialog dialog-540">
        <div class="dialog-header">
            <asp:Literal ID="litTitulo" runat="server" /></div>
        <asp:Label ID="lblAviso" runat="server" Visible="false" /><div class="dialog-body">
            <div class="form-row">
                <label>Cédula institucional:</label><asp:TextBox ID="txtCedula" runat="server" MaxLength="20" /></div>
            <div class="form-row">
                <label>Nombre completo:</label><asp:TextBox ID="txtNombre" runat="server" MaxLength="100" /></div>
            <div class="form-row">
                <label>Correo institucional:</label><asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="150" /></div>
            <div class="form-row">
                <label>Rol:</label><asp:DropDownList ID="ddlRol" runat="server" /></div>
            <div class="form-row">
                <label>Contraseña:</label><asp:TextBox ID="txtClave" runat="server" TextMode="Password" /></div>
            <div class="form-actions">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="Guardar_Click" /><a href="AdminUsuarios.aspx" class="btn btn-secondary">Cancelar</a></div>
        </div>
    </div>
</asp:Content>
