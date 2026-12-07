package emp_dept;

import java.sql.*;
import java.time.LocalDate;
import java.util.Scanner;

public class Ejercicio9 {

    public static void main(String[] args) {
        Scanner s = new Scanner(System.in);
        Connection conexion = null;
        Statement sentencia = null;
        ResultSet rs = null;

        try {
            // Solicitar datos al usuario
            System.out.print("Introduce número de empleado (EMP_NO): ");
            int empNo = Integer.parseInt(s.nextLine().trim());

            System.out.print("Introduce apellido: ");
            String apellido = s.nextLine().trim();

            System.out.print("Introduce oficio: ");
            String oficio = s.nextLine().trim();

            System.out.print("Introduce código de director (DIR) [deja vacío si no tiene]: ");
            String dirInput = s.nextLine().trim();
            Integer dir;
            if (dirInput.isEmpty()){
                dir = null;
            }else{
                dir = Integer.parseInt(dirInput);
            }

            System.out.print("Introduce salario: ");
            float salario = Float.parseFloat(s.nextLine().trim());
            if (salario >= 9999){
                System.out.println("El salario no puede ser superior o igual a 10000");
                return;
            }

            System.out.print("Introduce comisión [deja vacío si es NULL]: ");
            String comInput = s.nextLine().trim();
            Float comision = comInput.isEmpty() ? null : Float.parseFloat(comInput);

            System.out.print("Introduce número de departamento (DEPT_NO): ");
            int deptNo = Integer.parseInt(s.nextLine().trim());

            // Comprobaciones de datos básicos antes de conectar/insertar
            if (apellido == null || apellido.isEmpty() || oficio == null || oficio.isEmpty()) {
                System.out.println("El apellido y el oficio no pueden ser nulos o vacíos.");
                return;
            }

            if (salario <= 0) {
                System.out.println("El salario debe ser positivo");
                return;
            }

            // Establecer conexión con la base de datos
            conexion = DriverManager.getConnection("jdbc:mysql://localhost/emp_dept", "root", "");
            sentencia = conexion.createStatement();

            // Comprobar si el departamento existe; si no existe, insertarlo
            String sqlDept = "SELECT dept_no FROM departamentos WHERE dept_no = " + deptNo;
            rs = sentencia.executeQuery(sqlDept);

            if (!rs.next()) {
                System.out.println("El departamento " + deptNo + " no existe. Se procederá a crearlo.");
                System.out.print("Introduce nombre del nuevo departamento (DNOMBRE): ");
                String dnombre = s.nextLine().trim().toUpperCase();
                System.out.print("Introduce localidad del nuevo departamento (LOC): ");
                String loc = s.nextLine().trim().toUpperCase();

                String insertDept = String.format(
                    "INSERT INTO departamentos VALUES (%d, '%s', '%s')",
                    deptNo, dnombre, loc
                );
                sentencia.executeUpdate(insertDept);
                System.out.println("Departamento " + deptNo + " insertado correctamente.");
            }
            rs.close();

            // Comprobar que el número de empleado NO exista
            String sqlEmp = "SELECT emp_no FROM empleados WHERE emp_no = " + empNo;
            rs = sentencia.executeQuery(sqlEmp);

            if (rs.next()) {
                System.out.println("No se inserta el empleado porque el número de empleado (" + empNo + ") ya existe.");
                return;
            }
            rs.close();

            // Comprobar que el director exista (si se ha introducido uno)
            if (dir != null) {
                String sqlDir = "SELECT emp_no FROM empleados WHERE emp_no = " + dir;
                rs = sentencia.executeQuery(sqlDir);
                if (!rs.next()) {
                    System.out.println("No se inserta el empleado porque el director (" + dir + ") es inexistente.");
                    return;
                }
                rs.close();
            }

            // Construir y ejecutar la inserción del empleado con la fecha actual
            String fechaActual = LocalDate.now().toString(); // Formato YYYY-MM-DD
            String dirSql;
            if (dir == null){
                dirSql = "NULL";
            }else{
                dirSql = String.valueOf(dir);
            }
            String comSql;
            if(comision == null){
                comSql = "NULL";
            }else{
                comSql = String.valueOf(comision).replace(',', '.');
            }
            String salSql = String.valueOf(salario).replace(',', '.');

            String insertEmp = String.format(
                "INSERT INTO empleados VALUES (%d, '%s', '%s', %s, '%s', %s, %s, %d)",
                empNo, apellido.toUpperCase(), oficio.toUpperCase(), dirSql, fechaActual, salSql, comSql, deptNo
            );

            int filas = sentencia.executeUpdate(insertEmp);
            if (filas > 0) {
                System.out.println("Empleado " + empNo + " (" + apellido.toUpperCase() + ") insertado correctamente.");
            }

        } catch (NumberFormatException nfe) {
            System.out.println("Formato numérico no válido en alguno de los campos introducidos.");
        } catch (SQLException e) {
            System.out.println("ERROR SQL al realizar la operación:");
            System.out.println("Mensaje: " + e.getMessage());
            System.out.println("Código de error: " + e.getErrorCode());
        } finally {
            // Liberación de recursos
            try {
                if (rs != null)
                    rs.close();
                if (sentencia != null)
                    sentencia.close();
                if (conexion != null)
                    conexion.close();
            } catch (SQLException e) {
                e.printStackTrace();
            }
            s.close();
        }
    }
}