# Sistema de Gestión de Reservas de Espacios Universitarios

## Proyecto Semestral — Herramientas de Programación Aplicada III

**Universidad Tecnológica de Panamá**  
**Facultad de Ingeniería de Sistemas Computacionales**  
**Asignatura:** Herramientas de Programación Aplicada III  
**Tecnología principal:** ASP.NET Web Forms con C#  
**Framework:** .NET Framework 4.8  
**Base de datos:** Microsoft SQL Server  
**Periodo académico:** II Semestre 2026  

---

## 1. Descripción General

El **Sistema de Gestión de Reservas de Espacios Universitarios** es una aplicación web desarrollada en **ASP.NET Web Forms utilizando C# y .NET Framework 4.8**, diseñada para facilitar la consulta, administración y reserva de espacios disponibles dentro de una institución universitaria.

La aplicación centraliza la información relacionada con usuarios, espacios, horarios y reservas utilizando una base de datos en **Microsoft SQL Server**.

El sistema permite que los usuarios institucionales consulten los espacios disponibles, visualicen sus características antes de reservar, revisen la disponibilidad por fecha y horario, creen reservas y administren posteriormente sus propias reservaciones.

Adicionalmente, cuenta con funcionalidades administrativas para gestionar usuarios, espacios y reservas desde una interfaz web.

El proyecto fue desarrollado inicialmente como una aplicación académica orientada a la administración de reservas y posteriormente adaptado a una interfaz web utilizando las herramientas estudiadas durante el curso de **Herramientas de Programación Aplicada III**.

---

# 2. Objetivo del Proyecto

El objetivo principal es implementar una aplicación web que permita administrar de forma organizada y segura las reservas de espacios universitarios, reduciendo conflictos de horario y facilitando el acceso a la información de disponibilidad.

El sistema busca:

- Centralizar la información de espacios y reservas.
- Permitir la consulta de disponibilidad antes de realizar una reserva.
- Evitar reservas duplicadas o superpuestas.
- Aplicar restricciones de uso según el rol del usuario.
- Controlar límites de horas de reserva.
- Mantener un historial persistente en SQL Server.
- Permitir modificar y cancelar reservas existentes.
- Gestionar usuarios institucionales.
- Administrar espacios y sus características.
- Mostrar fotografías e información detallada antes de reservar.
- Mantener controles de seguridad y validación en las operaciones.

---

# 3. Funcionalidades Implementadas

## 3.1 Inicio de Sesión

El sistema dispone de autenticación mediante:

- Cédula institucional.
- Contraseña.
- Identificación del rol del usuario.
- Validación de estado activo/inactivo.

Después de una autenticación correcta, la información del usuario se almacena en la sesión web para mantener su identidad durante la navegación.

Las contraseñas no se almacenan en texto plano en la base de datos.

---

## 3.2 Catálogo de Espacios

El usuario puede visualizar los espacios disponibles mediante un catálogo gráfico.

Cada espacio puede presentar:

- Fotografía.
- Nombre.
- Categoría.
- Ubicación.
- Capacidad máxima.
- Tamaño aproximado en metros cuadrados.
- Disponibilidad de Wi-Fi.
- Disponibilidad de enchufes.
- Aire acondicionado.
- Equipamiento.
- Descripción.
- Estado del espacio.

Los espacios inhabilitados no son ofrecidos normalmente como opciones reservables.

---

## 3.3 Consulta de Disponibilidad

El sistema permite consultar la disponibilidad de los espacios mediante:

- Selección de espacio.
- Selección de fecha.
- Vista diaria.
- Vista semanal.
- Bloques horarios.

La interfaz distingue visualmente:

- **Disponible**
- **Ocupado**

La disponibilidad se determina utilizando las reservas activas almacenadas en SQL Server.

---

## 3.4 Creación de Reservas

Antes de registrar una reserva, el sistema ejecuta diferentes validaciones.

Entre ellas:

- Usuario autenticado.
- Usuario activo.
- Espacio existente.
- Espacio habilitado.
- Fecha válida.
- Hora inicial válida.
- Hora final válida.
- Horario dentro del rango permitido.
- Rol autorizado para la categoría.
- Ausencia de solapamiento con otra reserva.
- Cumplimiento del límite semanal correspondiente.

Una reserva únicamente se registra cuando todas las validaciones requeridas son satisfactorias.

---

## 3.5 Confirmación de Reserva

Cuando una reserva se registra correctamente, el sistema muestra una pantalla de confirmación con información como:

- Número de reserva.
- Usuario.
- Rol.
- Espacio.
- Categoría.
- Fecha.
- Horario.
- Estado.

