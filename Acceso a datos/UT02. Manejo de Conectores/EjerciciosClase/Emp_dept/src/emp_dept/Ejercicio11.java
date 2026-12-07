/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package emp_dept;

import java.sql.*;
import java.util.Scanner;

/**
 *
 * @author profesor
 */
public class Ejercicio11 {
    public static void main(String[] args) {
        String sql = "UPDATE empleados SET salario = salario + ? WHERE dept_no = ?";

        try (Scanner sc = new Scanner(System.in)) {
            System.out.print("Introduce el número de departamento: ");
            int deptNo = Integer.parseInt(sc.nextLine().trim());

            System.out.print("Introduce la subida de salario: ");
            double subida = Double.parseDouble(sc.nextLine().trim().replace(',', '.'));

            try (Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", "");
                 PreparedStatement sentenciaPreparada = conexion.prepareStatement(sql)) {
                sentenciaPreparada.setDouble(1, subida);
                sentenciaPreparada.setInt(2, deptNo);
                int filas = sentenciaPreparada.executeUpdate();
                System.out.println("Filas cambiadas: " + filas);
            }
        } catch (NumberFormatException e) {
            System.err.println("Error: introduce valores numéricos válidos.");
        } catch (SQLException e) {
            System.err.println("Error SQL: " + e.getMessage());
        }
    }
}
