/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package examen;

import java.sql.*;
import java.time.LocalDate;
import java.util.Scanner;
import java.util.HashSet;
import java.util.Set;
        
public class Examen {

    private static final String URL = "jdbc:mysql://localhost/academia2026";
    private static final String USER = "root";
    private static final String PASS = "";

    public static void main(String[] args) {
        boolean salir = false;
        try ( Scanner s = new Scanner(System.in)) {
            while (!salir) {
                try ( Connection conexion = DriverManager.getConnection(URL, USER, PASS)) {
                    System.out.println("----------------------------------------------------");
                    System.out.println("Gestión de matrículas");
                    System.out.println("----------------------------------------------------");
                    System.out.println("1. Muestra los cursos disponibles, sus plazas y el valor total de las plazas");
                    System.out.println("2. Realizar una matrícula");
                    System.out.println("3. Consultar un matrícula");
                    System.out.println("4. Salir");
                    System.out.println("----------------------------------------------------");
                    System.out.print("Ingrese una opción (1-4): ");

                    String opcion = s.nextLine().trim();

                    switch (opcion) {
                        case "1":
                            mostrarCursosDisponibles(conexion);
                            break;
                        case "2":
                            realizarMatricula(conexion, s);
                            break;
                        case "3":
                            consultarMatricula(conexion, s);
                            break;
                        case "4":
                            System.out.println("Fin del programa");
                            salir = true;
                            break;
                        default:
                            System.out.println("Tienes que ingresar una opción disponible (1-4).");
                    }
                } catch (SQLException e) {
                    System.out.println("Error de conexión con la base de datos: " + e.getMessage());
                }
            }
        }
    }

    /**
     * OPCION 1
     *
     * Muestra los cursos con plazas libres, el valor total por curso y la suma
     * de todos ellos
     *
     * @param conexion conexion de la base de datos
     * @throws SQLException excepcion sin controlar sql
     */
    private static void mostrarCursosDisponibles(Connection conexion) throws SQLException {
        System.out.println("Cursos disponibles: ");
        System.out.println("Id curso\tNombre curso\t\tPrecio\tPlazas\tValor total");

        String sql = "SELECT idCurso, nombreCurso, precio, plazas "
                + "FROM cursos";

        double valorTotalPlazas = 0.0;

        try ( Statement st = conexion.createStatement();  ResultSet rs = st.executeQuery(sql)) {
            while (rs.next()) {
                int idArticulo = rs.getInt("idCurso");
                String nombreArticulo = rs.getString("nombreCurso");
                double precio = rs.getDouble("precio");
                int plazas = rs.getInt("plazas");
                System.out.println(
                        idArticulo + "\t\t" + nombreArticulo + "\t\t" + precio + "\t" + plazas + "\t" + (precio * plazas));
                valorTotalPlazas += precio * plazas;
            }
        }
        System.out.printf("Valor total de las plazas: %.2f%n", valorTotalPlazas);
    }

