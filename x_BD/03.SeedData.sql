-- Datos de prueba para el sistema de biblioteca

-- Insertar libros
INSERT INTO Books (Title, Author, ISBN, PublishedDate, TotalCopies, AvailableCopies, Description, Publisher, IsActive) VALUES
('Clean Code', 'Robert C. Martin', '9780132350884', '2008-08-01', 5, 3, 'A Handbook of Agile Software Craftsmanship', 'Prentice Hall', 1),
('Design Patterns', 'Erich Gamma', '9780201633610', '1994-10-21', 4, 4, 'Elements of Reusable Object-Oriented Software', 'Addison-Wesley', 1),
('The Pragmatic Programmer', 'Andrew Hunt', '9780201616224', '1999-10-30', 6, 5, 'From Journeyman to Master', 'Addison-Wesley', 1),
('Refactoring', 'Martin Fowler', '9780201485677', '1999-07-08', 3, 2, 'Improving the Design of Existing Code', 'Addison-Wesley', 1),
('Introduction to Algorithms', 'Thomas H. Cormen', '9780262033848', '2009-07-31', 5, 5, 'Third Edition', 'MIT Press', 1);

-- Insertar préstamos activos
INSERT INTO Loans (BookId, BorrowerName, BorrowerEmail, BorrowerPhone, LoanDate, DueDate, ReturnDate, Status) VALUES
(1, 'Juan Pérez', 'juan.perez@example.com', '999888777', '2025-01-05', '2025-01-19', NULL, 0),
(1, 'María García', 'maria.garcia@example.com', '999777666', '2025-01-10', '2025-01-24', NULL, 0),
(3, 'Carlos López', 'carlos.lopez@example.com', '999666555', '2025-01-15', '2025-01-29', NULL, 0);

-- Insertar préstamos devueltos
INSERT INTO Loans (BookId, BorrowerName, BorrowerEmail, BorrowerPhone, LoanDate, DueDate, ReturnDate, Status) VALUES
(4, 'Ana Martínez', 'ana.martinez@example.com', '999555444', '2024-12-01', '2024-12-15', '2024-12-14', 1),
(2, 'Pedro Sánchez', 'pedro.sanchez@example.com', '999444333', '2024-12-10', '2024-12-24', '2024-12-23', 1);