También se presenta el tiempo de procesamiento de la operación.

---

## 3.6 Mis Reservas

Cada usuario puede consultar sus reservas registradas.

Desde esta sección puede visualizar:

- Espacio.
- Fecha.
- Hora de inicio.
- Hora de finalización.
- Estado.
- Fecha de registro.
- Observaciones.

Dependiendo del estado de la reserva, también puede realizar acciones posteriores.

---

## 3.7 Modificación de Reservas

El sistema permite modificar una reserva existente.

Al modificarla se vuelven a ejecutar las validaciones necesarias para evitar:

- Horarios inválidos.
- Solapamientos.
- Uso de espacios inhabilitados.
- Reservas no autorizadas por rol.
- Superación de límites semanales.

La modificación queda registrada en la base de datos.

---

## 3.8 Cancelación de Reservas

Una reserva puede cambiar su estado a:

`Cancelada`

La reserva no se elimina físicamente de la base de datos.

Esto permite mantener historial de las operaciones realizadas.

Una reserva cancelada deja de ocupar el horario correspondiente.

---

# 4. Administración del Sistema

Los usuarios con rol **Administrador** cuentan con acceso a funcionalidades adicionales.

## 4.1 Administración de Usuarios

El administrador puede:

- Consultar usuarios registrados.
- Registrar nuevos usuarios.
- Modificar información de usuarios existentes.
- Cambiar roles.
- Cambiar contraseñas.
- Marcar usuarios como activos.
- Marcar usuarios como inactivos.

Los usuarios pueden clasificarse mediante roles como:

- Estudiante Regular.
- Estudiante Tesista.
- Docente.
- Administrativo.
- Administrador.

---

## 4.2 Administración de Espacios

El administrador puede gestionar los espacios disponibles dentro del sistema.

Puede modificar:

- Nombre.
- Categoría.
- Capacidad.
- Descripción.
- Ubicación.
- Tamaño.
- Wi-Fi.
- Enchufes.
- Aire acondicionado.
- Equipamiento.
- Imagen.
- Estado.

Los espacios pueden marcarse como:

- Habilitados.
- Inhabilitados.

---

## 4.3 Administración de Reservas

El administrador puede consultar las reservas registradas por los usuarios del sistema.

Esto facilita revisar:

- Usuario responsable.
- Rol.
- Espacio.
- Fecha.
- Horario.
- Estado.

También puede realizar acciones administrativas cuando sea necesario.

---

# 5. Reglas y Validaciones

El sistema implementa diferentes reglas para garantizar consistencia en las reservas.

## Control por Roles

Algunas categorías pueden estar restringidas a determinados tipos de usuarios.

Por ejemplo, los espacios destinados específicamente a trabajos de tesis pueden limitarse a usuarios con el rol correspondiente.

Si un usuario intenta reservar un espacio que no corresponde a su rol, la operación es rechazada y se muestra un mensaje indicando el motivo.

---

## Control de Horarios

El sistema evita que dos reservas activas ocupen el mismo espacio durante períodos superpuestos.

Antes de registrar una reserva se consulta nuevamente la disponibilidad.

---

## Control de Límite Semanal

El sistema calcula las horas reservadas por el usuario durante la semana correspondiente.

Si una nueva reserva provoca que se supere el máximo permitido, la operación es rechazada.

---

## Espacios Inhabilitados

Un espacio marcado como inhabilitado no puede utilizarse para crear nuevas reservas.

Esto permite representar situaciones como:

- mantenimiento;
- reparación;
- cierre temporal;
- restricciones administrativas.

---

# 6. Manejo de Errores

El proyecto contempla manejo controlado de diferentes situaciones de error.

Entre ellas:

- Credenciales incorrectas.
- Usuario inactivo.
- Espacio inhabilitado.
- Horario ocupado.
- Rol no autorizado.
- Límite semanal excedido.
- Error al recuperar información.
- Problemas de conexión.
- Fallo de servicio de notificación.

Los errores son mostrados mediante mensajes comprensibles para el usuario.

La aplicación incluye además escenarios controlados de simulación que permiten demostrar determinados errores durante las pruebas académicas.

---

# 7. Seguridad Implementada

## Protección de Contraseñas

Las contraseñas se almacenan utilizando técnicas de hashing y no como texto plano directamente recuperable.

---

## Consultas Parametrizadas

Las operaciones realizadas contra SQL Server utilizan parámetros en lugar de concatenar directamente entradas proporcionadas por el usuario.

Esto reduce riesgos asociados con entradas maliciosas y errores en la construcción de consultas.

---

## Sesiones ASP.NET

