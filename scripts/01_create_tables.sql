-- =============================================
-- 1. CREACIÓN DE ESQUEMAS
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'sec') EXEC('CREATE SCHEMA sec'); -- Seguridad
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'bus') EXEC('CREATE SCHEMA bus'); -- Negocio
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'rpt') EXEC('CREATE SCHEMA rpt'); -- Reportes
GO

-- =============================================
-- 2. TABLAS DEL ESQUEMA [sec]
-- =============================================

-- Tabla de Roles
CREATE TABLE sec.rol_roles (
    rol_codigo INT PRIMARY KEY IDENTITY(1,1),
    rol_nombre NVARCHAR(20) NOT NULL UNIQUE
);

-- Tabla de Usuarios
CREATE TABLE sec.usr_usuarios (
    usr_codigo INT PRIMARY KEY IDENTITY(1,1),
    usr_email NVARCHAR(100) NOT NULL UNIQUE,
    usr_passwordhash NVARCHAR(MAX) NOT NULL,
    usr_codrol INT NOT NULL,
    CONSTRAINT FK_usr_rol FOREIGN KEY (usr_codrol) REFERENCES sec.rol_roles(rol_codigo)
);
GO

-- =============================================
-- 3. TABLAS DEL ESQUEMA [bus]
-- =============================================

-- Tabla de Tipos de Propiedad
CREATE TABLE bus.tip_tipos (
    tip_codigo INT PRIMARY KEY IDENTITY(1,1),
    tip_nombre NVARCHAR(50) NOT NULL UNIQUE -- Ej: Casa, Apartamento
);

-- Tabla de Agentes
CREATE TABLE bus.agt_agentes (
    agt_codigo INT PRIMARY KEY IDENTITY(1,1),
    agt_nombre NVARCHAR(100) NOT NULL,
    agt_email NVARCHAR(100) NOT NULL UNIQUE,
    agt_activo BIT NOT NULL DEFAULT 1, -- Requisito: Agente debe estar activo [cite: 66]
    agt_fechacreacion DATETIME DEFAULT GETDATE()
);

-- Tabla de Propiedades
CREATE TABLE bus.pro_propiedades (
    pro_codigo INT PRIMARY KEY IDENTITY(1,1),
    pro_titulo NVARCHAR(150) NOT NULL,
    pro_codtip INT NOT NULL, -- Relación con tipos
    pro_preciobase DECIMAL(18,2) NOT NULL,
    pro_area DECIMAL(18,2) NOT NULL,
    pro_codagt INT NOT NULL, -- Relación con agentes
    pro_fechacreacion DATETIME DEFAULT GETDATE(),
    
    -- Restricciones de la prueba técnica
    CONSTRAINT CK_pro_precio CHECK (pro_preciobase <= 500000), -- Máximo $500,000 [cite: 63]
    CONSTRAINT CK_pro_area CHECK (pro_area >= 20 AND pro_area <= 10000), -- Área 20m2 a 10,000m2 [cite: 64]
    CONSTRAINT UQ_pro_tit_tip UNIQUE (pro_titulo, pro_codtip), -- Título + Tipo único [cite: 65]
    CONSTRAINT FK_pro_tip FOREIGN KEY (pro_codtip) REFERENCES bus.tip_tipos(tip_codigo),
    CONSTRAINT FK_pro_agt FOREIGN KEY (pro_codagt) REFERENCES bus.agt_agentes(agt_codigo)
);
GO