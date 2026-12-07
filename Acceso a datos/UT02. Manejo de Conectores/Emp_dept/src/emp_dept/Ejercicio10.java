/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package emp_dept;
import java.io.BufferedReader;
import java.io.File;
import java.io.FileNotFoundException;
import java.io.FileReader;
import java.io.IOException;
import java.sql.*;


/**
 *
 * @author profesor
 */
public class Ejercicio10 {

    public static void main(String[] args) {
        File archivoSql = new File("scriptmysql.sql");
        StringBuilder sb = new StringBuilder();

        try (BufferedReader br = new BufferedReader(new FileReader(archivoSql))) {
            String linea;
            String salto = System.getProperty("line.separator");
            while ((linea = br.readLine()) != null) {
                sb.append(linea).append(salto);
            }
        } catch (FileNotFoundException e) {
            System.err.println("No se encontró el archivo: " + archivoSql.getAbsolutePath());
            return;
        } catch (IOException e) {
            System.err.println("Error al leer el archivo SQL: " + e.getMessage());
            return;
        }

        String consulta = sb.toString();
        try (Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/ies?allowMultiQueries=true", "root", "");
             Statement sentencia = conexion.createStatement()) {
            sentencia.executeUpdate(consulta);
            System.out.println("Script ejecutado con éxito.");
        } catch (SQLException e) {
            System.err.println("Error al ejecutar el script SQL: " + e.getMessage());
        }
    }
}