    /**
     * OPCION 2
     *
     * Permite realizar una matricula
     *
     * @param conexion conexion de la base de datos
     * @param s scanner para pedir los datos del pedido
     */
    private static void realizarMatricula(Connection conexion, Scanner s) {
        System.out.println("Realizar matricula");
        boolean seguir = true;
        String nombreAlumno = "";
        int idAlumno = 0;
        Set<Integer> cursosSeleccionados = new HashSet<>();

        String sqlConsultaAlumno = "SELECT nombre FROM alumnos WHERE idAlumno = ?";
        String sqlConsultaCurso = "SELECT idCurso, nombreCurso, precio, plazas FROM cursos WHERE idCurso = ?";

        try {
            conexion.setAutoCommit(false);
            int idMatricula = maxIdMatricula(conexion);

            try (PreparedStatement ps = conexion.prepareStatement(sqlConsultaAlumno)) {
                while (true) {
                    System.out.print("Identificador del alumno: ");
                    idAlumno = pideEntero(s);
                    ps.setInt(1, idAlumno);

                    try (ResultSet rs = ps.executeQuery()) {
                        if (!rs.next()) {
                            System.out.println("El alumno indicado no existe.");
                            continue;
                        }
                        nombreAlumno = rs.getString("nombre");
                    }
                    System.out.println("Alumno encontrado: " + nombreAlumno);
                    break;
                }
            }

            try (PreparedStatement ps = conexion.prepareStatement(sqlConsultaCurso)) {
                while (seguir) {
                    System.out.print("Identificador del curso: ");
                    int idCurso = pideEntero(s);

                    if (cursosSeleccionados.contains(idCurso)) {
                        System.out.println("El alumno ya está matriculado en ese curso dentro de esta matrícula.");
                    } else {
                        ps.setInt(1, idCurso);
                        try (ResultSet rs = ps.executeQuery()) {
                            if (!rs.next()) {
                                System.out.println("El curso indicado no existe.");
                                continue;
                            }

                            String nombreCurso = rs.getString("nombreCurso");
                            int precio = rs.getInt("precio");
                            int plazas = rs.getInt("plazas");

                            System.out.println("Curso encontrado: " + nombreCurso);
                            System.out.println("Plazas: " + plazas);
                            System.out.println("Precio: " + precio);

                            if (plazas == 0) {
                                System.out.println("No quedan plazas disponibles en el curso '" + nombreCurso + "'");
                            } else {
                                int cantidadPlazasRestantes = plazas - 1;

                                generarMatricula(idMatricula, idAlumno, precio, conexion);
                                generarLineaMatricula(idMatricula, idCurso, precio, conexion);
                                retirarPlaza(idCurso, cantidadPlazasRestantes, conexion);
                                cursosSeleccionados.add(idCurso);
                            }
                        }
                    }

                    System.out.println("Para matricular en otro curso pulsa 'S'");
                    String otro = s.nextLine().trim();

                    if (!otro.equalsIgnoreCase("s")) {
                        seguir = false;
                        if (cursosSeleccionados.isEmpty()) {
                            conexion.rollback();
                            System.out.println("No se ha seleccionado ningún curso. Matrícula cancelada.");
                        } else {
                            conexion.commit();
                            System.out.println("Matricula realizada correctamente. Número de matrícula: " + idMatricula);
                        }
                    }
                }
            }
        } catch (SQLException e) {
            System.out.println("Error al realizar la matricula: " + e.getMessage());
            if (conexion != null) {
                try {
                    conexion.rollback();
                    System.out.println("Transacción deshecha (rollback).");
                } catch (SQLException sqle) {
                    System.out.println("Error en rollback: " + sqle.getMessage());
                }
            }
        } finally {
            if (conexion != null) {
                try {
                    conexion.setAutoCommit(true);
                } catch (SQLException e) {
                    System.err.println("Error al restaurar autoCommit: " + e.getMessage());
                }
            }
        }
    }

    /**
     * Consigue el id maximo de las matriculas
     *
     * @param conexion conexion de la base de datos
     * @throws SQLException excepcion sql
     * @return numero entero que representa el siguiente id disponible
     */
    public static int maxIdMatricula(Connection conexion) throws SQLException {
        int id = 1;
        String sql = "SELECT MAX(idMatricula) AS id FROM matriculas";

        try ( Statement stmt = conexion.createStatement();  ResultSet rs = stmt.executeQuery(sql)) {
            if (rs.next()) {
                id = rs.getInt("id") + 1;
            }
        }
        return id;
    }

    /**
     * Genera una linea de matricula tras confirmar las plazas disponibles
     *
     * @param idMatricula id de la matricula
     * @param idCurso id del curso
     * @param precio precio del curso
     * @param conexion conexion de la base de datos
     * @throws SQLException excepcion sql
     */
    public static void generarLineaMatricula(int idMatricula, int idCurso, int precio, Connection conexion) throws SQLException {
        String sql = "INSERT INTO lineas_matricula VALUES (?, ?, ?)";

        try ( PreparedStatement ps = conexion.prepareStatement(sql)) {
            ps.setInt(1, idMatricula);
            ps.setInt(2, idCurso);
            ps.setInt(3, precio);

            int filas = ps.executeUpdate();
            System.out.printf("%d filas actualizadas en lineas_matriculas%n", filas);
        }
    }

