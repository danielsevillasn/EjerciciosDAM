package emp_dept;

import java.sql.*;
import java.util.Scanner;

public class Ejercicio12 {
    public static void main(String[] args) {
        // Ajusta el nombre de la BD si la llamaste "emple_deptos" en lugar de "emp_dept"
        String url = "jdbc:mysql://localhost/emp_dept";
        String usuario = "root";
        String password = "";

        Scanner sc = new Scanner(System.in);
        int deptNo;
        try {
            System.out.print("Introduce el número de departamento: ");
            deptNo = Integer.parseInt(sc.nextLine().trim());
        } catch (NumberFormatException e) {
            System.err.println("Número de departamento no válido.");
            sc.close();
            return;
        }

        // Consultas preparadas
        String sqlDept = "SELECT dnombre FROM departamentos WHERE dept_no = ?";
        String sqlEmp = "SELECT apellido, oficio, salario FROM empleados WHERE dept_no = ?";

        // Usamos try-with-resources para garantizar el cierre de la conexión y recursos
        try (Connection conexion = DriverManager.getConnection(url, usuario, password);
             PreparedStatement psDept = conexion.prepareStatement(sqlDept);
             PreparedStatement psEmp = conexion.prepareStatement(sqlEmp)) {

            // 1. Comprobar si existe el departamento y obtener su nombre
            psDept.setInt(1, deptNo);
            try (ResultSet rsDept = psDept.executeQuery()) {
                if (!rsDept.next()) {
                    System.out.println("El departamento " + deptNo + " no existe.");
                    return;
                }

                String nombreDept = rsDept.getString("dnombre");
                System.out.println("======================================");
                System.out.printf("DEPARTAMENTO: %d ==> %s%n", deptNo, nombreDept);
                System.out.println("======================================");
            }

            // 2. Obtener los empleados del departamento y calcular estadísticas
            psEmp.setInt(1, deptNo);
            try (ResultSet rsEmp = psEmp.executeQuery()) {
                int numEmpleados = 0;
                double sumaSalarios = 0.0;
                // Locale.GERMANY o new Locale("es", "ES") formatea con punto para miles y coma para decimales

                while (rsEmp.next()) {
                    String apellido = rsEmp.getString("apellido");
                    String oficio = rsEmp.getString("oficio");
                    double salario = rsEmp.getDouble("salario");

                    System.out.printf("%s, %s, %,.2f%n", apellido, oficio, salario);

                    sumaSalarios += salario;
                    numEmpleados++;
                }

                System.out.println("======================================");
                if (numEmpleados > 0) {
                    double salarioMedio = sumaSalarios / numEmpleados;
                    System.out.printf("Salario Medio: %,.2f%n", salarioMedio);
                } else {
                    System.out.println("Salario Medio: 0,00");
                }
                System.out.println("Número de empleados: " + numEmpleados);
                System.out.println("======================================");
            }

        } catch (SQLException e) {
            System.err.println("Error al conectar o consultar la base de datos:");
            System.err.println("Mensaje: " + e.getMessage());
            System.err.println("Código de error: " + e.getErrorCode());
        } finally {
            sc.close();
        }
    }
}