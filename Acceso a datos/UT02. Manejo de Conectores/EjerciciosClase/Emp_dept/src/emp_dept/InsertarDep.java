/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package emp_dept;

/**
 *
 * @author profesor
 */
import java.sql.*;

public class InsertarDep {

    public static void main(String[] args) throws SQLException {
        Statement sentencia = null;
        Connection conexion = null;
        try {
            conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", "");
            int dep = 15; // num. departamento
            String dnombre = "INFORMÁTICA"; // nombre
            String loc = "MADRID"; // localidad
            String sql = String.format("INSERT INTO departamentos VALUES (%d, '%s', '%s')", dep, dnombre, loc);
// https://docs.oracle.com/javase/7/docs/api/java/util/Formatter.html
            sentencia = conexion.createStatement();
            int filas = sentencia.executeUpdate(sql.toString());
            System.out.println("Filas afectadas: " + filas);
        } catch (SQLException e) {
// e.printStackTrace();
            System.out.printf("HA OCURRIDO UNA EXCEPCIÓN:%n");
            System.out.printf("Mensaje : %s %n", e.getMessage());
            System.out.printf("SQL estado: %s %n", e.getSQLState());
            System.out.printf("Cod error : %s %n", e.getErrorCode());
        } finally {
            sentencia.close(); // Cerrar Statement
            conexion.close(); // Cerrar conexion
        }
    }// fin de main
}// fin de la clase
