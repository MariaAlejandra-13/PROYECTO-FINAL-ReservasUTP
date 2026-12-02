<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ReservasUTP.Web.Login" ResponseEncoding="utf-8" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="Content/site.css" rel="stylesheet" />
    <title>Iniciar sesión - Reservas UTP</title></head>
<body>
    <form id="form1" runat="server" accept-charset="utf-8">
        <div class="login-page">
            <div class="login-window">
                <div class="login-band">
                    <h1>Sistema de Reservas de Espacios</h1>
                    <p>Universidad Tecnológica de Panamá · FISC</p>
                </div>
                <div class="login-body">
                    <label>Cédula institucional:</label><asp:TextBox ID="txtCedula" runat="server" MaxLength="20" />
                    <label>Contraseña:</label><asp:TextBox ID="txtClave" runat="server" TextMode="Password" />
                    <asp:Label ID="lblError" runat="server" Visible="false" CssClass="login-error" />
                    <asp:Button ID="btnLogin" runat="server" Text="Iniciar sesión" CssClass="btn" OnClick="Ingresar_Click" />
                    <div class="demo">Demo: 1-1-1 / utp2026&nbsp;&nbsp;·&nbsp;&nbsp;8-1028-886 / tesista2026</div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
