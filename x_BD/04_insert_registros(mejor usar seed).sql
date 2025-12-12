INSERT INTO books (title, author, isbn, stock, createdat) VALUES
('Clean Code', 'Robert C. Martin', '9780132350884', 10, NOW()),
('Design Patterns: Object-Oriented Software', 'Erich Gamma', '9780201633610', 5, NOW()),
('Effective Java', 'Joshua Bloch', '9780134685991', 8, NOW()),
('Refactoring: Improving the Design of Code', 'Martin Fowler', '9780201485677', 6, NOW()),
('The Pragmatic Programmer', 'Andrew Hunt', '9780201616224', 12, NOW());


INSERT INTO loans (bookid, studentname, loandate, returndate, status, createdat) VALUES
(1, 'Carlos Pérez', '2026-01-05 10:00:00', '2026-01-12 10:00:00', 'returned', '2026-01-05 10:00:00'),
(2, 'María López', '2026-01-15 14:30:00', '2026-01-25 14:30:00', 'pending', '2026-01-15 14:30:00'),
(3, 'José Ramírez', '2026-01-20 09:15:00', '2026-01-27 09:15:00', 'returned', '2026-01-20 09:15:00'),
(4, 'Ana Torres', '2026-02-02 16:45:00', '2026-02-12 16:45:00', 'pending', '2026-02-02 16:45:00'),
(5, 'Luis Fernández', '2026-02-10 11:20:00', '2026-02-20 11:20:00', 'pending', '2026-02-10 11:20:00');

