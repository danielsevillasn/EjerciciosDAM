/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package emp_dept;

import java.sql.CallableStatement;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.SQLException;

public class EjemploEjecProcAlmacenado {

    public static void main(String[] args) {
        Connection cn = null;
        try {
            cn = DriverManager.getConnection("jdbc:oracle:thin:@localhost:1521:XE", "empDept", "empDept");
            CallableStatement cst = cn.prepareCall("{call borra_empleado (7934)}"); // Llamada al procedimiento almacenado
            System.out.println(cst.execute());
            cst.close();
        } catch (SQLException ex) {
            System.out.println("Error: " + ex.getMessage());
        } finally {
            try {
                cn.close();
            } catch (SQLException ex) {
                System.out.println("Error: " + ex.getMessage());
            }
        }
    }// fin de main
}
