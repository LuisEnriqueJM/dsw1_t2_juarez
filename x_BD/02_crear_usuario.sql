

-- 1. Crear un usuario=luis + password=password
CREATE USER 'luis_libreria'@'localhost' IDENTIFIED BY 'password_libreria';
-- 2. Asignar privilegios
GRANT ALL PRIVILEGES ON library_examen.* TO 'luis_libreria'@'localhost';
-- 3. Aplicar los cambios
FLUSH PRIVILEGES;


-- 4. Consultar usuario creado
SELECT * FROM mysql.user

-- 5. Eliminar usuario creado
-- DROP USER 'luis_libreria'@'localhost';

-- 6. Verificar los privilegios
-- SHOW GRANTS FOR 'luis_libreria'@'localhost';

