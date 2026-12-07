/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package emp_dept;

import java.sql.*;

/**
 *
 * @author profesor
 */
public class Ejercicio1 {
    public static void main(String[] args) {
        String sqlA = "SELECT apellido, oficio, salario FROM empleados WHERE dept_no = ?";
        String sqlB = "SELECT e.apellido, e.salario, d.dnombre FROM empleados e "
                + "JOIN departamentos d ON e.dept_no = d.dept_no "
                + "WHERE e.salario = (SELECT MAX(salario) FROM empleados)";

        try (Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", "");
             PreparedStatement sentenciaPreparada = conexion.prepareStatement(sqlA);
             Statement sentencia = conexion.createStatement()) {

            sentenciaPreparada.setInt(1, 10);
            System.out.println("Apartado a:");
            try (ResultSet resul = sentenciaPreparada.executeQuery()) {
                while (resul.next()) {
                    System.out.printf("%s, %s, %.2f%n", resul.getString(1), resul.getString(2), resul.getDouble(3));
                }
            }

            System.out.println("Apartado b:");
            try (ResultSet resul = sentencia.executeQuery(sqlB)) {
                while (resul.next()) {
                    System.out.printf("%s, %.2f, %s%n", resul.getString(1), resul.getDouble(2), resul.getString(3));
                }
            }
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }
}
