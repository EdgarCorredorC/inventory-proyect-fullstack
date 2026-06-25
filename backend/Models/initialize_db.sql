-- =========================================================================
-- 1. SECCIÓN DDL (CREACIÓN DE ESTRUCTURAS Y LLAVES FORÁNEAS)
-- =========================================================================

-- Tabla de Roles (Indispensable para el control de acceso RBAC)
CREATE TABLE IF NOT EXISTS tbRol (
    idRol SERIAL PRIMARY KEY,
    rolName VARCHAR(30) NOT NULL UNIQUE
);

-- Tabla de Usuarios (Se crea antes que productos para poder usarla como clave foránea de auditoría)
CREATE TABLE IF NOT EXISTS tbUsers (
    idUser SERIAL PRIMARY KEY,
    userName VARCHAR(50) NOT NULL UNIQUE,
    passwordHash TEXT NOT NULL,
    roleId INT NOT NULL,
    isActive BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT fkUsersRol FOREIGN KEY (roleId) REFERENCES tbRol(idRol) ON DELETE RESTRICT
);

-- Tabla de Historial de Cambios de Roles (Requerimiento para el Super Admin)
CREATE TABLE IF NOT EXISTS tbuserschanges (
    idchange SERIAL PRIMARY KEY,
    changeduserid INT NOT NULL,
    adminuserid INT NOT NULL,
    previousroleid INT NOT NULL,
    newroleid INT NOT NULL,
    changedate TIMESTAMP WITHOUT TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_changed_user FOREIGN KEY (changeduserid) REFERENCES tbUsers(idUser),
    CONSTRAINT fk_admin_user FOREIGN KEY (adminuserid) REFERENCES tbUsers(idUser)
);

-- Tabla de Productos (Incluye de forma nativa las nuevas columnas solicitadas)
CREATE TABLE IF NOT EXISTS tbProducts (
    idProduct SERIAL PRIMARY KEY,
    nameProduct VARCHAR(100) NOT NULL,
    stockProduct INTEGER NOT NULL CHECK (stockProduct >= 0),
    isActive BOOLEAN NOT NULL DEFAULT TRUE, -- Nueva columna nativa sin ALTER TABLE
    lastModifiedUserId INT NOT NULL,        -- Nueva columna nativa de auditoría técnica
    CONSTRAINT fk_products_lastmodifiedby FOREIGN KEY (lastModifiedUserId) REFERENCES tbUsers(idUser) ON DELETE RESTRICT
);

-- Tabla de Catálogo de Tipos de Movimiento (Kárdex)
CREATE TABLE IF NOT EXISTS tbMovementsType (
    idMovementsType INTEGER PRIMARY KEY,
    movementType VARCHAR(5) NOT NULL -- Entry / Exit
);

-- Tabla Transaccional de Movimientos de Inventario
CREATE TABLE IF NOT EXISTS tbProductsMovements (
    idProductsMovements SERIAL PRIMARY KEY,
    productId INTEGER NOT NULL,
    movementsTypeId INTEGER NOT NULL,
    quantity INTEGER NOT NULL CHECK (quantity >= 0),
    movementDate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fkProducts FOREIGN KEY (productId) REFERENCES tbProducts(idProduct) ON DELETE CASCADE,
    CONSTRAINT fkMovementsType FOREIGN KEY (movementsTypeId) REFERENCES tbMovementsType(idMovementsType) ON DELETE CASCADE
);

-- =========================================================================
-- 2. SECCIÓN DML (POBLADO SEGURO DE DATOS BASE Y TRANSACCIONES)
-- =========================================================================
BEGIN;

-- A. Poblar Catálogo de Roles (Evita duplicados usando tablas temporales)
CREATE TEMP TABLE IF NOT EXISTS tbtmpRol(
    rolName VARCHAR(100) NOT NULL   
) ON COMMIT DROP;

TRUNCATE TABLE tbtmpRol;
INSERT INTO tbtmpRol (rolName) VALUES ('User'), ('Admin'), ('Super Admin');

INSERT INTO tbRol (rolName)
SELECT B.rolName FROM tbtmpRol B
LEFT JOIN tbRol A ON A.rolName = B.rolName
WHERE A.rolName IS NULL;

-- B. Poblar Usuario Administrador Inicial (Indispensable: Genera el ID 1 para la auditoría de productos)
INSERT INTO tbUsers (idUser, userName, passwordHash, roleId, isActive) VALUES
(1, 'Admin', '$2a$11$9YIebYfNfL06A3mIovnLDe2qUv39MvYn8K2DkCgU8rG3F1B2N3m4.', 3, true) -- pass: 1234
ON CONFLICT (idUser) DO UPDATE SET isActive = EXCLUDED.isActive;

-- Ajustar la secuencia del SERIAL de usuarios para evitar colisiones en próximos registros
SELECT setval('tbusers_iduser_seq', COALESCE((SELECT MAX(idUser) FROM tbUsers), 1));

-- C. Poblar Productos Base (Se asigna por defecto el estado activo y modificados por el usuario ID 1)
CREATE TEMP TABLE IF NOT EXISTS tbtmpBaseProducts(
    nameProduct VARCHAR(100) NOT NULL,
    stockProduct INTEGER NOT NULL
) ON COMMIT DROP;

TRUNCATE TABLE tbtmpBaseProducts;
INSERT INTO tbtmpBaseProducts (nameProduct, stockProduct) VALUES
('Dron', 14),
('Terminal portátil de radiofrecuencia', 10),
('Montacargas', 1),
('Furgón', 0),
('Pistola de calor', 4);

INSERT INTO tbProducts (nameProduct, stockProduct, isActive, lastModifiedUserId)
SELECT B.nameProduct, B.stockProduct, TRUE, 1 -- Fuerza los valores por defecto requeridos en la migración
FROM tbtmpBaseProducts B
LEFT JOIN tbProducts A ON A.nameProduct = B.nameProduct
WHERE A.nameProduct IS NULL;

-- D. Poblar Catálogo de Tipos de Movimiento
DELETE FROM tbMovementsType WHERE idMovementsType NOT IN (1,2);

INSERT INTO tbMovementsType (idMovementsType, movementType) VALUES
(1, 'Entry'),
(2, 'Exit')
ON CONFLICT (idMovementsType) 
DO UPDATE SET movementType = EXCLUDED.movementType;

COMMIT;
