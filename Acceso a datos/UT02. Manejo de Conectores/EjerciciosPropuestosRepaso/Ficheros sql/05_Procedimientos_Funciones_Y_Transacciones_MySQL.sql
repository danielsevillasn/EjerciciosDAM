-- ============================================================================
-- 05_Procedimientos_Funciones_Y_Transacciones_MySQL.sql
-- Procedimientos almacenados (para CallableStatement) y Transacciones en MySQL.
-- ============================================================================

USE emp_dept;

-- ----------------------------------------------------------------------------
-- 1. PROCEDIMIENTOS ALMACENADOS EN MYSQL
--    Cambiamos temporalmente el delimitador ';' a '//' para que MySQL no
--    corte la definición del procedimiento en cada ';' interno.
-- ----------------------------------------------------------------------------

DROP PROCEDURE IF EXISTS insertar_departamento;
DELIMITER //
CREATE PROCEDURE insertar_departamento (
    IN p_dept_no TINYINT(2),
    IN p_dnombre VARCHAR(15),
    IN p_loc     VARCHAR(15)
)
BEGIN
    INSERT INTO departamentos (dept_no, dnombre, loc)
    VALUES (p_dept_no, p_dnombre, p_loc);
END //
DELIMITER ;

-- Llamada desde SQL:
-- CALL insertar_departamento(60, 'LOGISTICA', 'ALBACETE');
-- Llamada desde JDBC (CallableStatement):
-- CallableStatement cst = con.prepareCall("{call insertar_departamento(?, ?, ?)}");


-- Procedimiento con parámetro de ENTRADA (IN) y de SALIDA (OUT)
DROP PROCEDURE IF EXISTS contar_empleados_dept;
DELIMITER //
CREATE PROCEDURE contar_empleados_dept (
    IN  p_dept_no INT,
    OUT p_total   INT
)
BEGIN
    SELECT COUNT(*) INTO p_total
    FROM empleados
    WHERE dept_no = p_dept_no;
END //
DELIMITER ;

-- Llamada desde SQL con variable de sesión @total:
CALL contar_empleados_dept(10, @total);
SELECT @total AS empleados_dept_10;

-- En JDBC, los parámetros OUT se registran antes de execute() con:
-- cst.registerOutParameter(2, java.sql.Types.INTEGER);
-- cst.execute();
-- int total = cst.getInt(2);


-- ----------------------------------------------------------------------------
-- 2. FUNCIONES ALMACENADAS EN MYSQL (siempre devuelven un valor con RETURN)
-- ----------------------------------------------------------------------------
DROP FUNCTION IF EXISTS salario_anual;
DELIMITER //
CREATE FUNCTION salario_anual(p_salario FLOAT(6,2))
RETURNS FLOAT(8,2)
DETERMINISTIC
BEGIN
    RETURN p_salario * 14;
END //
DELIMITER ;

-- Uso dentro de un SELECT:
SELECT apellido, salario, salario_anual(salario) AS anual FROM empleados;


-- ----------------------------------------------------------------------------
-- 3. TRANSACCIONES EN MYSQL (requiere tablas InnoDB)
--    Permite agrupar varias operaciones como una unidad atómica (todo o nada).
-- ----------------------------------------------------------------------------

-- Iniciar transacción manualmente (equivale en JDBC a con.setAutoCommit(false))
START TRANSACTION;

INSERT INTO departamentos VALUES (90, 'TEMPORAL', 'GRANADA');
SAVEPOINT punto_control; -- Marca intermedia a la que podemos volver

UPDATE departamentos SET loc = 'CORDOBA' WHERE dept_no = 90;

-- Si algo falla, deshacemos hasta el savepoint o toda la transacción:
-- ROLLBACK TO SAVEPOINT punto_control;
-- ROLLBACK;

-- Si todo es correcto, confirmamos los cambios de forma permanente (con.commit() en JDBC):
DELETE FROM departamentos WHERE dept_no = 90; -- Limpieza de prueba
COMMIT;
