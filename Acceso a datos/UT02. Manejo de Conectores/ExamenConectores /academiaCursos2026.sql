DROP DATABASE IF EXISTS academia2026;
CREATE DATABASE academia2026 CHARACTER SET utf8mb4;
USE academia2026;

CREATE TABLE alumnos (
  idAlumno INT AUTO_INCREMENT PRIMARY KEY,
  nombre   VARCHAR(60) NOT NULL,
  email    VARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE cursos (
  idCurso     INT AUTO_INCREMENT PRIMARY KEY,
  nombreCurso VARCHAR(60) NOT NULL,
  precio      INT NOT NULL,
  plazas      INT NOT NULL CHECK (plazas >= 0)
);

CREATE TABLE matriculas (
  idMatricula    INT AUTO_INCREMENT PRIMARY KEY,
  idAlumno       INT NOT NULL,
  fechaMatricula DATE NOT NULL,
  total          INT NOT NULL,
  FOREIGN KEY (idAlumno) REFERENCES alumnos(idAlumno)
);

CREATE TABLE lineas_matricula (
  idMatricula INT NOT NULL,
  idCurso     INT NOT NULL,
  precio      INT NOT NULL,
  PRIMARY KEY (idMatricula, idCurso),
  FOREIGN KEY (idMatricula) REFERENCES matriculas(idMatricula),
  FOREIGN KEY (idCurso)     REFERENCES cursos(idCurso)
);

INSERT INTO alumnos (nombre, email) VALUES
 ('Lucía Pérez','lucia@mail.com'), 
 ('Marcos Gil','marcos@mail.com'),
 ('Sara Ruiz','sara@mail.com'),    
 ('Iván Soto','ivan@mail.com');

INSERT INTO cursos (nombreCurso, precio, plazas) VALUES
 ('Java avanzado',350,10), 
 ('Python para datos',280,14),
 ('SQL y MySQL',190,19),   
 ('Docker basico',150,11),
 ('Git y GitHub',90,24),   
 ('Ciberseguridad',420,0);
 
INSERT INTO matriculas (idMatricula, idAlumno, fechaMatricula, total) VALUES
 (1, 1, '2026-12-10', 280),
 (2, 2, '2026-12-10', 430);
 
INSERT INTO lineas_matricula (idMatricula, idCurso, precio) VALUES
 (1, 3, 190),
 (1, 5, 90),
 (2, 2, 280),
 (2, 4, 150);