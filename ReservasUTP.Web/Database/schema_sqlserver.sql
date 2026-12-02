-- Reservas UTP - HPA Final
-- Ejecutar dentro de la BD ReservasUTP si se desea aplicar manualmente.

IF OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuario (
        id_usuario INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuario PRIMARY KEY,
        cedula NVARCHAR(20) NOT NULL CONSTRAINT UQ_Usuario_Cedula UNIQUE,
        nombre NVARCHAR(100) NOT NULL,
        correo NVARCHAR(150) NOT NULL CONSTRAINT UQ_Usuario_Correo UNIQUE,
        password_hash NVARCHAR(300) NOT NULL,
        rol NVARCHAR(30) NOT NULL,
        activo BIT NOT NULL CONSTRAINT DF_Usuario_Activo DEFAULT 1,
        fecha_creacion DATETIME2(0) NOT NULL CONSTRAINT DF_Usuario_Fecha DEFAULT SYSDATETIME()
    );
END
GO

IF COL_LENGTH('dbo.Usuario','activo') IS NULL
    ALTER TABLE dbo.Usuario ADD activo BIT NOT NULL CONSTRAINT DF_Usuario_Activo_Migracion DEFAULT 1 WITH VALUES;
GO
IF COL_LENGTH('dbo.Usuario','fecha_creacion') IS NULL
    ALTER TABLE dbo.Usuario ADD fecha_creacion DATETIME2(0) NOT NULL CONSTRAINT DF_Usuario_Fecha_Migracion DEFAULT SYSDATETIME() WITH VALUES;
GO

IF OBJECT_ID(N'dbo.Espacio', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Espacio (
        id_espacio INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Espacio PRIMARY KEY,
        nombre NVARCHAR(100) NOT NULL,
        categoria NVARCHAR(50) NOT NULL,
        capacidad INT NOT NULL,
        equipamiento NVARCHAR(500) NULL,
        estado NVARCHAR(20) NOT NULL CONSTRAINT DF_Espacio_Estado DEFAULT N'Habilitado',
        descripcion NVARCHAR(1000) NULL,
        ubicacion NVARCHAR(150) NULL,
        tamano_m2 DECIMAL(8,2) NULL,
        wifi BIT NOT NULL CONSTRAINT DF_Espacio_Wifi DEFAULT 0,
        enchufes BIT NOT NULL CONSTRAINT DF_Espacio_Enchufes DEFAULT 0,
        aire_acondicionado BIT NOT NULL CONSTRAINT DF_Espacio_Aire DEFAULT 0,
        imagen NVARCHAR(255) NULL
    );
END
GO
IF COL_LENGTH('dbo.Espacio','descripcion') IS NULL ALTER TABLE dbo.Espacio ADD descripcion NVARCHAR(1000) NULL;
GO
IF COL_LENGTH('dbo.Espacio','ubicacion') IS NULL ALTER TABLE dbo.Espacio ADD ubicacion NVARCHAR(150) NULL;
GO
IF COL_LENGTH('dbo.Espacio','tamano_m2') IS NULL ALTER TABLE dbo.Espacio ADD tamano_m2 DECIMAL(8,2) NULL;
GO
IF COL_LENGTH('dbo.Espacio','wifi') IS NULL BEGIN ALTER TABLE dbo.Espacio ADD wifi BIT NOT NULL CONSTRAINT DF_Espacio_Wifi_Migracion DEFAULT 0 WITH VALUES; UPDATE dbo.Espacio SET wifi=1; END
GO
IF COL_LENGTH('dbo.Espacio','enchufes') IS NULL BEGIN ALTER TABLE dbo.Espacio ADD enchufes BIT NOT NULL CONSTRAINT DF_Espacio_Enchufes_Migracion DEFAULT 0 WITH VALUES; UPDATE dbo.Espacio SET enchufes=CASE WHEN categoria=N'Gimnasio' THEN 0 ELSE 1 END; END
GO
IF COL_LENGTH('dbo.Espacio','aire_acondicionado') IS NULL BEGIN ALTER TABLE dbo.Espacio ADD aire_acondicionado BIT NOT NULL CONSTRAINT DF_Espacio_Aire_Migracion DEFAULT 0 WITH VALUES; UPDATE dbo.Espacio SET aire_acondicionado=CASE WHEN categoria=N'Gimnasio' THEN 0 ELSE 1 END; END
GO
IF COL_LENGTH('dbo.Espacio','imagen') IS NULL ALTER TABLE dbo.Espacio ADD imagen NVARCHAR(255) NULL;
GO

IF OBJECT_ID(N'dbo.Reserva', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reserva (
        id_reserva INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reserva PRIMARY KEY,
        id_usuario INT NOT NULL,
        id_espacio INT NOT NULL,
        fecha DATE NOT NULL,
        hora_inicio TIME(0) NOT NULL,
        hora_fin TIME(0) NOT NULL,
        fecha_registro DATETIME2(0) NOT NULL CONSTRAINT DF_Reserva_FechaRegistro DEFAULT SYSDATETIME(),
        fecha_modificacion DATETIME2(0) NULL,
        estado NVARCHAR(20) NOT NULL CONSTRAINT DF_Reserva_Estado DEFAULT N'Activa',
        observacion NVARCHAR(300) NULL,
        CONSTRAINT FK_Reserva_Usuario FOREIGN KEY (id_usuario) REFERENCES dbo.Usuario(id_usuario),
        CONSTRAINT FK_Reserva_Espacio FOREIGN KEY (id_espacio) REFERENCES dbo.Espacio(id_espacio)
    );
END
GO
IF COL_LENGTH('dbo.Reserva','fecha_modificacion') IS NULL ALTER TABLE dbo.Reserva ADD fecha_modificacion DATETIME2(0) NULL;
GO
IF COL_LENGTH('dbo.Reserva','observacion') IS NULL ALTER TABLE dbo.Reserva ADD observacion NVARCHAR(300) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'IX_Reserva_Espacio_Fecha')
    CREATE INDEX IX_Reserva_Espacio_Fecha ON dbo.Reserva(id_espacio,fecha,estado);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'IX_Reserva_Usuario_Fecha')
    CREATE INDEX IX_Reserva_Usuario_Fecha ON dbo.Reserva(id_usuario,fecha,estado);
