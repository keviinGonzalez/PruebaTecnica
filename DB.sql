CREATE DATABASE PruebaTecnica

GO 

USE PruebaTecnica

CREATE TABLE pacientes(
id int identity primary key,
tipo_doc int not null,
numero_doc varchar(20) not null,
nombre varchar(100) not null,
fecha_nac Datetime not null,
correo varchar(100) not null,
genero int not null,
direccion varchar(100) not null,
celular varchar(15),
activo bit)

GO

CREATE TABLE tipo_documentos(
id int identity primary key,
descripcion varchar(50) not null)

GO

CREATE UNIQUE INDEX ux_personas_tipo_numero_doc
ON pacientes (tipo_doc, numero_doc);

GO

ALTER PROCEDURE obtener_pacientes
AS
BEGIN
	select a.id,
		a.tipo_doc,
		b.descripcion,
		a.tipo_doc,
		a.numero_doc, 
		a.nombre,
		a.fecha_nac,
		a.correo,
		a.genero,
		a.direccion,
		a.celular,
		a.activo
	from pacientes a
		inner join tipo_documentos b on a.tipo_doc = b.id 
END

GO

CREATE PROCEDURE obtener_pacientes_id
@ID INT
AS
BEGIN
	select a.id,
		a.tipo_doc,
		b.descripcion,
		a.tipo_doc,
		a.numero_doc, 
		a.nombre,
		a.fecha_nac,
		a.correo,
		a.genero,
		a.direccion,
		a.celular,
		a.activo
	from pacientes a
		inner join tipo_documentos b on a.tipo_doc = numero_doc 
	where a.id=@ID
END

GO

CREATE PROCEDURE guardar_pacientes
	@TIPODOC INT,
	@NUMERODOC VARCHAR(20),
	@NOMBRE VARCHAR(100),
	@FECHANAC DATETIME,
	@CORREO VARCHAR(100),
	@GENERO INT,
	@DIRECCION VARCHAR(100),
	@CELULAR VARCHAR(15),
	@ACTIVO BIT
AS
BEGIN

	INSERT pacientes (
		tipo_doc,
		numero_doc,
		nombre,
		fecha_nac,
		correo,
		genero,
		direccion,
		celular,
		activo)
	VALUES (
	@TIPODOC,
	@NUMERODOC,
	@NOMBRE,
	@FECHANAC,
	@CORREO,
	@GENERO,
	@DIRECCION,
	@CELULAR,
	@ACTIVO	)
END

GO

ALTER PROCEDURE actualizar_pacientes
	@ID INT,
	@TIPODOC INT,
	@NUMERODOC VARCHAR(20),
	@NOMBRE VARCHAR(100),
	@FECHANAC DATETIME,
	@CORREO VARCHAR(100),
	@GENERO INT,
	@DIRECCION VARCHAR(100),
	@CELULAR VARCHAR(15),
	@ACTIVO BIT

AS
BEGIN
	UPDATE pacientes
		SET tipo_doc = @TIPODOC,
		numero_doc = @NUMERODOC,
		nombre = @NOMBRE,
		fecha_nac = @FECHANAC,
		correo = @CORREO,
		genero = @GENERO,
		direccion = @DIRECCION,
		celular = @CELULAR,
		activo = @ACTIVO
	WHERE id = @ID

	SELECT @@ROWCOUNT;
END

GO

CREATE PROCEDURE eliminar_paciente
	@ID INT
AS
BEGIN
	delete pacientes where id=@ID
END


INSERT INTO dbo.pacientes (
    tipo_doc,
    numero_doc,
    nombre,
    fecha_nac,
    correo,
    genero,
    direccion,
    celular,
    activo
)
VALUES
    (1, '1037654321', 'Camila Andrea Gómez',    '1995-04-12', 'camila.gomez@ejemplo.com',    2, 'Cra 45 # 52-18, Bello',     '3004567890', 1),
    (1, '71892345',   'Carlos Alberto Restrepo','1982-11-03', 'carlos.restrepo@ejemplo.com', 1, 'Calle 50 # 48-20, Medellín','3112345678', 1),
    (2, '1152468135', 'Sofía Martínez López',   '2012-08-25', 'sofia.martinez@ejemplo.com',  2, 'Av 38 # 55-10, Bello',      NULL,         1),
    (3, '900123456',  'Mateo Rodríguez Silva',  '1990-01-19', 'mateo.rodriguez@ejemplo.com', 1, 'Cra 52 # 44-09, Envigado',  '3156789012', 1),
    (1, '43987654',   'Laura Valentina Pérez',  '1988-06-30', 'laura.perez@ejemplo.com',     2, 'Calle 46 # 49-15, Bello',   '3017654321', 0);


INSERT INTO dbo.tipo_documentos (descripcion)
VALUES
    ('Cédula de Ciudadanía'),
    ('Tarjeta de Identidad'),
    ('Cédula de Extranjería'),
    ('Registro Civil'),
    ('Pasaporte'),
    ('Permiso por Protección Temporal (PPT)');


	exec obtener_pacientes