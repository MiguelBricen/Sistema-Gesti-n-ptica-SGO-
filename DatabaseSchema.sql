CREATE DATABASE SGO_DB;
GO

USE SGO_DB;
GO

-- Tabla de Usuarios
CREATE TABLE Usuarios (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Usuario NVARCHAR(50) UNIQUE NOT NULL,
    Contrasena NVARCHAR(100) NOT NULL,
    Rol NVARCHAR(50) DEFAULT 'Admin',
    FechaCreacion DATETIME DEFAULT GETDATE()
);

-- Insertar usuario por defecto (admin / admin)
INSERT INTO Usuarios (Usuario, Contrasena, Rol) VALUES ('admin', 'admin', 'Administrador');
GO

-- Tabla de Clientes
CREATE TABLE Clientes (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20) NULL,
    Direccion NVARCHAR(200) NULL,
    DNI NVARCHAR(20) UNIQUE NULL,
    Frecuencia INT DEFAULT 0, -- Para el reporte de clientes frecuentes
    FechaRegistro DATETIME DEFAULT GETDATE()
);
GO

-- Tabla de Productos
CREATE TABLE Productos (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Codigo NVARCHAR(50) UNIQUE NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL DEFAULT 0,
    Categoria NVARCHAR(50) NULL
);
GO

-- Tabla de Ventas
CREATE TABLE Ventas (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    ClienteID INT NULL,  -- Puede ser nulo si es cliente ocasional
    Fecha DATETIME DEFAULT GETDATE(),
    Total DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_Ventas_Clientes FOREIGN KEY (ClienteID) REFERENCES Clientes(ID) ON DELETE SET NULL
);
GO

-- Tabla de Detalles de Venta
CREATE TABLE DetalleVentas (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    VentaID INT NOT NULL,
    ProductoID INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    SubTotal DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_DetalleVentas_Ventas FOREIGN KEY (VentaID) REFERENCES Ventas(ID) ON DELETE CASCADE,
    CONSTRAINT FK_DetalleVentas_Productos FOREIGN KEY (ProductoID) REFERENCES Productos(ID)
);
GO
