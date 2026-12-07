package emp_dept;

import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.util.Scanner;

/**
 * REPASO 2 (MySQL): Consultas parametrizadas con PreparedStatement.
 *
 * Engloba: Uso seguro de '?' (evita inyección SQL), reutilización de sentencias
 * precompiladas, comprobación de existencia previa y cálculo de estadísticas.
 */
public class Repaso2_PreparedStatementConsultasMySQL {

    private static final String URL = "jdbc:mysql://localhost/emp_dept";
    private static final String USER = "root";
    private static final String PASS = "";

    public static void main(String[] args) {
        // Consultas preparadas con marcadores posicionales '?'
        String sqlDept = "SELECT dnombre, loc FROM departamentos WHERE dept_no = ?";
        String sqlEmp = "SELECT apellido, oficio, salario FROM empleados WHERE dept_no = ? AND salario >= ?";

        try (Scanner sc = new Scanner(System.in);
             Connection conexion = DriverManager.getConnection(URL, USER, PASS);
             PreparedStatement psDept = conexion.prepareStatement(sqlDept);
             PreparedStatement psEmp = conexion.prepareStatement(sqlEmp)) {

            System.out.print("Introduce el número de departamento: ");
            int deptNo = Integer.parseInt(sc.nextLine().trim());

            System.out.print("Introduce el salario mínimo a filtrar (0 para ver todos): ");
            double salarioMin = Double.parseDouble(sc.nextLine().trim().replace(',', '.'));

            // 1. Asignamos el parámetro 1 (los índices en PreparedStatement empiezan en 1)
            psDept.setInt(1, deptNo);

            // Ejecutamos la consulta del departamento
            try (ResultSet rsDept = psDept.executeQuery()) {
                if (!rsDept.next()) {
                    // Si rsDept.next() es false, no existe ningún departamento con ese código
                    System.out.println("El departamento " + deptNo + " no existe en la base de datos.");
                    return;
                }

                String nombreDept = rsDept.getString("dnombre");
                String localidad = rsDept.getString("loc");
                System.out.println("\n==========================================");
                System.out.printf("DEPARTAMENTO %d: %s (%s)%n", deptNo, nombreDept, localidad);
                System.out.println("==========================================");
            }

            // 2. Reutilizamos el PreparedStatement de empleados pasando ambos parámetros
            psEmp.setInt(1, deptNo);
            psEmp.setDouble(2, salarioMin);

            try (ResultSet rsEmp = psEmp.executeQuery()) {
                int totalEmpleados = 0;
                double sumaSalarios = 0.0;

                while (rsEmp.next()) {
                    String apellido = rsEmp.getString("apellido");
                    String oficio = rsEmp.getString("oficio");
                    double salario = rsEmp.getDouble("salario");

                    System.out.printf("  %-12s | %-10s | %,.2f €%n", apellido, oficio, salario);

                    totalEmpleados++;
                    sumaSalarios += salario;
                }

                System.out.println("==========================================");
                System.out.println("Número de empleados mostrados: " + totalEmpleados);
                if (totalEmpleados > 0) {
                    System.out.printf("Salario medio: %,.2f €%n", sumaSalarios / totalEmpleados);
                } else {
                    System.out.println("No hay empleados que cumplan el criterio en este departamento.");
                }
            }

        } catch (NumberFormatException e) {
            System.err.println("Error: debes introducir valores numéricos válidos.");
        } catch (SQLException e) {
            System.err.println("Error SQL al consultar MySQL: " + e.getMessage());
        }
    }
}
