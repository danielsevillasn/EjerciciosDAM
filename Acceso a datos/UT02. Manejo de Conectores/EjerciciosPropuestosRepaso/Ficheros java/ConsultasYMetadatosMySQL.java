package emp_dept;

import java.sql.Connection;
import java.sql.DatabaseMetaData;
import java.sql.DriverManager;
import java.sql.ResultSet;
import java.sql.ResultSetMetaData;
import java.sql.SQLException;
import java.sql.Statement;

/**
 * REPASO 1 (MySQL): Metadatos de la BD (DatabaseMetaData),
 * Metadatos de una consulta (ResultSetMetaData) y consultas SELECT con Statement.
 *
 * Engloba: Ejercicios 1b, 3, 4, 5, 6, 7 y 8 centrados en MySQL.
 */
public class Repaso1_ConsultasYMetadatosMySQL {

    // Parámetros de conexión a MySQL (XAMPP por defecto)
    private static final String URL = "jdbc:mysql://localhost/emp_dept";
    private static final String USER = "root";
    private static final String PASS = "";

    public static void main(String[] args) {
        // try-with-resources cierra automáticamente la conexión al finalizar el bloque
        try (Connection conexion = DriverManager.getConnection(URL, USER, PASS)) {

            // 1. DATABASEMETADATA: información global de MySQL y sus tablas
            mostrarMetadatosBD(conexion);

            // 2. RESULTSETMETADATA: información de las columnas devueltas por un SELECT
            mostrarMetadatosConsulta(conexion, "SELECT * FROM empleados");

            // 3. CONSULTA CON JOIN Y SUBCONSULTA (Statement simple sin parámetros)
            mostrarEmpleadoMejorPagado(conexion);

        } catch (SQLException e) {
            // Gestión detallada de errores SQL
            System.err.println("Error SQL: " + e.getMessage());
            System.err.println("Código de error MySQL: " + e.getErrorCode());
            System.err.println("SQLState: " + e.getSQLState());
        }
    }

    private static void mostrarMetadatosBD(Connection conexion) throws SQLException {
        // getMetaData() devuelve el objeto que describe la estructura de la BD
        DatabaseMetaData dbmd = conexion.getMetaData();

        // En MySQL, el nombre de la BD es el "catálogo". Pasarlo evita leer tablas de otros esquemas (mysql, sys...)
        String catalogo = conexion.getCatalog();

        System.out.println("=== 1. INFORMACIÓN GENERAL DE LA BD ===");
        System.out.println("Motor   : " + dbmd.getDatabaseProductName());
        System.out.println("Driver  : " + dbmd.getDriverName());
        System.out.println("URL     : " + dbmd.getURL());
        System.out.println("Usuario : " + dbmd.getUserName());
        System.out.println("Catálogo: " + catalogo);

        // Listar solo tablas y vistas del catálogo actual
        System.out.println("\n--- Tablas en '" + catalogo + "' ---");
        String[] tipos = {"TABLE", "VIEW"};
        try (ResultSet tablas = dbmd.getTables(catalogo, null, null, tipos)) {
            while (tablas.next()) {
                System.out.printf("  [%s] %s%n",
                        tablas.getString("TABLE_TYPE"),
                        tablas.getString("TABLE_NAME"));
            }
        }

        // Clave primaria de 'departamentos'
        System.out.println("\n--- Clave primaria de 'departamentos' ---");
        try (ResultSet pk = dbmd.getPrimaryKeys(catalogo, null, "departamentos")) {
            while (pk.next()) {
                System.out.println("  PK: " + pk.getString("COLUMN_NAME"));
            }
        }

        // Claves exportadas: qué tablas referencian a 'departamentos'
        System.out.println("\n--- Tablas que referencian a 'departamentos' (ExportedKeys) ---");
        try (ResultSet fkExp = dbmd.getExportedKeys(catalogo, null, "departamentos")) {
            while (fkExp.next()) {
                System.out.printf("  %s.%s -> %s.%s%n",
                        fkExp.getString("FKTABLE_NAME"), fkExp.getString("FKCOLUMN_NAME"),
                        fkExp.getString("PKTABLE_NAME"), fkExp.getString("PKCOLUMN_NAME"));
            }
        }

        // Claves importadas: qué claves ajenas tiene 'empleados'
        System.out.println("\n--- Claves ajenas dentro de 'empleados' (ImportedKeys) ---");
        try (ResultSet fkImp = dbmd.getImportedKeys(catalogo, null, "empleados")) {
            while (fkImp.next()) {
                System.out.printf("  %s.%s -> %s.%s%n",
                        fkImp.getString("FKTABLE_NAME"), fkImp.getString("FKCOLUMN_NAME"),
                        fkImp.getString("PKTABLE_NAME"), fkImp.getString("PKCOLUMN_NAME"));
            }
        }

        // Columnas filtradas con comodines ('%' varios caracteres, '_' un carácter)
        System.out.println("\n--- Columnas de 'departamentos' que empiezan por 'd' ---");
        try (ResultSet cols = dbmd.getColumns(catalogo, null, "departamentos", "d%")) {
            while (cols.next()) {
                System.out.printf("  %s (%s, tamaño %d, nula=%s)%n",
                        cols.getString("COLUMN_NAME"),
                        cols.getString("TYPE_NAME"),
                        cols.getInt("COLUMN_SIZE"),
                        cols.getString("IS_NULLABLE"));
            }
        }
    }

    private static void mostrarMetadatosConsulta(Connection conexion, String sql) throws SQLException {
        System.out.println("\n=== 2. METADATOS DE LA CONSULTA (ResultSetMetaData) ===");
        try (Statement st = conexion.createStatement();
             ResultSet rs = st.executeQuery(sql)) {

            // ResultSetMetaData describe las columnas devueltas por el SELECT concreto
            ResultSetMetaData rsmd = rs.getMetaData();
            int numColumnas = rsmd.getColumnCount();
            System.out.println("Número de columnas: " + numColumnas);

            // Atención: en JDBC los índices de columnas empiezan en 1, no en 0
            for (int i = 1; i <= numColumnas; i++) {
                String admiteNulos = (rsmd.isNullable(i) == ResultSetMetaData.columnNoNulls) ? "NO" : "SI";
                System.out.printf("  Col %d: %-10s | Tipo: %-10s | Ancho: %-3d | Nula: %s%n",
                        i,
                        rsmd.getColumnName(i),
                        rsmd.getColumnTypeName(i),
                        rsmd.getColumnDisplaySize(i),
                        admiteNulos);
            }
        }
    }

    private static void mostrarEmpleadoMejorPagado(Connection conexion) throws SQLException {
        System.out.println("\n=== 3. EMPLEADO CON SALARIO MÁXIMO ===");
        String sql = "SELECT e.apellido, e.salario, d.dnombre "
                + "FROM empleados e JOIN departamentos d ON e.dept_no = d.dept_no "
                + "WHERE e.salario = (SELECT MAX(salario) FROM empleados)";

        try (Statement st = conexion.createStatement();
             ResultSet rs = st.executeQuery(sql)) {
            while (rs.next()) {
                System.out.printf("  %s | Salario: %.2f | Departamento: %s%n",
                        rs.getString("apellido"),
                        rs.getDouble("salario"),
                        rs.getString("dnombre"));
            }
        }
    }
}
