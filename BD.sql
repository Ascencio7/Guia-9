-- 1. Crear la base de datos (Opcional, si ya la tienes creada, omite estas dos líneas)
CREATE DATABASE GSMS_DB;
GO
USE GSMS_DB;
GO

-- =========================================
-- MÓDULO DE USUARIOS Y SEGURIDAD
-- =========================================

CREATE TABLE Usuarios (
    UsuarioID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    FechaRegistro DATETIME DEFAULT GETDATE(),
    Activo BIT DEFAULT 1 -- 1 = Activo, 0 = Suspendido/Eliminado
);
GO

INSERT INTO Usuarios (Username, Email, PasswordHash)
VALUES
('ascencio39', 'ascencio34@gmail.com', 'vladi2627'),
('omar19', 'omar31manito@gmail.com', 'omarnajarro12'),
('carlos19', 'carlosmar77@gmail.com', 'martinez66'),
('chepe10', 'dani19@gmail.com', 'danirivas31'),
('ruth21', 'ruthvaque11@gmail.com', 'ruthvaque124');


SELECT * FROM Usuarios

-- =========================================
-- MÓDULO DE CATÁLOGO
-- =========================================

CREATE TABLE Categorias (
    CategoriaID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE Juegos (
    JuegoID INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(MAX),
    Precio DECIMAL(10,2) NOT NULL,
    Desarrollador NVARCHAR(100),
    FechaLanzamiento DATE,
    PortadaURL NVARCHAR(255)
);
GO

-- Tabla intermedia para la relación Muchos a Muchos (Juegos y Categorías)
CREATE TABLE Juegos_Categorias (
    JuegoID INT,
    CategoriaID INT,
    PRIMARY KEY (JuegoID, CategoriaID),
    FOREIGN KEY (JuegoID) REFERENCES Juegos(JuegoID) ON DELETE CASCADE,
    FOREIGN KEY (CategoriaID) REFERENCES Categorias(CategoriaID) ON DELETE CASCADE
);
GO

-- =========================================
-- MÓDULO DE TRANSACCIONES Y BIBLIOTECA
-- =========================================

CREATE TABLE Ventas (
    VentaID INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioID INT NOT NULL,
    FechaTransaccion DATETIME DEFAULT GETDATE(),
    TotalPagado DECIMAL(10,2) NOT NULL,
    MetodoPago NVARCHAR(50),
    FOREIGN KEY (UsuarioID) REFERENCES Usuarios(UsuarioID)
);
GO

CREATE TABLE Detalle_Ventas (
    DetalleID INT IDENTITY(1,1) PRIMARY KEY,
    VentaID INT NOT NULL,
    JuegoID INT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (VentaID) REFERENCES Ventas(VentaID) ON DELETE CASCADE,
    FOREIGN KEY (JuegoID) REFERENCES Juegos(JuegoID)
);
GO

-- Inventario digital permanente del jugador
CREATE TABLE Biblioteca (
    UsuarioID INT,
    JuegoID INT,
    FechaAdquisicion DATETIME DEFAULT GETDATE(),
    HorasJugadas INT DEFAULT 0,
    PRIMARY KEY (UsuarioID, JuegoID),
    FOREIGN KEY (UsuarioID) REFERENCES Usuarios(UsuarioID),
    FOREIGN KEY (JuegoID) REFERENCES Juegos(JuegoID)
);
GO