La aplicación utiliza la sesión web para mantener la información correspondiente al usuario autenticado durante la navegación.

---

## Restricción Administrativa

Las páginas destinadas a administración verifican que el usuario autenticado posea el rol correspondiente antes de permitir el acceso.

---

# 8. Tecnologías Utilizadas

| Tecnología | Uso |
|---|---|
| C# | Lenguaje principal |
| ASP.NET Web Forms | Desarrollo de interfaz web |
| .NET Framework 4.8 | Plataforma de ejecución |
| Microsoft SQL Server | Base de datos |
| ADO.NET | Comunicación entre C# y SQL Server |
| HTML | Estructura de las páginas |
| CSS | Diseño y presentación |
| ASP.NET Server Controls | Controles manejados desde C# |
| IIS Express | Servidor local de desarrollo |
| Visual Studio 2022 | Entorno de desarrollo |
| Git | Control de versiones |
| GitHub | Repositorio del proyecto |

---

# 9. Controles ASP.NET Utilizados

Entre los controles utilizados durante el desarrollo se encuentran:

- `asp:TextBox`
- `asp:Button`
- `asp:Label`
- `asp:Literal`
- `asp:DropDownList`
- `asp:GridView`
- `asp:Repeater`
- `asp:HyperLink`
- `asp:Image`
- `asp:CheckBox`
- `asp:FileUpload`

Estos controles utilizan `runat="server"` para permitir su manejo desde los archivos de código C# asociados a cada página.

---

# 10. Base de Datos

La base utilizada por el sistema se denomina:

```text
ReservasUTP
```

El proyecto trabaja con Microsoft SQL Server.

La instancia utilizada puede configurarse directamente desde:

```text
Web.config
```

Ejemplo:

```xml
<connectionStrings>
  <add
    name="ReservasUTP"
    connectionString="Data Source=TU-EQUIPO\SQLEXPRESS;Initial Catalog=ReservasUTP;Integrated Security=True;Connect Timeout=15"
    providerName="System.Data.SqlClient" />
</connectionStrings>
```

Cada desarrollador debe reemplazar:

```text
TU-EQUIPO\SQLEXPRESS
```

por el nombre correspondiente a su instancia de SQL Server.

---

# 11. Tablas Principales

## Usuario

Almacena la información de las personas autorizadas para utilizar el sistema.

Campos principales:

- `id_usuario`
- `cedula`
- `nombre`
- `correo`
- `password_hash`
- `rol`
- `activo`
- `fecha_creacion`

---

## Espacio

Almacena los lugares disponibles dentro del sistema.

Campos principales:

- `id_espacio`
- `nombre`
- `categoria`
- `capacidad`
- `equipamiento`
- `estado`
- `descripcion`
- `ubicacion`
- `tamano_m2`
- `wifi`
- `enchufes`
- `aire_acondicionado`
- `imagen`

---

## Reserva

Relaciona un usuario con un espacio durante una fecha y horario determinados.

Campos principales:

- `id_reserva`
- `id_usuario`
- `id_espacio`
- `fecha`
- `hora_inicio`
- `hora_fin`
- `fecha_registro`
- `fecha_modificacion`
- `estado`
- `observacion`

---

# 12. Relación General de Datos

```text
Usuario
   │
   │ 1
   │
   └────────── N
              Reserva
              N
              │
              │
              1
           Espacio
```

Un usuario puede realizar múltiples reservas.

Un espacio puede aparecer en múltiples reservas en fechas y horarios diferentes.

Cada reserva pertenece a un único usuario y un único espacio.

# 14. Principales Páginas Web

| Página | Descripción |
|---|---|
| `Login.aspx` | Inicio de sesión |
| `Catalogo.aspx` | Catálogo visual de espacios |
| `Disponibilidad.aspx` | Consulta de horarios y creación de reserva |
| `Confirmacion.aspx` | Resultado de reserva |
| `MisReservas.aspx` | Reservas del usuario |
| `EditarReserva.aspx` | Modificación de reserva |
| `AdminUsuarios.aspx` | Administración de usuarios |
| `UsuarioEdit.aspx` | Creación/edición de usuario |
| `AdminEspacios.aspx` | Administración de espacios |
| `EspacioEdit.aspx` | Creación/edición de espacio |
| `AdminReservas.aspx` | Consulta administrativa de reservas |

---

# 15. Requisitos de Instalación

Para ejecutar el proyecto se recomienda disponer de:

- Windows 10 u 11.
- Visual Studio 2022.
- .NET Framework 4.8.
- Microsoft SQL Server.
- SQL Server Management Studio.
- IIS Express.
- Navegador web actualizado.

