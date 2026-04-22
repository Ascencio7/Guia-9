-- 1. Crear la base de datos
CREATE DATABASE EmpresaDB;
GO

USE EmpresaDB;
GO

-- 2. Crear la tabla Empleados
CREATE TABLE Empleados (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Departamento NVARCHAR(50) NOT NULL,
    Salario DECIMAL(18,2) NOT NULL
);
GO

-- 3. Insertar 30 datos de ejemplo
INSERT INTO Empleados (Nombre, Departamento, Salario) VALUES
('Ana García', 'TI', 1500.00), ('Carlos López', 'Recursos Humanos', 1200.00),
('María Rodríguez', 'Contabilidad', 1350.00), ('Juan Pérez', 'TI', 1600.00),
('Luis Martínez', 'Ventas', 1100.00), ('Laura Gómez', 'Marketing', 1250.00),
('Jorge Sánchez', 'TI', 1550.00), ('Sofía Díaz', 'Ventas', 1150.00),
('Diego Torres', 'Contabilidad', 1400.00), ('Carmen Ruiz', 'Recursos Humanos', 1200.00),
('Pedro Flores', 'TI', 1450.00), ('Elena Ramírez', 'Marketing', 1300.00),
('Miguel Cruz', 'Ventas', 1050.00), ('Lucía Morales', 'Contabilidad', 1350.00),
('Raúl Ortiz', 'TI', 1700.00), ('Valeria Gutiérrez', 'Ventas', 1100.00),
('Andrés Chávez', 'Marketing', 1250.00), ('Camila Ramos', 'Recursos Humanos', 1250.00),
('Fernando Herrera', 'TI', 1600.00), ('Daniela Medina', 'Contabilidad', 1450.00),
('Pablo Castro', 'Ventas', 1200.00), ('Natalia Vargas', 'Marketing', 1350.00),
('Hugo Guzmán', 'TI', 1500.00), ('Isabella Rojas', 'Recursos Humanos', 1300.00),
('Martín Mendoza', 'Contabilidad', 1400.00), ('Juliana Ríos', 'Ventas', 1150.00),
('Ricardo Silva', 'TI', 1550.00), ('Gabriela Aguilar', 'Marketing', 1400.00),
('Simón Paredes', 'Ventas', 1100.00), ('Valentina Salazar', 'Contabilidad', 1500.00);
GO
