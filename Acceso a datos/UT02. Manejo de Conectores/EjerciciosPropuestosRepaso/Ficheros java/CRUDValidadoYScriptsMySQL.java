package emp_dept;

import java.sql.Connection;
import java.sql.Date;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.sql.Types;
import java.time.LocalDate;
import java.util.Scanner;

/**
 * REPASO 3 (MySQL): Operaciones CRUD (INSERT, UPDATE, DELETE) con validaciones
 * de integridad referencial y uso de PreparedStatement + setNull().
 *
 * Engloba: Ejercicios 9, 11 y borrado seguro del Simulacro (comprobando hijos).
 */
public class Repaso3_CRUDValidadoYScriptsMySQL {

    private static final String URL = "jdbc:mysql://localhost/emp_dept";
    private static final String USER = "root";
    private static final String PASS = "";

    public static void main(String[] args) {
        try (Scanner sc = new Scanner(System.in);
             Connection conexion = DriverManager.getConnection(URL, USER, PASS)) {

            boolean salir = false;
            while (!salir) {
                System.out.println("\n--- CRUD MYSQL (emp_dept) ---");
                System.out.println("1. Insertar empleado (validando PK, FK, salario y nulos)");
                System.out.println("2. Subir salario a un departamento");
                System.out.println("3. Borrar departamento (solo si no tiene empleados)");
                System.out.println("4. Salir");
                System.out.print("Elige una opción: ");
                String opcion = sc.nextLine().trim();

                switch (opcion) {
                    case "1":
                        insertarEmpleadoValidado(conexion, sc);
                        break;
                    case "2":
                        subirSalarioDepartamento(conexion, sc);
                        break;
                    case "3":
                        borrarDepartamentoSeguro(conexion, sc);
                        break;
                    case "4":
                        salir = true;
                        break;
                    default:
                        System.out.println("Opción no válida.");
                }
            }
        } catch (SQLException e) {
            System.err.println("Error de conexión con MySQL: " + e.getMessage());
        }
    }

    private static void insertarEmpleadoValidado(Connection conexion, Scanner sc) {
        try {
            System.out.print("EMP_NO: ");
            int empNo = Integer.parseInt(sc.nextLine().trim());

            System.out.print("APELLIDO: ");
            String apellido = sc.nextLine().trim().toUpperCase();

            System.out.print("OFICIO: ");
            String oficio = sc.nextLine().trim().toUpperCase();

            if (apellido.isEmpty() || oficio.isEmpty()) {
                System.out.println("Cancelado: apellido y oficio son obligatorios.");
                return;
            }

            System.out.print("DIR (Enter si es NULL): ");
            String dirTxt = sc.nextLine().trim();
            Integer dir = dirTxt.isEmpty() ? null : Integer.parseInt(dirTxt);

            System.out.print("SALARIO: ");
            float salario = Float.parseFloat(sc.nextLine().trim().replace(',', '.'));
            if (salario <= 0 || salario >= 10000) {
                System.out.println("Cancelado: el salario debe ser > 0 y < 10000.");
                return;
            }

            System.out.print("COMISION (Enter si es NULL): ");
            String comTxt = sc.nextLine().trim();
            Float comision = comTxt.isEmpty() ? null : Float.parseFloat(comTxt.replace(',', '.'));

            System.out.print("DEPT_NO: ");
            int deptNo = Integer.parseInt(sc.nextLine().trim());

            // 1. Comprobar que EMP_NO no esté duplicado
            if (existeRegistro(conexion, "SELECT 1 FROM empleados WHERE emp_no = ?", empNo)) {
                System.out.println("Cancelado: el empleado " + empNo + " ya existe.");
                return;
            }

            // 2. Comprobar que el director exista (si se indicó uno)
            if (dir != null && !existeRegistro(conexion, "SELECT 1 FROM empleados WHERE emp_no = ?", dir)) {
                System.out.println("Cancelado: el director " + dir + " no existe.");
                return;
            }

            // 3. Comprobar que el departamento exista (si no, no insertamos por integridad)
            if (!existeRegistro(conexion, "SELECT 1 FROM departamentos WHERE dept_no = ?", deptNo)) {
                System.out.println("Cancelado: el departamento " + deptNo + " no existe.");
                return;
            }

            // 4. Ejecutar INSERT con PreparedStatement y manejo correcto de NULL
            String sql = "INSERT INTO empleados (emp_no, apellido, oficio, dir, fecha_alt, salario, comision, dept_no) "
                    + "VALUES (?, ?, ?, ?, ?, ?, ?, ?)";
            try (PreparedStatement ps = conexion.prepareStatement(sql)) {
                ps.setInt(1, empNo);
                ps.setString(2, apellido);
                ps.setString(3, oficio);

                // Para asignar NULL en JDBC se usa setNull indicando el tipo SQL (java.sql.Types)
                if (dir == null) {
                    ps.setNull(4, Types.SMALLINT);
                } else {
                    ps.setInt(4, dir);
                }

                // Fecha actual convertida a java.sql.Date
                ps.setDate(5, Date.valueOf(LocalDate.now()));
                ps.setFloat(6, salario);

                if (comision == null) {
                    ps.setNull(7, Types.FLOAT);
                } else {
                    ps.setFloat(7, comision);
                }

                ps.setInt(8, deptNo);

                int filas = ps.executeUpdate();
                System.out.println("Empleado insertado. Filas afectadas: " + filas);
            }
        } catch (NumberFormatException e) {
            System.out.println("Formato numérico incorrecto.");
        } catch (SQLException e) {
            System.err.println("Error SQL al insertar: " + e.getMessage());
        }
    }