En Visual Studio Installer debe estar instalada la carga de trabajo:

```text
ASP.NET and web development
```

También deben estar disponibles las herramientas y plantillas correspondientes a:

```text
.NET Framework 4.8
ASP.NET Web Forms
```

---

# 16. Instrucciones de Instalación y Ejecución

## Paso 1 — Clonar el repositorio

```bash
git clone URL_DEL_REPOSITORIO
```

Ingresar posteriormente a la carpeta descargada.

---

## Paso 2 — Abrir la solución

Abrir en Visual Studio:

```text
ReservasUTP.sln
```

---

## Paso 3 — Verificar .NET Framework

Comprobar que el proyecto utilice:

```text
.NET Framework 4.8
```

---

## Paso 4 — Configurar SQL Server

Verificar que exista una instancia de SQL Server disponible.

Ejemplo:

```text
EQUIPO\SQLEXPRESS
```

---

## Paso 5 — Configurar Web.config

Modificar la cadena:

```xml
Data Source=TU-EQUIPO\SQLEXPRESS;
Initial Catalog=ReservasUTP;
Integrated Security=True;
```

utilizando el nombre real del servidor.

---

## Paso 6 — Preparar la Base de Datos

La aplicación utiliza la base:

```text
ReservasUTP
```

La estructura SQL requerida se encuentra dentro del directorio:

```text
Database/
```

Si la base ya existe, deben verificarse las columnas requeridas por la versión actual.

---

## Paso 7 — Compilar

En Visual Studio:

```text
Build
→ Rebuild Solution
```

La solución debe finalizar sin errores.

---

## Paso 8 — Ejecutar

Utilizar:

```text
F5
```

o:

```text
Ctrl + F5
```

Visual Studio iniciará IIS Express y abrirá la aplicación en el navegador.

---

# 17. Usuarios de Demostración

El proyecto incluye usuarios semilla para facilitar pruebas académicas.

Ejemplos:

| Tipo | Cédula | Contraseña |
|---|---|---|
| Estudiante Regular | `1-1-1` | `utp2026` |
| Estudiante Tesista | `8-1028-886` | `tesista2026` |
| Docente | `8-500-101` | `docente2026` |
| Administrador | `8-400-202` | `admin2026` |

> Estas credenciales corresponden exclusivamente a datos de demostración del proyecto académico.

---

# 18. Flujo Básico de Uso

## Usuario institucional

```text
Iniciar sesión
        ↓
Consultar catálogo
        ↓
Seleccionar espacio
        ↓
Consultar disponibilidad
        ↓
Seleccionar fecha y horario
        ↓
Confirmar reserva
        ↓
Visualizar confirmación
        ↓
Consultar Mis Reservas
```

---

## Administrador

```text
Iniciar sesión
        ↓
Acceder al Panel Administrativo
        ↓
┌─────────────────┬─────────────────┬─────────────────┐
│ Usuarios        │ Espacios        │ Reservas        │
├─────────────────┼─────────────────┼─────────────────┤
│ Crear           │ Crear           │ Consultar       │
│ Editar          │ Editar          │ Revisar         │
│ Activar         │ Habilitar       │ Administrar     │
│ Inactivar       │ Inhabilitar     │                 │
└─────────────────┴─────────────────┴─────────────────┘
```

---

# 19. Evidencias de Funcionamiento

Para documentar visualmente el proyecto se recomienda incluir capturas de las siguientes funciones.

## Inicio de Sesión

```markdown
<img width="618" height="569" alt="image" src="https://github.com/user-attachments/assets/3e52a7c9-cc37-4997-a4ee-a304f552fbcc" />
```

## Catálogo

```markdown
<img width="1446" height="743" alt="image" src="https://github.com/user-attachments/assets/da3f67b1-5974-4a27-98fd-da075f8b1627" />
```

## Disponibilidad

```markdown
<img width="1888" height="886" alt="image" src="https://github.com/user-attachments/assets/9d263d15-4b88-49f5-98fa-2c7e71a169ef" />
```

## Reserva Exitosa

```markdown
<img width="671" height="604" alt="image" src="https://github.com/user-attachments/assets/1947b110-6cba-46ed-9522-98055038d02e" />
```

## Validación de Horario Ocupado

```markdown
<img width="1133" height="358" alt="image" src="https://github.com/user-attachments/assets/07367113-7083-4c68-9745-88f78f8452e2" />
```

## Restricción por Rol

```markdown
<img width="1189" height="378" alt="image" src="https://github.com/user-attachments/assets/471cef35-7cf1-423e-9476-bdb5243fa2fb" />
```

## Límite Semanal