GO

-- Compatibilidad con instalaciones anteriores: valores iniciales para campos visuales.
UPDATE dbo.Espacio SET descripcion = ISNULL(descripcion,
    CASE categoria
      WHEN N'Servicios de Biblioteca' THEN N'Espacio silencioso para estudio individual o en grupos pequeños.'
      WHEN N'Cubículos de Tesis' THEN N'Cubículo de concentración para estudiantes tesistas.'
      WHEN N'Aulas de Clase' THEN N'Aula equipada para estudio, reuniones académicas y actividades universitarias.'
      WHEN N'Gimnasio' THEN N'Espacio deportivo disponible para actividades físicas universitarias.'
      WHEN N'Salón de Música' THEN N'Espacio acondicionado para ensayos y práctica musical.'
      WHEN N'Auditorios' THEN N'Espacio para conferencias, presentaciones y actividades institucionales.'
      ELSE N'Espacio universitario reservable.' END),
    ubicacion = ISNULL(ubicacion, N'Campus UTP - FISC'),
    tamano_m2 = ISNULL(tamano_m2, CASE WHEN capacidad >= 100 THEN 180 WHEN capacidad >= 30 THEN 70 WHEN capacidad >= 10 THEN 35 ELSE 16 END),
    imagen = CASE WHEN imagen IS NOT NULL AND imagen<>N'' THEN imagen WHEN nombre=N'Salón - 1 (Estudio)' THEN N'Images\\salon1.png' WHEN nombre=N'Salón - 2 (Estudio)' THEN N'Images\\salon2.png' WHEN nombre=N'Salón - 3 (Estudio)' THEN N'Images\\salon3.png' WHEN nombre=N'Salón - 4 (Estudio)' THEN N'Images\\salon4.png' WHEN nombre=N'Salón de Cómputo Biblioteca' THEN N'Images\\computo.png' WHEN nombre=N'Cubículo de Tesis A-01' THEN N'Images\\tesis1.png' WHEN nombre=N'Cubículo de Tesis A-02' THEN N'Images\\tesis2.png' WHEN nombre=N'Aula 3-104 (Edificio 3)' THEN N'Images\\aula3104.png' WHEN nombre=N'Laboratorio Sistemas 3-201' THEN N'Images\\lab3201.png' WHEN nombre=N'Cancha Multiuso Techada' THEN N'Images\\cancha.png' WHEN nombre=N'Área de Pesas y Cardio' THEN N'Images\\pesas.png' WHEN nombre=N'Salón de Ensayo Musical 1' THEN N'Images\\musica1.png' WHEN nombre=N'Auditorio Principal FISC' THEN N'Images\\auditorio.png' WHEN nombre=N'Salón - 5 (Mantenimiento)' THEN N'Images\\salon5.png' ELSE N'Images\\espacio_default.png' END;
GO
GO

-- Fotos de referencia para los nuevos detalles visuales. Se aplican también sobre una BD existente.
UPDATE dbo.Espacio SET imagen=N'https://images.pexels.com/photos/35530601/pexels-photo-35530601.jpeg?auto=compress&cs=tinysrgb&w=1200' WHERE nombre IN (N'Salón - 1 (Estudio)',N'Salón - 2 (Estudio)',N'Salón - 3 (Estudio)',N'Salón - 4 (Estudio)');
UPDATE dbo.Espacio SET imagen=N'https://images.pexels.com/photos/35571660/pexels-photo-35571660.jpeg?auto=compress&cs=tinysrgb&w=1200' WHERE nombre IN (N'Salón de Cómputo Biblioteca',N'Laboratorio Sistemas 3-201');
UPDATE dbo.Espacio SET imagen=N'https://images.pexels.com/photos/4307568/pexels-photo-4307568.jpeg?auto=compress&cs=tinysrgb&w=1200' WHERE nombre IN (N'Cubículo de Tesis A-01',N'Cubículo de Tesis A-02');
UPDATE dbo.Espacio SET imagen=N'https://images.pexels.com/photos/6980997/pexels-photo-6980997.jpeg?auto=compress&cs=tinysrgb&w=1200' WHERE nombre IN (N'Aula 3-104 (Edificio 3)',N'Salón - 5 (Mantenimiento)');
UPDATE dbo.Espacio SET imagen=N'https://images.pexels.com/photos/4946389/pexels-photo-4946389.jpeg?auto=compress&cs=tinysrgb&w=1200' WHERE nombre=N'Cancha Multiuso Techada';
UPDATE dbo.Espacio SET imagen=N'Images\\pesas.png' WHERE nombre=N'Área de Pesas y Cardio';
UPDATE dbo.Espacio SET imagen=N'https://images.pexels.com/photos/32218646/pexels-photo-32218646.jpeg?auto=compress&cs=tinysrgb&w=1200' WHERE nombre=N'Salón de Ensayo Musical 1';
UPDATE dbo.Espacio SET imagen=N'https://images.pexels.com/photos/20059731/pexels-photo-20059731.jpeg?auto=compress&cs=tinysrgb&w=1200' WHERE nombre=N'Auditorio Principal FISC';
GO
