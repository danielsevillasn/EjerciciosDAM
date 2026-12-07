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
public class ResulSetMetaData {

    public static void main(String[] args) throws SQLException {
        Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", ""); // Establecemos la conexión con la BD
        Statement sentencia = conexion.createStatement();
        ResultSet rs = sentencia.executeQuery("SELECT * FROM departamentos");
        ResultSetMetaData rsmd = rs.getMetaData();
        int nColumnas = rsmd.getColumnCount();
        String nula;
        System.out.printf("Número de columnas recuperadas: %d%n", nColumnas);
        for (int i = 1; i <= nColumnas; i++) {
            System.out.printf("Columna %d: %n ", i);
            System.out.printf(" Nombre: %s %n Tipo: %s %n ",
                    rsmd.getColumnName(i), rsmd.getColumnTypeName(i));
            if (rsmd.isNullable(i) == 0) {
                nula = "NO";
            } else {
                nula = "SI";
            }
            System.out.printf(" Puede ser nula?: %s %n ", nula);
            System.out.printf(" Máximo ancho de la columna: %d %n", rsmd.getColumnDisplaySize(i));
        }// fo
    }
}