```markdown
<img width="1136" height="380" alt="image" src="https://github.com/user-attachments/assets/7cd3f363-6733-4177-bc07-2fdf4d1f5a1e" />

```

## Administración de Usuarios

```markdown
<img width="1882" height="805" alt="image" src="https://github.com/user-attachments/assets/b00344b5-777c-42ce-b324-a1343591cc09" />
```

## Administración de Espacios

```markdown
<img width="1893" height="857" alt="image" src="https://github.com/user-attachments/assets/cfb41eeb-bdb4-4f62-9b5f-f24e3ac7bd34" />
```

---

# 20. Verificación Directa en SQL Server

Para consultar los usuarios:

```sql
USE ReservasUTP;
GO

SELECT
    id_usuario,
    cedula,
    nombre,
    correo,
    rol,
    activo
FROM dbo.Usuario
ORDER BY id_usuario;
```

---

Para consultar los espacios:

```sql
SELECT
    id_espacio,
    nombre,
    categoria,
    capacidad,
    ubicacion,
    tamano_m2,
    wifi,
    enchufes,
    aire_acondicionado,
    estado
FROM dbo.Espacio
ORDER BY categoria, nombre;
```

---

Para consultar reservas con información completa:

```sql
SELECT
    R.id_reserva,
    U.nombre AS Usuario,
    U.rol AS Rol,
    E.nombre AS Espacio,
    E.categoria AS Categoria,
    R.fecha,
    R.hora_inicio,
    R.hora_fin,
    R.estado,
    R.fecha_registro,
    R.fecha_modificacion
FROM dbo.Reserva R
INNER JOIN dbo.Usuario U
    ON R.id_usuario = U.id_usuario
INNER JOIN dbo.Espacio E
    ON R.id_espacio = E.id_espacio
ORDER BY R.id_reserva DESC;
```

---

# 21. Comprobación de Persistencia

Una de las características fundamentales del proyecto es que las operaciones realizadas desde la aplicación tienen efecto real en SQL Server.

Por ejemplo:

### Registrar usuario

```text
Aplicación Web
→ Administrar Usuarios
→ Nuevo Usuario
→ Guardar
```

El registro puede comprobarse posteriormente mediante:

```sql
SELECT * FROM dbo.Usuario;
```

### Inactivar usuario

Al modificar su estado desde la aplicación:

```text
activo = 0
```

queda registrado en SQL Server.

### Modificar espacio

Los cambios de:

- capacidad;
- ubicación;
- Wi-Fi;
- enchufes;
- aire acondicionado;
- estado;

se actualizan en la tabla `Espacio`.

### Crear reserva

La nueva operación se registra en:

```text
dbo.Reserva
```

### Modificar reserva

El sistema actualiza sus datos y puede registrar:

```text
fecha_modificacion
```

### Cancelar reserva

La reserva conserva su historial y cambia a:

```text
estado = Cancelada
```

---

# 22. Simulaciones Académicas Incluidas

Para facilitar la demostración y validación del comportamiento del sistema se mantienen escenarios controlados de simulación.

Entre ellos:

- Simulación de error al recuperar información desde base de datos.
- Simulación de fallo del servicio de notificación.

Estas funciones permiten demostrar que el sistema puede reaccionar de forma controlada ante errores sin comprometer innecesariamente los registros ya almacenados.

---

# 23. Notificaciones

El sistema contempla el proceso de notificación asociado a las reservas.

En el entorno académico actual, el servicio puede utilizar una simulación controlada en lugar de depender obligatoriamente de un servidor SMTP institucional externo.

Esto permite demostrar el flujo de confirmación y el comportamiento frente a fallos del servicio sin requerir credenciales externas.

---

# 24. Consideraciones de Desarrollo

La aplicación fue desarrollada procurando:

- Separar responsabilidades.
- Evitar lógica innecesaria directamente en las páginas.
- Reutilizar métodos comunes.
- Parametrizar consultas SQL.
- Centralizar reglas de uso.
- Mantener persistencia real.
- Manejar errores de manera controlada.
- Mantener una interfaz consistente.
- Utilizar sesiones correctamente en el entorno web.
- Evitar almacenar contraseñas directamente en texto plano.

---

# Integrantes

- **María Townshend**
- **Justin Okada**
- **Gabriel Jiménez**
- **Neo Aji**

---

# 25. Contexto Académico

**Universidad Tecnológica de Panamá**  
**Facultad de Ingeniería de Sistemas Computacionales**  
**Asignatura:** Herramientas de Programación Aplicada III  
**Proyecto:** Sistema de Gestión de Reservas de Espacios Universitarios  
**Periodo:** II Semestre 2026  
