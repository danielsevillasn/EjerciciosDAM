package emp_dept;

import java.sql.CallableStatement;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.SQLException;

/**
 * REPASO 5 (MySQL): Transacciones (commit/rollback) y Procedimientos Almacenados (CallableStatement).
 *
 * REQUISITO EN MYSQL:
 * 1. Las tablas deben usar motor InnoDB (CREATE TABLE ... ENGINE=InnoDB) para soportar transacciones.
 * 2. Para probar la parte de CallableStatement, crea primero este procedimiento en MySQL (phpMyAdmin):
 *
 *    DELIMITER //
 *    CREATE PROCEDURE subir_salario_dept(IN p_dept INT, IN p_subida DOUBLE)
 *    BEGIN
 *        UPDATE empleados SET salario = salario + p_subida WHERE dept_no = p_dept;
 *    END //
 *    DELIMITER ;
 */
public class Repaso5_TransaccionesYProcedimientosMySQL {

    private static final String URL = "jdbc:mysql://localhost/emp_dept";
    private static final String USER = "root";
    private static final String PASS = "";

    public static void main(String[] args) {
        // 1. Demostración de transacción atómica (todo o nada)
        ejecutarTransaccionEjemplo();

        // 2. Demostración de llamada a procedimiento almacenado en MySQL
        llamarProcedimientoMySQL(10, 50.0);
    }

    private static void ejecutarTransaccionEjemplo() {
        System.out.println("=== 1. TRANSACCIÓN EN MYSQL (commit / rollback) ===");
        Connection conexion = null;
        String sqlInsertDept = "INSERT INTO departamentos (dept_no, dnombre, loc) VALUES (?, ?, ?)";
        String sqlDeleteDept = "DELETE FROM departamentos WHERE dept_no = ?";

        try {
            conexion = DriverManager.getConnection(URL, USER, PASS);

            // Desactivamos autoCommit: a partir de aquí las operaciones NO se guardan hasta hacer commit()
            conexion.setAutoCommit(false);

            try (PreparedStatement psIns = conexion.prepareStatement(sqlInsertDept);
                 PreparedStatement psDel = conexion.prepareStatement(sqlDeleteDept)) {

                // Operación 1: insertar departamento temporal 88
                psIns.setInt(1, 88);
                psIns.setString(2, "TRANSACCION");
                psIns.setString(3, "MURCIA");
                psIns.executeUpdate();
                System.out.println("  Operación 1 ejecutada (pendiente de commit).");

                // Operación 2: borrar el mismo departamento 88 para dejar la BD limpia
                psDel.setInt(1, 88);
                psDel.executeUpdate();
                System.out.println("  Operación 2 ejecutada (pendiente de commit).");

                // Si todo ha ido bien, confirmamos todas las operaciones juntas
                conexion.commit();
                System.out.println("  Transacción confirmada con commit().");
            }
        } catch (SQLException e) {
            System.err.println("  Error en la transacción: " + e.getMessage());
            if (conexion != null) {
                try {
                    // Si algo falla, deshacemos TODAS las operaciones desde el último commit
                    conexion.rollback();
                    System.out.println("  Se ha ejecutado rollback() para mantener la consistencia.");
                } catch (SQLException ex) {
                    System.err.println("  Error al hacer rollback: " + ex.getMessage());
                }
            }
        } finally {
            if (conexion != null) {
                try {
                    // Buena práctica: restaurar autoCommit y cerrar conexión
                    conexion.setAutoCommit(true);
                    conexion.close();
                } catch (SQLException e) {
                    System.err.println("  Error al cerrar conexión: " + e.getMessage());
                }
            }
        }
    }

    private static void llamarProcedimientoMySQL(int deptNo, double subida) {
        System.out.println("\n=== 2. PROCEDIMIENTO ALMACENADO EN MYSQL (CallableStatement) ===");
        // Sintaxis estándar JDBC para llamar a procedimientos: {call nombre(?, ?)}
        String llamada = "{call subir_salario_dept(?, ?)}";

        try (Connection conexion = DriverManager.getConnection(URL, USER, PASS);
             CallableStatement cst = conexion.prepareCall(llamada)) {

            cst.setInt(1, deptNo);
            cst.setDouble(2, subida);

            // execute() devuelve true si el procedimiento devuelve un ResultSet, false si es actualización
            cst.execute();
            System.out.println("  Procedimiento 'subir_salario_dept' ejecutado correctamente.");

        } catch (SQLException e) {
            // Si aún no has creado el procedimiento en MySQL, informará aquí sin romper el programa
            System.err.println("  No se pudo ejecutar el procedimiento (¿está creado en MySQL?): "
                    + e.getMessage());
        }
    }
}
