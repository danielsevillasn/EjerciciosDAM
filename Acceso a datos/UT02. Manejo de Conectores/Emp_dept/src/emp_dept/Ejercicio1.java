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
        try {
            Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", ""); // Establecemos la conexión con la BD
            String sql = "SELECT apellido, oficio, salario FROM empleados WHERE dept_no = ?; ";
            PreparedStatement sentenciaPreparada = conexion.prepareStatement(sql);
            sentenciaPreparada.setInt(1, 10);
            ResultSet resul = sentenciaPreparada.executeQuery(); //El objeto Resulset guarda el resultado de la consulta
            System.out.println("Apartado a:");
            while (resul.next()) { // Recorrer para visualizar cada fila. Mientras haya registros será true
                System.out.printf("%s, %s, %s %n", resul.getString(1), resul.getString(2), resul.getDouble(3));
            }
            System.out.println("Apartado b:");
            sql = "SELECT e.apellido, e.salario, d.dnombre FROM empleados e JOIN departamentos d ON e.dept_no = d.dept_no WHERE e.salario = (SELECT MAX(salario) FROM empleados); ";
            Statement sentencia = conexion.createStatement();
            resul = sentencia.executeQuery(sql); //El objeto Resulset guarda el resultado de la consulta
            while (resul.next()) { // Recorrer para visualizar cada fila. Mientras haya registros será true
                System.out.printf("%s, %s, %s", resul.getString(1), resul.getDouble(2), resul.getString(3));
            }
//getInt(), getString(), getDate() van obteniendo los datos del tipo que corresponda a la posición del parámetro.
//También puede indicarse mediante el nombre del campo
            resul.close(); // Cerrar ResultSet
            sentencia.close(); // Cerrar Statement
            conexion.close(); // Cerrar conexión
        } catch (SQLException e) {
            e.printStackTrace();
        }
    }
}
