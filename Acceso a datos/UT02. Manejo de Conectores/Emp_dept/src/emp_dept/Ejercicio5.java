package emp_dept;

import java.sql.Connection;
import java.sql.DatabaseMetaData;
import java.sql.DriverManager;
import java.sql.ResultSet;
import java.sql.SQLException;

/**
 * Ejercicio 5: Mostrar el nombre de la clave primaria de la tabla departamentos en MySQL.
 */
public class Ejercicio5 {

    public static void main(String[] args) {
        try (Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", "")) {
            DatabaseMetaData dbmd = conexion.getMetaData();
            String catalogo = conexion.getCatalog();

            System.out.println("CLAVE PRIMARIA TABLA DEPARTAMENTOS:");
            System.out.println("===================================");
            try (ResultSet pk = dbmd.getPrimaryKeys(catalogo, null, "departamentos")) {
                while (pk.next()) {
                    System.out.println("Clave Primaria: " + pk.getString("COLUMN_NAME"));
                }
            }
        } catch (SQLException e) {
            System.err.println("Error SQL: " + e.getMessage());
        }
    }
}
