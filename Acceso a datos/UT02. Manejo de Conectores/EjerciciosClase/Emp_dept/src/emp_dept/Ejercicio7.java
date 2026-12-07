package emp_dept;

import java.sql.Connection;
import java.sql.DatabaseMetaData;
import java.sql.DriverManager;
import java.sql.ResultSet;
import java.sql.SQLException;

/**
 * Ejercicio 7: Mostrar las tablas y sus claves ajenas existentes
 * en las tablas empleados y departamentos en MySQL (getImportedKeys).
 */
public class Ejercicio7 {

    public static void main(String[] args) {
        try (Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", "")) {
            DatabaseMetaData dbmd = conexion.getMetaData();
            String catalogo = conexion.getCatalog();

            System.out.println("Apartado a)");
            mostrarClavesImportadas(dbmd, catalogo, "empleados");

            System.out.println("\nApartado b)");
            mostrarClavesImportadas(dbmd, catalogo, "departamentos");
        } catch (SQLException e) {
            System.err.println("Error SQL: " + e.getMessage());
        }
    }

    private static void mostrarClavesImportadas(DatabaseMetaData dbmd, String catalogo, String tabla)
            throws SQLException {
        System.out.println("CLAVES ajenas en " + tabla.toUpperCase() + ":");
        System.out.println("==============================================");
        boolean hayResultados = false;
        try (ResultSet fk = dbmd.getImportedKeys(catalogo, null, tabla)) {
            while (fk.next()) {
                hayResultados = true;
                System.out.printf("Tabla PK: %s, Clave Primaria: %s%n",
                        fk.getString("PKTABLE_NAME"), fk.getString("PKCOLUMN_NAME"));
                System.out.printf("Tabla FK: %s, Clave Ajena: %s%n",
                        fk.getString("FKTABLE_NAME"), fk.getString("FKCOLUMN_NAME"));
            }
        }
        if (!hayResultados) {
            System.out.println("La tabla " + tabla + " no tiene claves ajenas.");
        }
    }
}
