-- Crear base de datos
create database if not exists library_examen character set utf8mb4 collate utf8mb4_spanish_ci;

-- Usar la base de datos
use library_examen;





-- ============================================
-- tabla: books
-- ============================================
create table books (
    id int auto_increment primary key,
    title varchar(200) not null,
    author varchar(150) not null,
    isbn varchar(20) not null unique,
    stock int not null default 0,
    createdat datetime not null default current_timestamp
);


-- ============================================
-- tabla: loans
-- ============================================
create table loans (
    id int auto_increment primary key,
    bookid int not null,
    studentname varchar(150) not null,
    loandate datetime not null default current_timestamp,
    returndate datetime null,
    status varchar(20) not null,
    createdat datetime not null default current_timestamp,
    foreign key (bookid) references books(id)
);
