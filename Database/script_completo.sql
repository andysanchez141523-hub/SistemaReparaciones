-- ============================================================
-- SCRIPT COMPLETO (se puede ejecutar varias veces sin errores)
-- Abrir un New Query VACIO, pegar todo y presionar F5 una sola vez
-- ============================================================
USE master;
GO
IF DB_ID('ReparacionesDB') IS NOT NULL
BEGIN
    ALTER DATABASE ReparacionesDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ReparacionesDB;
END
GO

-- ============================================================
-- Base de datos: ReparacionesDB
-- ============================================================
IF DB_ID('ReparacionesDB') IS NULL CREATE DATABASE ReparacionesDB;
GO
USE ReparacionesDB;
GO

-- ===================== TABLAS =====================
CREATE TABLE Usuarios (
    UsuarioID         INT IDENTITY(1,1) CONSTRAINT PK_Usuarios PRIMARY KEY,
    Nombre            VARCHAR(100) NOT NULL,
    CorreoElectronico VARCHAR(100) NOT NULL,
    Telefono          VARCHAR(20)  NULL
);

CREATE TABLE Equipos (
    EquipoID   INT IDENTITY(1,1) CONSTRAINT PK_Equipos PRIMARY KEY,
    TipoEquipo VARCHAR(50)  NOT NULL,
    Modelo     VARCHAR(100) NOT NULL,
    UsuarioID  INT NOT NULL,
    CONSTRAINT FK_Equipos_Usuarios FOREIGN KEY (UsuarioID) REFERENCES Usuarios(UsuarioID)
);

CREATE TABLE Tecnicos (
    TecnicoID    INT IDENTITY(1,1) CONSTRAINT PK_Tecnicos PRIMARY KEY,
    Nombre       VARCHAR(100) NOT NULL,
    Especialidad VARCHAR(100) NULL
);

CREATE TABLE Reparaciones (
    ReparacionID   INT IDENTITY(1,1) CONSTRAINT PK_Reparaciones PRIMARY KEY,
    EquipoID       INT NOT NULL,
    FechaSolicitud DATE NOT NULL DEFAULT GETDATE(),
    Estado         VARCHAR(30) NOT NULL DEFAULT 'Pendiente',
    CONSTRAINT FK_Reparaciones_Equipos FOREIGN KEY (EquipoID) REFERENCES Equipos(EquipoID)
);

CREATE TABLE Asignaciones (
    AsignacionID    INT IDENTITY(1,1) CONSTRAINT PK_Asignaciones PRIMARY KEY,
    ReparacionID    INT NOT NULL,
    TecnicoID       INT NOT NULL,
    FechaAsignacion DATE NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Asignaciones_Reparaciones FOREIGN KEY (ReparacionID) REFERENCES Reparaciones(ReparacionID),
    CONSTRAINT FK_Asignaciones_Tecnicos     FOREIGN KEY (TecnicoID)    REFERENCES Tecnicos(TecnicoID)
);

CREATE TABLE DetallesReparacion (
    DetalleID    INT IDENTITY(1,1) CONSTRAINT PK_DetallesReparacion PRIMARY KEY,
    ReparacionID INT NOT NULL,
    Descripcion  VARCHAR(255) NOT NULL,
    FechaInicio  DATE NULL,
    FechaFin     DATE NULL,
    CONSTRAINT FK_Detalles_Reparaciones FOREIGN KEY (ReparacionID) REFERENCES Reparaciones(ReparacionID)
);

-- Tabla para el Login
CREATE TABLE Administradores (
    AdminID   INT IDENTITY(1,1) CONSTRAINT PK_Administradores PRIMARY KEY,
    Usuario   VARCHAR(50) NOT NULL UNIQUE,
    ClaveHash VARBINARY(32) NOT NULL
);
INSERT INTO Administradores (Usuario, ClaveHash)
VALUES ('admin', HASHBYTES('SHA2_256', 'admin123'));
GO

-- ===================== PROCEDIMIENTOS: USUARIOS =====================
CREATE PROCEDURE sp_Usuarios_Crear
    @Nombre VARCHAR(100), @CorreoElectronico VARCHAR(100), @Telefono VARCHAR(20)
AS BEGIN
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono) VALUES (@Nombre, @CorreoElectronico, @Telefono);
END
GO
CREATE PROCEDURE sp_Usuarios_Listar AS BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico, Telefono FROM Usuarios ORDER BY Nombre;
END
GO
CREATE PROCEDURE sp_Usuarios_Obtener @UsuarioID INT AS BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico, Telefono FROM Usuarios WHERE UsuarioID = @UsuarioID;
END
GO
CREATE PROCEDURE sp_Usuarios_Modificar
    @UsuarioID INT, @Nombre VARCHAR(100), @CorreoElectronico VARCHAR(100), @Telefono VARCHAR(20)
