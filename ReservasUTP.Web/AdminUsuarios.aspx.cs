using System;
using System.Web.UI.WebControls;
using ReservasUTP.Models;
namespace ReservasUTP.Web {
 public partial class AdminUsuarios : WebBase {
  protected void Page_Load(object sender,EventArgs e){RequiereAdmin();if(!IsPostBack)Cargar();}
  private void Cargar(){gvUsuarios.DataSource=Usuario.ObtenerTodos(txtBuscar.Text);gvUsuarios.DataBind();}
  protected void Buscar_Click(object sender,EventArgs e){Cargar();}
  protected void AccionFila(object sender,GridViewCommandEventArgs e){if(e.CommandName!="CambiarActivo")return;
   int id;if(!int.TryParse(Convert.ToString(e.CommandArgument),out id))return;
   if(id==UsuarioActual.IdUsuario){Aviso(lblAviso,"No puedes inactivar tu propia cuenta de administrador.");return;}
   try{var u=Usuario.ObtenerPorId(id);if(u==null)return;Usuario.CambiarActivo(id,!u.Activo);Aviso(lblAviso,"Estado de usuario actualizado.",true);Cargar();}catch(Exception){Aviso(lblAviso,"No se pudo cambiar el estado.");}
  }
 }
}