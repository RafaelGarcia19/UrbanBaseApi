-- =============================================
-- ROLES
-- =============================================
INSERT INTO sec.rol_roles (rol_nombre) VALUES ('Admin'), ('User');

-- =============================================
-- TIPOS DE PROPIEDAD
-- =============================================
INSERT INTO bus.tip_tipos (tip_nombre)
VALUES ('Casa'), ('Apartamento'), ('Local'), ('Terreno');

-- =============================================
-- AGENTES
-- =============================================
INSERT INTO bus.agt_agentes (agt_nombre, agt_email, agt_activo)
VALUES
    ('Carlos Mendoza',   'carlos.mendoza@demo.com',  1),
    ('Laura Jiménez',    'laura.jimenez@demo.com',   1),
    ('Roberto Salinas',  'roberto.salinas@demo.com', 1),
    ('Andrea Torres',    'andrea.torres@demo.com',   1),
    ('Miguel Ángel Ruiz','miguel.ruiz@demo.com',     1);

-- =============================================
-- USUARIOS DE PRUEBA
-- =============================================
INSERT INTO sec.usr_usuarios (usr_email, usr_passwordhash, usr_codrol)
VALUES
    ('admin@demo.com', '$2a$12$xE5oVq/L37E/1Ma3u.F10uOI4Yo4A9rd81pJ8AjRUbbZyE3W526aS', (SELECT rol_codigo FROM sec.rol_roles WHERE rol_nombre = 'Admin')),
    ('usuario@demo.com',  '$2a$12$EY4uhcJEDj1Y/NIPmW0evuu1pZREGSt98dqcrZPMrLCERW5sCNu9S',  (SELECT rol_codigo FROM sec.rol_roles WHERE rol_nombre = 'User'));

-- =============================================
-- PROPIEDADES DE EJEMPLO
-- =============================================
INSERT INTO bus.pro_propiedades (pro_titulo, pro_codtip, pro_preciobase, pro_area, pro_codagt)
VALUES
    ('Casa Lomas del Sol',      (SELECT tip_codigo FROM bus.tip_tipos WHERE tip_nombre = 'Casa'),        185000.00, 220.00, 1),
    ('Apartamento Centro',      (SELECT tip_codigo FROM bus.tip_tipos WHERE tip_nombre = 'Apartamento'), 95000.00,   80.00, 2),
    ('Local Comercial Plaza',   (SELECT tip_codigo FROM bus.tip_tipos WHERE tip_nombre = 'Local'),       320000.00, 150.00, 3),
    ('Terreno El Bosque',       (SELECT tip_codigo FROM bus.tip_tipos WHERE tip_nombre = 'Terreno'),     75000.00,  500.00, 4),
    ('Casa Colonial Antigua',   (SELECT tip_codigo FROM bus.tip_tipos WHERE tip_nombre = 'Casa'),        450000.00, 380.00, 5),
    ('Apartamento Vista Mar',   (SELECT tip_codigo FROM bus.tip_tipos WHERE tip_nombre = 'Apartamento'), 280000.00, 120.00, 1),
    ('Local Industrial Norte',  (SELECT tip_codigo FROM bus.tip_tipos WHERE tip_nombre = 'Local'),       499000.00, 600.00, 2),
    ('Terreno Residencial Sur', (SELECT tip_codigo FROM bus.tip_tipos WHERE tip_nombre = 'Terreno'),     120000.00, 800.00, 3);