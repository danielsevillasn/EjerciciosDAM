/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package sevilla_navarrete_daniel_3j_tarea;

import java.sql.*;

/**
 *
 * @author profesor
 */
public class ActualizarSalariosEmpleados {

    public static void main(String[] args) {
        Connection conexion = null;
        try {
            conexion = DriverManager.getConnection("jdbc:mysql://localhost/empdept", "root", ""); // Establecemos la conexión con la BD
            Statement sentencia = conexion.createStatement();
            sentencia.
            ResultSet rs = sentencia.executeQuery("SELECT * FROM emp");

            System.out.println("Sueldos sin actualizar:");
            mirarDatosEmpleados(rs);

            String sql = "UPDATE emp SET sal = ? + sal WHERE empno = ?";
            String fecha = "1981-09-01";
            Date antiguedad = Date.valueOf(fecha);
            PreparedStatement sentenciaPreparada = conexion.prepareStatement(sql);
            conexion.setAutoCommit(false);
            rs = sentencia.executeQuery("SELECT * FROM emp");
            while (rs.next()) {
                int idEmpleado = rs.getInt("empno");
                double salarioAumentado = rs.getDouble("sal");
                String trabajo = rs.getString("job");
                int departamento = rs.getInt("deptno");
                boolean cumpleCondicion = false;

                if (trabajo.equalsIgnoreCase("MANAGER")) {
                    salarioAumentado = salarioAumentado * 0.10;
                    cumpleCondicion = true;
                } else if (rs.getDate("hiredate").before(antiguedad)) {
                    salarioAumentado = salarioAumentado * 0.15;
                    cumpleCondicion = true;
                } else {
                    if (trabajo.equalsIgnoreCase("ANALYST") && departamento == 20) {
                        salarioAumentado = salarioAumentado * 0.05;
                        cumpleCondicion = true;
                    } else if (trabajo.equalsIgnoreCase("SALESMAN")) {
                        salarioAumentado = salarioAumentado * 0.08;
                        cumpleCondicion = true;
                    }
                }

                if (cumpleCondicion) {
                    sentenciaPreparada.setDouble(1, salarioAumentado);
                    sentenciaPreparada.setInt(2, idEmpleado);
                    int filas = sentenciaPreparada.executeUpdate();
                    System.out.println("Empleado " + idEmpleado + " -> Filas cambiadas: " + filas);
                }
            }
            conexion.commit();

            System.out.println("Sueldos actualizados");
            rs = sentencia.executeQuery("SELECT * FROM emp");
            mirarDatosEmpleados(rs);
            sentenciaPreparada.close();
            rs.close();
            sentencia.close();
            conexion.close();

        } catch (SQLException e) {
            System.out.println(e.getMessage());
            if (conexion != null) {
                try {
                    conexion.rollback();
                    System.out.println("Transacción revertida (rollback).");
                } catch (SQLException ex) {
                    System.out.println("Error en rollback: " + ex.getMessage());
                }
            }
        }
    }

    /**
     * Metodo que mira todos los datos de los empleados
     *
     * @param rs
     * @throws SQLException
     */
    private static void mirarDatosEmpleados(ResultSet rs) throws SQLException {
        while (rs.next()) {
            String apellido = rs.getString("ename");
            String job = rs.getString("job");
            String hiredate = rs.getString("hiredate");
            Double sal = rs.getDouble("sal");
            System.out.println(apellido + ", " + job + ", " + hiredate + ", " + sal);
        }
    }
}