AS BEGIN
    UPDATE Usuarios SET Nombre=@Nombre, CorreoElectronico=@CorreoElectronico, Telefono=@Telefono
    WHERE UsuarioID=@UsuarioID;
END
GO
CREATE PROCEDURE sp_Usuarios_Borrar @UsuarioID INT AS BEGIN
    DELETE FROM Usuarios WHERE UsuarioID=@UsuarioID;
END
GO

-- ===================== PROCEDIMIENTOS: EQUIPOS =====================
CREATE PROCEDURE sp_Equipos_Crear
    @TipoEquipo VARCHAR(50), @Modelo VARCHAR(100), @UsuarioID INT
AS BEGIN
    INSERT INTO Equipos (TipoEquipo, Modelo, UsuarioID) VALUES (@TipoEquipo, @Modelo, @UsuarioID);
END
GO
CREATE PROCEDURE sp_Equipos_Listar AS BEGIN
    SELECT e.EquipoID, e.TipoEquipo, e.Modelo, e.UsuarioID, u.Nombre AS NombreUsuario
    FROM Equipos e INNER JOIN Usuarios u ON u.UsuarioID = e.UsuarioID
    ORDER BY e.EquipoID;
END
GO
CREATE PROCEDURE sp_Equipos_Obtener @EquipoID INT AS BEGIN
    SELECT e.EquipoID, e.TipoEquipo, e.Modelo, e.UsuarioID, u.Nombre AS NombreUsuario
    FROM Equipos e INNER JOIN Usuarios u ON u.UsuarioID = e.UsuarioID
    WHERE e.EquipoID=@EquipoID;
END
GO
CREATE PROCEDURE sp_Equipos_Modificar
    @EquipoID INT, @TipoEquipo VARCHAR(50), @Modelo VARCHAR(100), @UsuarioID INT
AS BEGIN
    UPDATE Equipos SET TipoEquipo=@TipoEquipo, Modelo=@Modelo, UsuarioID=@UsuarioID WHERE EquipoID=@EquipoID;
END
GO
CREATE PROCEDURE sp_Equipos_Borrar @EquipoID INT AS BEGIN
    DELETE FROM Equipos WHERE EquipoID=@EquipoID;
END
GO

-- ===================== PROCEDIMIENTOS: TECNICOS =====================
CREATE PROCEDURE sp_Tecnicos_Crear @Nombre VARCHAR(100), @Especialidad VARCHAR(100) AS BEGIN
    INSERT INTO Tecnicos (Nombre, Especialidad) VALUES (@Nombre, @Especialidad);
END
GO
CREATE PROCEDURE sp_Tecnicos_Listar AS BEGIN
    SELECT TecnicoID, Nombre, Especialidad FROM Tecnicos ORDER BY Nombre;
END
GO
CREATE PROCEDURE sp_Tecnicos_Obtener @TecnicoID INT AS BEGIN
    SELECT TecnicoID, Nombre, Especialidad FROM Tecnicos WHERE TecnicoID=@TecnicoID;
END
GO
CREATE PROCEDURE sp_Tecnicos_Modificar @TecnicoID INT, @Nombre VARCHAR(100), @Especialidad VARCHAR(100) AS BEGIN
    UPDATE Tecnicos SET Nombre=@Nombre, Especialidad=@Especialidad WHERE TecnicoID=@TecnicoID;
END
GO
CREATE PROCEDURE sp_Tecnicos_Borrar @TecnicoID INT AS BEGIN
    DELETE FROM Tecnicos WHERE TecnicoID=@TecnicoID;
END
GO

-- ===================== PROCEDIMIENTO: LOGIN =====================
CREATE PROCEDURE sp_Admin_Login @Usuario VARCHAR(50), @Clave VARCHAR(100) AS BEGIN
    SELECT COUNT(*) FROM Administradores
    WHERE Usuario=@Usuario AND ClaveHash=HASHBYTES('SHA2_256', @Clave);
END
GO

-- ===================== DATOS DE PRUEBA =====================
INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono) VALUES
('Ana Pérez','ana@correo.com','8888-1111'),('Luis Mora','luis@correo.com','8888-2222');
INSERT INTO Equipos (TipoEquipo, Modelo, UsuarioID) VALUES ('Laptop','Dell Inspiron 15',1),('Impresora','HP LaserJet',2);
INSERT INTO Tecnicos (Nombre, Especialidad) VALUES ('Carlos Rojas','Hardware'),('María Solís','Software');
GO

-- ===================== VERIFICACION =====================
EXEC sp_Usuarios_Listar;
EXEC sp_Equipos_Listar;
EXEC sp_Tecnicos_Listar;
EXEC sp_Admin_Login 'admin', 'admin123';   -- debe devolver 1
GO
