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
public class Ejercicio11 {
    public static void main(String[] args) throws SQLException {
        Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", "");
        String sql = "UPDATE EMPLEADOS SET SALARIO = ? + SALARIO WHERE dept_no = ?";
        PreparedStatement sentenciaPreparada = conexion.prepareStatement(sql);
        sentenciaPreparada.setDouble(1, 100);
        sentenciaPreparada.setInt(2, 20);
        int filas = sentenciaPreparada.executeUpdate();
        System.out.println("Filas cambiadas: "+filas);
    }
}
