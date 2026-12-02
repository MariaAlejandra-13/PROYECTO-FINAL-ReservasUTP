<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Site.Master" CodeBehind="EspacioEdit.aspx.cs" Inherits="ReservasUTP.Web.EspacioEdit" ResponseEncoding="utf-8" %>

<asp:Content ID="content" ContentPlaceHolderID="MainContent" runat="server">
    <div class="dialog dialog-680">
        <div class="dialog-header">
            <asp:Literal ID="litTitulo" runat="server" /></div>
        <asp:Label ID="lblAviso" runat="server" Visible="false" /><div class="dialog-body">
            <div class="form-row">
                <label>Nombre:</label><asp:TextBox ID="txtNombre" runat="server" MaxLength="100" /></div>
            <div class="form-row">
                <label>Categoría:</label><asp:DropDownList ID="ddlCategoria" runat="server" /></div>
            <div class="form-row">
                <label>Ubicación:</label><asp:TextBox ID="txtUbicacion" runat="server" MaxLength="150" /></div>
            <div class="form-row">
                <label>Capacidad / Tamaño m²:</label><div style="display: flex; gap: 14px">
                    <asp:TextBox ID="txtCapacidad" runat="server" TextMode="Number" Style="width: 110px" /><asp:TextBox ID="txtTamano" runat="server" Style="width: 110px" /></div>
            </div>
            <div class="form-row">
                <label>Equipamiento:</label><asp:TextBox ID="txtEquipo" runat="server" TextMode="MultiLine" Rows="3" MaxLength="500" /></div>
            <div class="form-row">
                <label>Descripción:</label><asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="4" MaxLength="1000" /></div>
            <div class="form-row">
                <label>Foto:</label><div>
                    <asp:FileUpload ID="upImagen" runat="server" /><br />
                    <asp:Image ID="imgActual" runat="server" CssClass="preview-img" /></div>
            </div>
            <div class="form-row">
                <label>Estado:</label><asp:DropDownList ID="ddlEstado" runat="server">
                    <asp:ListItem>Habilitado</asp:ListItem>
                    <asp:ListItem>Inhabilitado</asp:ListItem>
                </asp:DropDownList></div>
            <div class="form-row">
                <label>Características:</label><div class="checks">
                    <asp:CheckBox ID="chkWifi" runat="server" Text="Wi-Fi" /><asp:CheckBox ID="chkEnchufes" runat="server" Text="Enchufes" /><asp:CheckBox ID="chkAC" runat="server" Text="Aire acondicionado" /></div>
            </div>
            <div class="form-actions">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="Guardar_Click" /><a href="AdminEspacios.aspx" class="btn btn-secondary">Cancelar</a></div>
        </div>
    </div>
</asp:Content>
