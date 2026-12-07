/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package emp_dept;

import java.sql.*;

public class EjemploDatabaseMetadata {

    public static void main(String[] args) {
        try {
            Connection conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", ""); //MySQL
            DatabaseMetaData dbmd = conexion.getMetaData(); //Creamos objeto DatabaseMetaData
            ResultSet resul = null;
            String nombre = dbmd.getDatabaseProductName();
            String driver = dbmd.getDriverName();
            String url = dbmd.getURL();
            String usuario = dbmd.getUserName();
            System.out.println("INFORMACIÓN SOBRE LA BASE DE DATOS:");
            System.out.println("=========================");
            System.out.printf("Nombre : %s %n", nombre);
            System.out.printf("Driver : %s %n", driver);
            System.out.printf("URL : %s %n", url);
            System.out.printf("Usuario: %s %n", usuario);
//Obtener información de las tablas y vistas que hay String[] tipos = {"TABLE","SYNONYM"}
            resul = dbmd.getTables(null, null, null, null); //resul = dbmd.getTables(catálogo, esquema, patrón, tipo);
            while (resul.next()) {
                String catalogo = resul.getString(1); //String catalogo = resul.getString("TABLE_CAT") - columna 1
                String esquema = resul.getString(2); //String esquema = resul.getString("TABLE_SCHEM”); - columna 2
                String tabla = resul.getString(3); //String tabla = resul.getString("TABLE_NAME"); - columna 3
                String tipo = resul.getString(4); //String tipo = resul.getString("TABLE_TYPE"); - columna 4
                System.out.printf("Tipo: %s - Catalogo: %s, Esquema: %s, Nombre: %s %n", tipo, catalogo, esquema, tabla);
            }
            conexion.close(); //Cerrar conexion
        } catch (SQLException e) {
            e.printStackTrace();
        }
    } //fin de main
} //fin de la clase
