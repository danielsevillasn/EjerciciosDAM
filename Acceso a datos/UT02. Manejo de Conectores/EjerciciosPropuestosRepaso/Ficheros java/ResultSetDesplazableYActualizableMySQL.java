package emp_dept;

import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.sql.Statement;

/**
 * REPASO 4 (MySQL): Cursores desplazables y actualizables con ResultSet.
 *
 * Engloba: Navegación bidireccional (first, last, previous, absolute, relative)
 * y modificación en caliente (updateRow, moveToInsertRow/insertRow, deleteRow).
 *
 * IMPORTANTE: Para que MySQL permita actualizar un ResultSet, la consulta debe
 * seleccionar una única tabla e incluir su clave primaria (dept_no).
 */
public class Repaso4_ResultSetDesplazableYActualizableMySQL {

    private static final String URL = "jdbc:mysql://localhost/emp_dept";
    private static final String USER = "root";
    private static final String PASS = "";

    public static void main(String[] args) {
        String sql = "SELECT dept_no, dnombre, loc FROM departamentos ORDER BY dept_no";

        // TYPE_SCROLL_INSENSITIVE: permite mover el cursor hacia delante, atrás y saltos absolutos
        // CONCUR_UPDATABLE: permite modificar, insertar y borrar filas directamente sobre el ResultSet
        try (Connection conexion = DriverManager.getConnection(URL, USER, PASS);
             Statement st = conexion.createStatement(
                     ResultSet.TYPE_SCROLL_INSENSITIVE,
                     ResultSet.CONCUR_UPDATABLE);
             ResultSet rs = st.executeQuery(sql)) {

            System.out.println("=== 1. RECORRIDO INICIAL ===");
            imprimirResultSet(rs);

            // --- NAVEGACIÓN ---
            System.out.println("\n=== 2. PRUEBAS DE NAVEGACIÓN ===");
            if (rs.last()) {
                System.out.printf("Última fila (pos %d): %d - %s%n",
                        rs.getRow(), rs.getInt("dept_no"), rs.getString("dnombre"));
            }
            if (rs.previous()) {
                System.out.printf("Fila anterior (pos %d): %d - %s%n",
                        rs.getRow(), rs.getInt("dept_no"), rs.getString("dnombre"));
            }
            if (rs.first()) {
                System.out.printf("Primera fila (pos %d): %d - %s%n",
                        rs.getRow(), rs.getInt("dept_no"), rs.getString("dnombre"));
            }

            // --- INSERTAR FILA EN CALIENTE ---
            System.out.println("\n=== 3. INSERTAR FILA CON moveToInsertRow() ===");
            rs.moveToInsertRow(); // Mueve el cursor al área temporal de inserción
            rs.updateInt("dept_no", 99);
            rs.updateString("dnombre", "PRUEBA_RS");
            rs.updateString("loc", "TOLEDO");
            rs.insertRow();       // Confirma la inserción en MySQL
            rs.moveToCurrentRow(); // Devuelve el cursor a donde estaba antes
            System.out.println("Departamento 99 insertado.");

            // --- ACTUALIZAR FILA EN CALIENTE ---
            // Nota: en TYPE_SCROLL_INSENSITIVE, las filas insertadas después de abrir el RS
            // pueden no aparecer hasta reejecutar, pero podemos modificar una fila existente (ej. fila 1)
            System.out.println("\n=== 4. MODIFICAR FILA 1 CON updateRow() ===");
            if (rs.absolute(1)) {
                String locOriginal = rs.getString("loc");
                rs.updateString("loc", "SEVILLA_EDIT");
                rs.updateRow(); // Impacta el cambio en MySQL
                System.out.println("Localidad de fila 1 cambiada temporalmente a SEVILLA_EDIT.");

                // Restauramos el valor original para dejar la BD limpia
                rs.updateString("loc", locOriginal);
                rs.updateRow();
                System.out.println("Localidad restaurada a: " + locOriginal);
            }

            // --- LIMPIEZA DEL REGISTRO DE PRUEBA ---
            // Borramos el departamento 99 mediante Statement para dejar la BD como estaba
            try (Statement stClean = conexion.createStatement()) {
                stClean.executeUpdate("DELETE FROM departamentos WHERE dept_no = 99");
                System.out.println("\nRegistro de prueba (99) eliminado.");
            }

            // Si quisiéramos borrar la fila actual del cursor usaríamos:
            // rs.absolute(posicion);
            // rs.deleteRow();

        } catch (SQLException e) {
            System.err.println("Error SQL: " + e.getMessage());
        }
    }

    private static void imprimirResultSet(ResultSet rs) throws SQLException {
        // beforeFirst() coloca el cursor antes de la primera fila para poder recorrerlo desde el principio
        rs.beforeFirst();
        while (rs.next()) {
            System.out.printf("  Fila %d -> %d | %s | %s%n",
                    rs.getRow(),
                    rs.getInt("dept_no"),
                    rs.getString("dnombre"),
                    rs.getString("loc"));
        }
    }
}
