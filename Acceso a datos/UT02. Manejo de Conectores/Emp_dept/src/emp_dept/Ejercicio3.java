package emp_dept;

import java.sql.Connection;
import java.sql.DatabaseMetaData;
import java.sql.DriverManager;
import java.sql.ResultSet;
import java.sql.SQLException;

/**
 * Ejercicio 3: Visualizar información de metadatos (DatabaseMetaData)
 * de las bases de datos SQLite y Oracle.
 */
public class Ejercicio3 {

    public static void main(String[] args) {
        System.out.println("=== METADATOS SQLITE ===");
        mostrarMetadatos("jdbc:sqlite:ejemplo.db", null, null, null);

        System.out.println();
        System.out.println("=== METADATOS ORACLE ===");
        mostrarMetadatos("jdbc:oracle:thin:@localhost:1521:XE", "empDept", "empDept", "EMPDEPT");
    }

    private static void mostrarMetadatos(String urlConexion, String user, String pass, String esquemaOracle) {
        try (Connection conexion = (user == null)
                ? DriverManager.getConnection(urlConexion)
                : DriverManager.getConnection(urlConexion, user, pass)) {

            DatabaseMetaData dbmd = conexion.getMetaData();
            System.out.println("INFORMACIÓN SOBRE LA BASE DE DATOS:");
            System.out.println("=========================");
            System.out.printf("Nombre : %s%n", dbmd.getDatabaseProductName());
            System.out.printf("Driver : %s%n", dbmd.getDriverName());
            System.out.printf("URL    : %s%n", dbmd.getURL());
            System.out.printf("Usuario: %s%n", dbmd.getUserName());

            String[] tipos = {"TABLE", "VIEW"};
            try (ResultSet resul = dbmd.getTables(null, esquemaOracle, null, tipos)) {
                while (resul.next()) {
                    String catalogo = resul.getString("TABLE_CAT");
                    String esquema = resul.getString("TABLE_SCHEM");
                    String tabla = resul.getString("TABLE_NAME");
                    String tipo = resul.getString("TABLE_TYPE");
                    System.out.printf("Tipo: %s - Catálogo: %s, Esquema: %s, Nombre: %s%n",
                            tipo, catalogo, esquema, tabla);
                }
            }
        } catch (SQLException e) {
            System.err.println("No se pudo obtener metadatos de " + urlConexion + ": " + e.getMessage());
        }
    }
}