    /**
     * Modifica las plazas en los cursos tras generar la línea de la matricula
     *
     * @param idCurso id del curso
     * @param plazas nuevas plazas restantes
     * @param conexion conexion de la base de datos
     * @throws SQLException excepcion sql
     */
    public static void retirarPlaza(int idCurso, int plazas, Connection conexion) throws SQLException {
        String sql = "UPDATE cursos SET plazas = ? WHERE idCurso = ?";

        try ( PreparedStatement ps = conexion.prepareStatement(sql)) {
            ps.setInt(1, plazas);
            ps.setInt(2, idCurso);

            int filas = ps.executeUpdate();
            System.out.printf("%d filas actualizadas en cursos%n", filas);
        }
    }

    /**
     * Genera la matricula
     *
     * @param idAlumno id del alumno
     * @param total
     * @param conexion conexion de la base de datos
     * @throws SQLException excepcion sql
     */
    public static void generarMatricula(int idMatricula, int idAlumno, int total, Connection conexion)
            throws SQLException {
        String sql = "INSERT INTO matriculas (idMatricula, idAlumno, fechaMatricula, total) VALUES (?, ?, ?, ?) "
                + "ON DUPLICATE KEY UPDATE total = total + ?";

        try ( PreparedStatement ps = conexion.prepareStatement(sql)) {
            Date fecha = Date.valueOf(LocalDate.now());

            ps.setInt(1, idMatricula);
            ps.setInt(2, idAlumno);
            ps.setDate(3, fecha);
            ps.setInt(4, total);
            ps.setInt(5, total);

            int filas = ps.executeUpdate();
            System.out.printf("%d filas actualizadas en matriculas%n", filas);
        }
    }

    /**
     * OPCION 3
     *
     * Permite consultar una matrícula
     *
     * @param conexion conexion de la base de datos
     * @param s scanner para pedir el id de la matricula
     * @throws SQLException excepcion sin controlar sql
     */
    private static void consultarMatricula(Connection conexion, Scanner s) throws SQLException {
        System.out.print("Introduce el id de la matrícula que quieres consultar: ");
        int idMatricula = pideEntero(s);

        String sqlMatricula = "SELECT l.idCurso, c.nombreCurso, l.precio, m.fechaMatricula, m.total, a.nombre "
                + "FROM matriculas m "
                + "JOIN alumnos a ON m.idAlumno = a.idAlumno "
                + "JOIN lineas_matricula l ON m.idMatricula = l.idMatricula "
                + "JOIN cursos c ON c.idCurso = l.idCurso "
                + "WHERE m.idMatricula = ?";

        Date fechaMatricula = null;
        String nombreAlumno = "";
        int precioTotal = 0;

        try (PreparedStatement ps = conexion.prepareStatement(sqlMatricula)) {
            ps.setInt(1, idMatricula);

            try (ResultSet rs = ps.executeQuery()) {
                if (!rs.isBeforeFirst()) {
                    System.out.println("No existe ninguna matrícula con el ID " + idMatricula + ".");
                    return;
                }

                System.out.println("Resumen de matrícula:");
                System.out.println("idMatricula\tidCurso\tnombreCurso\tprecio");
                System.out.println("=================================================================");

                while (rs.next()) {
                    int idCurso = rs.getInt("idCurso");
                    String nombreCurso = rs.getString("nombreCurso");
                    int precio = rs.getInt("precio");
                    fechaMatricula = rs.getDate("fechaMatricula");
                    nombreAlumno = rs.getString("nombre");
                    precioTotal = rs.getInt("total");

                    System.out.printf("%d\t\t%d\t%s\t%d%n",
                            idMatricula, idCurso, nombreCurso, precio);
                }
            }
        }

        System.out.println("=================================================================");
        System.out.println("Alumno: " + nombreAlumno);
        System.out.println("Fecha de la matrícula: " + fechaMatricula + " // Total: " + precioTotal);
    }

    /**
     * Metodo que pide un int mediante scanner
     *
     * @param s scanner para pedir el id del pedido
     * @return numero entero resultado de la peticion
     */
    public static int pideEntero(Scanner s) {
        while (true) {
            try {
                int num = Integer.parseInt(s.nextLine());

                return num;
            } catch (NumberFormatException e) {
                System.out.println("Error: Introduzca una opción.");
            }
        }
    }

}
