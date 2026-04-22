-- 1. Crear la base de datos
CREATE DATABASE InventarioDB;
GO

USE InventarioDB;
GO

-- 2. Crear tabla principal (Categorias)
CREATE TABLE Categorias (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL
);
GO

-- 3. Crear tabla secundaria (Productos) con llave foránea
CREATE TABLE Productos (
    IdProducto INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    IdCategoria INT NOT NULL,
    FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria)
);
GO

-- 4. Insertar datos de prueba
INSERT INTO Categorias (Nombre) VALUES ('Electrónica'), ('Ropa'), ('Hogar');
INSERT INTO Productos (Nombre, Precio, IdCategoria) VALUES 
('Laptop HP', 850.00, 1), 
('Camisa Polo', 25.50, 2),
('Microondas', 120.00, 3);
GO
