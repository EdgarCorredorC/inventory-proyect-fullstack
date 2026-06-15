CREATE TABLE IF NOT EXISTS tbProducts (
    idProduct SERIAL PRIMARY KEY,
    nameProduct VARCHAR(100) NOT NULL,
    stockProduct INTEGER NOT NULL CHECK (stockProduct >= 0)
);

CREATE TABLE IF NOT EXISTS tbMovementsType (
    idMovementsType INTEGER PRIMARY KEY,
    movementType VARCHAR(5) NOT NULL
);

CREATE TABLE IF NOT EXISTS tbProductsMovements (
    idProductsMovements SERIAL PRIMARY KEY,
    productId INTEGER NOT NULL,
    movementsTypeId INTEGER NOT NULL,
    quantity INTEGER NOT NULL CHECK (quantity >= 0),
    movementDate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fkProducts FOREIGN KEY (productId) REFERENCES tbProducts(idProduct) ON DELETE CASCADE,
    CONSTRAINT fkMovementsType FOREIGN KEY (movementsTypeId) REFERENCES tbMovementsType(idMovementsType) ON DELETE CASCADE
);

BEGIN;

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

INSERT INTO tbProducts (nameProduct, stockProduct)
SELECT B.nameProduct, B.stockProduct
FROM tbProducts A
RIGHT JOIN tbtmpBaseProducts B ON A.nameProduct = B.nameProduct
WHERE A.nameProduct IS NULL;

DELETE FROM tbMovementsType WHERE idMovementsType NOT IN (1, 2);

INSERT INTO tbMovementsType (idMovementsType, movementType) VALUES
(1, 'Entry'),
(2, 'Exit')
ON CONFLICT (idMovementsType) 
DO UPDATE SET movementType = EXCLUDED.movementType;

COMMIT;
