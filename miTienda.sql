create database mitienda;
go 
use mitienda;
go
create table categorias(
codcat int primary key,
nombrecat varchar(30),
descripcion varchar(100)
);
go
create table productos(
productId int primary key,
nombre varchar(50),
precio float,
existencia int,
codcat int
);
go
alter table productos add foreign key(codcat) references categorias(codcat);
