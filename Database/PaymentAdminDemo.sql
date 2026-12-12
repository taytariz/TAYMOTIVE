
-- TAYMOTIVE V2
-- Cuenta ficticia para demostracion academica.
-- Ejecutar despues de crear la base de datos.

USE taymotive_v2;

INSERT INTO Users
(
    Name,
    Age,
    Weight,
    Height,
    Username,
    Password,
    Goal,
    Role,
    ActivationCodeHash,
    ActivationCodeExpiration,
    IsActivated,
    IsActive
)
SELECT
    'Administrador de pagos',
    30,
    70,
    1.70,
    'pagos_demo',
    'Pagos123',
    '',
    'PaymentAdmin',
    '',
    NULL,
    TRUE,
    TRUE
WHERE NOT EXISTS
(
    SELECT 1
    FROM Users
    WHERE Username = 'pagos_demo'
);
