
CREATE DATABASE RepuestosAutomotricesDB;
GO

USE RepuestosAutomotricesDB;
GO

-- Tabla de categorías
CREATE TABLE Categorias (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(80) NOT NULL UNIQUE,
    Descripcion VARCHAR(200) NULL
);
GO

-- Tabla de repuestos
CREATE TABLE Repuestos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Codigo VARCHAR(20) NOT NULL UNIQUE,
    Nombre VARCHAR(100) NOT NULL,
    IdCategoria INT NOT NULL,
    Marca VARCHAR(80) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL,
    Estado BIT NOT NULL DEFAULT 1,
    Descripcion VARCHAR(250) NULL,

    CONSTRAINT FK_Repuestos_Categorias
        FOREIGN KEY (IdCategoria)
        REFERENCES Categorias(Id),

    CONSTRAINT CK_Repuestos_Precio
        CHECK (Precio > 0),

    CONSTRAINT CK_Repuestos_Stock
        CHECK (Stock >= 0)
);
GO

-- Categorías iniciales
INSERT INTO Categorias (Nombre, Descripcion)
VALUES
('Filtros', 'Filtros de aceite, aire y combustible'),
('Frenos', 'Pastillas y discos de freno'),
('Lubricantes', 'Aceites y lubricantes automotrices'),
('Componentes eléctricos', 'Baterías y componentes eléctricos'),
('Suspensión', 'Amortiguadores y componentes de suspensión');
GO

-- Verificación
SELECT * FROM Categorias;
SELECT * FROM Repuestos;
GO
