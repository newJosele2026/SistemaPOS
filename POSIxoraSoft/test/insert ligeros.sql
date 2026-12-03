/* =============================================================================
   SCRIPT DML - INSERTAR UNA FILA EN LA TABLA ROL
   Proyecto: POSIxoraSoft
   Motor: Firebird 3.0 / 4.0 / 5.0+ (BOOLEAN nativo)
   -----------------------------------------------------------------------------
   Estructura real de la tabla ROL en data/POS.fdb:
     idRol            INTEGER       -> NOT NULL (sin trigger en la base actual)
     nombre           VARCHAR(50)   -> NOT NULL
     descripcion      VARCHAR(120)  -> opcional
     bActivo          BOOLEAN       -> NOT NULL, DEFAULT TRUE
     dtFechaCreacion  TIMESTAMP     -> NOT NULL (sin default en la base actual)

   NOTA: el DDL incluye el trigger TRG_ROL_BI, pero la base actual no lo tiene
   instalado. Para que el script funcione en ambos casos se envía idRol
   explícitamente con NEXT VALUE FOR GEN_ROL_ID.
   ============================================================================= */

-- -----------------------------------------------------------------------------
-- OPCIÓN 1 (recomendada): INSERT completo, funciona con o sin trigger. prueba valida
-- -----------------------------------------------------------------------------
INSERT INTO ROL (idRol, nombre, descripcion, bActivo, dtFechaCreacion)
VALUES (
    NEXT VALUE FOR GEN_ROL_ID,
    'Administrador',
    'Acceso total al sistema',
    TRUE,
    CURRENT_TIMESTAMP
);

COMMIT;

-- Verificar la fila insertada
SELECT idRol, nombre, descripcion, bActivo, dtFechaCreacion
FROM ROL
WHERE nombre = 'Administrador';

-- -----------------------------------------------------------------------------
-- OPCIÓN 2: solo válida si está instalado el trigger TRG_ROL_BI (DDL completo). prueba invalida
-- -----------------------------------------------------------------------------
INSERT INTO ROL (idRol, nombre, descripcion, bActivo, dtFechaCreacion)
VALUES (
    -1,
    'Administrador invalido',
    'Acceso total al sistema',
    TRUE,
    CURRENT_TIMESTAMP
);

COMMIT;

-- Verificar la fila insertada
SELECT idRol, nombre, descripcion, bActivo, dtFechaCreacion
FROM ROL
WHERE nombre = 'Administrador invalido';

--
COMMIT;
