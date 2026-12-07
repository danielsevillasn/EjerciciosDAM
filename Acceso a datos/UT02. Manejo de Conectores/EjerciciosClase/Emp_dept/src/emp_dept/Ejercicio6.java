package emp_dept;

import java.sql.Connection;
import java.sql.DatabaseMetaData;
import java.sql.DriverManager;
import java.sql.ResultSet;
import java.sql.SQLException;

/**
 * Ejercicio 6: Mostrar las tablas y sus claves ajenas que referencian
 * a las tablas departamentos y empleados en MySQL (getExportedKeys).
 */
public class Ejercicio6 {

    public static void main(String[] args) {
        try (Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", "")) {
            DatabaseMetaData dbmd = conexion.getMetaData();
            String catalogo = conexion.getCatalog();

            System.out.println("Apartado a)");
            mostrarClavesExportadas(dbmd, catalogo, "departamentos");

            System.out.println("\nApartado b)");
            mostrarClavesExportadas(dbmd, catalogo, "empleados");
        } catch (SQLException e) {
            System.err.println("Error SQL: " + e.getMessage());
        }
    }

    private static void mostrarClavesExportadas(DatabaseMetaData dbmd, String catalogo, String tabla)
            throws SQLException {
        System.out.println("CLAVES ajenas que referencian a " + tabla.toUpperCase() + ":");
        System.out.println("==============================================");
        boolean hayResultados = false;
        try (ResultSet fk = dbmd.getExportedKeys(catalogo, null, tabla)) {
            while (fk.next()) {
                hayResultados = true;
                System.out.printf("Tabla PK: %s, Clave Primaria: %s%n",
                        fk.getString("PKTABLE_NAME"), fk.getString("PKCOLUMN_NAME"));
                System.out.printf("Tabla FK: %s, Clave Ajena: %s%n",
                        fk.getString("FKTABLE_NAME"), fk.getString("FKCOLUMN_NAME"));
            }
        }
        if (!hayResultados) {
            System.out.println("Ninguna tabla referencia a " + tabla + ".");
        }
    }
}
