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

    public static void main(String[] args) throws SQLException, FileNotFoundException, IOException {
        Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/ies?allowMultiQueries=true", "root",
                "");
        File archivoSql = new File("scriptmysql.sql");
        
        BufferedReader br = new BufferedReader(new FileReader(archivoSql));
        StringBuilder sb = new StringBuilder();
        String linea = null;
        String salto = System.getProperty("line.separator");
        while ((linea = br.readLine()) != null){
            sb.append(linea);
            sb.append(salto);
        }
        String consulta = sb.toString();
        
        Statement sentencia = conexion.createStatement();
        
        int res = sentencia.executeUpdate(consulta);
        if(res == 0){
            System.out.println("Script creado con éxito");
        }
        sentencia.close();
        conexion.close();
    }
}
