using System;
using System.Web;
using System.Web.UI;
using ReservasUTP.Models;
namespace ReservasUTP.Web {
 public partial class Login : Page {
  protected void Ingresar_Click(object sender,EventArgs e) {
   try {
    var user=Usuario.Autenticar(txtCedula.Text,txtClave.Text);
    if(user==null) { lblError.Text="Credenciales incorrectas o usuario inactivo.";lblError.CssClass="alert alert-error";lblError.Visible=true;return; }
    Session.Clear(); Session["UsuarioId"]=user.IdUsuario;
    Response.Redirect("~/Catalogo.aspx",false); Context.ApplicationInstance.CompleteRequest();
   } catch(Exception) {lblError.Text="No se pudo iniciar sesión. Comprueba la conexión SQL Server.";lblError.CssClass="alert alert-error";lblError.Visible=true;}
  }
 }
}