    private static void subirSalarioDepartamento(Connection conexion, Scanner sc) {
        try {
            System.out.print("DEPT_NO a actualizar: ");
            int deptNo = Integer.parseInt(sc.nextLine().trim());

            System.out.print("Incremento de salario: ");
            double subida = Double.parseDouble(sc.nextLine().trim().replace(',', '.'));

            String sql = "UPDATE empleados SET salario = salario + ? WHERE dept_no = ?";
            try (PreparedStatement ps = conexion.prepareStatement(sql)) {
                ps.setDouble(1, subida);
                ps.setInt(2, deptNo);
                // executeUpdate() devuelve el número de filas modificadas por el UPDATE
                int filas = ps.executeUpdate();
                System.out.println("Empleados actualizados: " + filas);
            }
        } catch (NumberFormatException e) {
            System.out.println("Formato numérico incorrecto.");
        } catch (SQLException e) {
            System.err.println("Error SQL al actualizar: " + e.getMessage());
        }
    }

    private static void borrarDepartamentoSeguro(Connection conexion, Scanner sc) {
        try {
            System.out.print("DEPT_NO a borrar: ");
            int deptNo = Integer.parseInt(sc.nextLine().trim());

            if (!existeRegistro(conexion, "SELECT 1 FROM departamentos WHERE dept_no = ?", deptNo)) {
                System.out.println("El departamento " + deptNo + " no existe.");
                return;
            }

            // Comprobamos antes de borrar si hay empleados en ese departamento (evita error de FK)
            String sqlContar = "SELECT COUNT(*) FROM empleados WHERE dept_no = ?";
            try (PreparedStatement psCount = conexion.prepareStatement(sqlContar)) {
                psCount.setInt(1, deptNo);
                try (ResultSet rs = psCount.executeQuery()) {
                    if (rs.next() && rs.getInt(1) > 0) {
                        System.out.println("No se puede borrar: el departamento tiene "
                                + rs.getInt(1) + " empleado(s) asignado(s).");
                        return;
                    }
                }
            }

            String sqlDelete = "DELETE FROM departamentos WHERE dept_no = ?";
            try (PreparedStatement psDel = conexion.prepareStatement(sqlDelete)) {
                psDel.setInt(1, deptNo);
                int filas = psDel.executeUpdate();
                System.out.println("Departamento borrado. Filas eliminadas: " + filas);
            }
        } catch (NumberFormatException e) {
            System.out.println("Número de departamento no válido.");
        } catch (SQLException e) {
            System.err.println("Error SQL al borrar: " + e.getMessage());
        }
    }

    // Método auxiliar reutilizable para comprobar si un ID existe en una tabla
    private static boolean existeRegistro(Connection conexion, String sql, int id) throws SQLException {
        try (PreparedStatement ps = conexion.prepareStatement(sql)) {
            ps.setInt(1, id);
            try (ResultSet rs = ps.executeQuery()) {
                return rs.next();
            }
        }
    }
}
