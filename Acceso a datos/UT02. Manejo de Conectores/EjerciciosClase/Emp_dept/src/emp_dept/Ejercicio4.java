package emp_dept;

import java.sql.Connection;
import java.sql.DatabaseMetaData;
import java.sql.DriverManager;
import java.sql.ResultSet;
import java.sql.SQLException;

/**
 * Ejercicio 4: Mostrar nombre, tipo, tamaño y si admite nulos de las columnas
 * de la tabla departamentos en MySQL usando DatabaseMetaData.getColumns().
 */
public class Ejercicio4 {

    public static void main(String[] args) {
        try (Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", "")) {
            DatabaseMetaData dbmd = conexion.getMetaData();
            String catalogo = conexion.getCatalog();

            System.out.println("Apartado a) Todas las columnas:");
            mostrarColumnas(dbmd, catalogo, "departamentos", null);

            System.out.println("\nApartado b) Columnas que comienzan por 'd':");
            mostrarColumnas(dbmd, catalogo, "departamentos", "d%");

            System.out.println("\nApartado c) Columnas que comienzan por 'l' y tienen 3 caracteres:");
            mostrarColumnas(dbmd, catalogo, "departamentos", "l__");
        } catch (SQLException e) {
            System.err.println("Error SQL: " + e.getMessage());
        }
    }

    private static void mostrarColumnas(DatabaseMetaData dbmd, String catalogo, String tabla, String patronColumna)
            throws SQLException {
        System.out.println("COLUMNAS TABLA " + tabla.toUpperCase() + ":");
        System.out.println("===================================");
        try (ResultSet columnas = dbmd.getColumns(catalogo, null, tabla, patronColumna)) {
            while (columnas.next()) {
                String nombre = columnas.getString("COLUMN_NAME");
                String tipo = columnas.getString("TYPE_NAME");
                int tamano = columnas.getInt("COLUMN_SIZE");
                String nula = columnas.getString("IS_NULLABLE");
                System.out.printf("Columna: %s, Tipo: %s, Tamaño: %d, ¿Puede ser Nula?: %s%n",
                        nombre, tipo, tamano, nula);
            }
        }
    }
}
