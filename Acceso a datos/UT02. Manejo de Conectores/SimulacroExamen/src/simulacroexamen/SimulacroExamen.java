/*
 * Click nbfs://nbhost/SystemFileSystem/Templates/Licenses/license-default.txt to change this license
 * Click nbfs://nbhost/SystemFileSystem/Templates/Classes/Main.java to edit this template
 */
package simulacroexamen;

import java.sql.*;
import java.util.Scanner;

/**
 *
 * @author profesor
 */
public class SimulacroExamen {

    /**
     * @param args the command line arguments
     */
    public static void main(String[] args) {
        Boolean salir = false;
        Scanner s = new Scanner(System.in);
        String opcion = "";
        Connection conexion = null;
        String sql = "";
        PreparedStatement ps = null;
        Statement sentencia = null;
        int id_carreraSeleccionado = 0;

        try {
            conexion = DriverManager.getConnection("jdbc:mysql://localhost/carreras", "root", "");

            while (!salir) {
                System.out.println("1. Mostrar y pedir información sobre las tablas de la base de datos");
                System.out.println("2. Mostrar de todos los registros de carreras");
                System.out.println("3. Mostrar de todos los registros de las inscripciones de las carreras");
                System.out.println("4. Mostrar la información de un participante inscrito, pasando el código de la inscripción por parámetro.");
                System.out.println("5. Insertar una carrera cuyos valores se pasan como parámetros después de leerlos por consola.");
                System.out.println("6. Borrar una carrera pasando por parámetro su nombre. Si hay inscritos no se podrá borrar y se avisará de ello.");
                System.out.println("7. Actualizar la fecha de una carrera, leyendo la nueva fecha por pantalla.");
                System.out.println("8. Salir");
                System.out.print("Ingrese una opcion (1/7): ");
                opcion = s.nextLine();

                switch (opcion) {
                    case "1":
                        System.out.println();
                        DatabaseMetaData dbmd = conexion.getMetaData();

                        ResultSet resul = null;
                        String nombre = dbmd.getDatabaseProductName();
                        String driver = dbmd.getDriverName();
                        String url = dbmd.getURL();
                        String usuario = dbmd.getUserName();
                        System.out.println("INFORMACIÓN SOBRE LAS TABLAS DE LA BASE DE DATOS:");
                        resul = dbmd.getTables(null, null, null, null);
                        while (resul.next()) {
                            String catalogo = resul.getString(1);
                            String esquema = resul.getString(2);
                            String tabla = resul.getString(3);
                            String tipo = resul.getString(4);
                            System.out.printf("Tipo: %s - Catalogo: %s, Esquema: %s, Nombre: %s %n", tipo, catalogo, esquema, tabla);
                        }

                        break;
                    case "2":
                        System.out.println();
                        sql = "SELECT id_carrera, nom_carrera, fecha_carrera, kilometros, max_participantes FROM carrera";
                        sentencia = conexion.createStatement();
                        resul = sentencia.executeQuery(sql);
                        while (resul.next()) {
                            System.out.print(resul.getInt(1) + " ; " + resul.getString(2) + " ; " + resul.getDate(3) + " ; " + resul.getInt(4) + " ; " + resul.getInt(5) + "\n");
                        }

                        break;
                    case "3":
                        System.out.println();
                        sql = "SELECT i.id_inscripcion, i.nom_usuario, i.id_carrera, i.fecha_nacimiento, i.categoria, i.dorsal, c.nom_carrera FROM inscripcion i JOIN carrera c ON i.id_carrera = c.id_carrera";
                        sentencia = conexion.createStatement();
                        resul = sentencia.executeQuery(sql);
                        while (resul.next()) {
                            System.out.print(resul.getInt(1) + " ; " + resul.getString(2) + " ; " + resul.getInt(3) + " ; " + resul.getDate(4) + " ; " + resul.getString(5) + " ; " + resul.getInt(6)+ " ; " + resul.getString(7) + "\n");
                        }

                        break;
                    case "4":
                        System.out.println();
                        sql = "SELECT nom_usuario, id_carrera, fecha_nacimiento, categoria, dorsal FROM inscripcion WHERE id_inscripcion = ?";
                        ps = conexion.prepareStatement(sql);
                        int inscripcionEscogida = 1;
                        ps.setInt(1, inscripcionEscogida);
                        try ( ResultSet rsDept = ps.executeQuery()) {
                            if (!rsDept.next()) {
                                System.out.println("La inscripcion " + inscripcionEscogida + " no existe.");
                                return;
                            }
                            System.out.println(rsDept.getString(1) + " ; " + rsDept.getInt(2) + " ; " + rsDept.getDate(3) + " ; " + rsDept.getString(4) + " ; " + rsDept.getInt(5));
                        }

                        break;
                    case "5":
                        System.out.println();

                        System.out.print("Id de la carrera:");
                        int id_carrera = s.nextInt();

                        s.nextLine();
                        System.out.print("Nombre de la carrera:");
                        String nom_carrera = s.nextLine();
                        Date fecha_carrera = null;
                        while (true) {
                            try {
                                System.out.print("Fecha de la carrera:");
                                fecha_carrera = Date.valueOf(s.nextLine());
                                break;
                            } catch (IllegalArgumentException e) {
                                System.out.println("Has ingresado la fecha mal, tiene que tener este formato: (año-mes-dia)\n");
                            }
                        }

                        System.out.print("Kilometros de la carrera:");
                        int kilometros = s.nextInt();

                        System.out.print("Participantes maximos de la carrera:");
                        int max_participantes = s.nextInt();

                        sql = String.format("INSERT INTO carrera VALUES (" + id_carrera + ",'" + nom_carrera + "','" + fecha_carrera + "'," + kilometros + "," + max_participantes + ")");

                        sentencia = conexion.createStatement();
                        int filas = sentencia.executeUpdate(sql);
                        if (filas == 1) {
                            System.out.println("FILA INSERTADA\n");
                        }
                        break;
                    case "6":
                        System.out.println();

                        id_carreraSeleccionado = 2;
                        sql = String.format("DELETE FROM carrera WHERE id_carrera = " + id_carreraSeleccionado);

                        sentencia = conexion.createStatement();
                        if (sentencia.execute(sql)) {
                            System.out.println("No se ha podido eliminar la carrera seleccionada");
                        } else {
                            System.out.println("Carrera " + id_carreraSeleccionado + " eliminada");
                        }
                        break;
                    case "7":
                        try {
                        System.out.println();
                        id_carreraSeleccionado = 1;
                        sql = "UPDATE carrera SET fecha_carrera = ? WHERE id_carrera = " + id_carreraSeleccionado;
                        System.out.print("Dame la nueva fecha que quieras ingresar: ");
                        Date fecha = Date.valueOf(s.nextLine().trim());
                        ps = conexion.prepareStatement(sql);
                        ps.setDate(1, fecha);
                        filas = ps.executeUpdate();
                        System.out.println("Carrera " + id_carreraSeleccionado + " -> Filas cambiadas: " + filas);
                    } catch (IllegalArgumentException e) {
                        System.out.println("Has ingresado la fecha mal, tiene que tener este formato: (año-mes-dia)\n");
                    }

                    break;
                    case "8":
                        System.out.println("Saliendo...");
                        salir = true;
                        break;
                    default:
                        System.out.println("Tienes que ingresar una opcion disponible");
                }
            }
        } catch (SQLException e) {
            e.printStackTrace();
        }

    }
}
