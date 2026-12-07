/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Class.java to edit this template
 */
package emp_dept;

import java.sql.CallableStatement;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.SQLException;

/**
 * Procedimiento almacenado en Oracle:
 *
 * CREATE OR REPLACE PROCEDURE insertar_departamento (
 *     p_dept_no IN departamentos.dept_no%TYPE,
 *     p_dnombre IN departamentos.dnombre%TYPE,
 *     p_loc     IN departamentos.loc%TYPE
 * ) AS
 * BEGIN
 *     INSERT INTO departamentos (dept_no, dnombre, loc)
 *     VALUES (p_dept_no, p_dnombre, p_loc);
 *     COMMIT;
 * END;
 * /
 *
 * @author profesor
 */
public class Ejercicio13 {
    public static void main(String[] args) {
        try (Connection cn = DriverManager.getConnection("jdbc:oracle:thin:@localhost:1521:XE", "empDept", "empDept");
             CallableStatement cst = cn.prepareCall("{call insertar_departamento (?, ?, ?)}")) {
            cst.setInt(1, 60);
            cst.setString(2, "LOGISTICA");
            cst.setString(3, "ALBACETE");
            cst.execute();
            System.out.println("Departamento insertado correctamente.");
        } catch (SQLException ex) {
            System.out.println("Error: " + ex.getMessage());
        }
    }
}
