using System;
using System.Web.UI.WebControls;
using ReservasUTP.Models;
using ReservasUTP.Config;
namespace ReservasUTP.Web {
 public partial class UsuarioEdit : WebBase {
  private int Id{get{return IdQuery("id");}}
  protected void Page_Load(object sender,EventArgs e){RequiereAdmin();if(!IsPostBack){
   foreach(var rol in new[]{AppConfig.RolRegular,AppConfig.RolTesista,AppConfig.RolDocente,AppConfig.RolAdministrativo,AppConfig.RolAdministrador}) ddlRol.Items.Add(new ListItem(rol));
   litTitulo.Text=Id>0?"Modificar usuario":"Registrar nuevo usuario";
   if(Id>0){var u=Usuario.ObtenerPorId(Id);if(u==null){Response.Redirect("~/AdminUsuarios.aspx",true);return;}
    txtCedula.Text=u.Cedula;txtNombre.Text=u.Nombre;txtCorreo.Text=u.Correo;ddlRol.SelectedValue=u.Rol;
   }
  }}
  protected void Guardar_Click(object sender,EventArgs e){
   try{if(Id==0)Usuario.Crear(txtCedula.Text,txtNombre.Text,txtCorreo.Text,ddlRol.SelectedValue,txtClave.Text);
    else Usuario.Actualizar(Id,txtCedula.Text,txtNombre.Text,txtCorreo.Text,ddlRol.SelectedValue,txtClave.Text);
    Response.Redirect("~/AdminUsuarios.aspx",false);Context.ApplicationInstance.CompleteRequest();
   }catch(Exception ex){Aviso(lblAviso,"No se pudo guardar el usuario: "+(ex is ArgumentException?ex.Message:"Verifique cédula/correo duplicados y conexión SQL."));}
  }
 }
}