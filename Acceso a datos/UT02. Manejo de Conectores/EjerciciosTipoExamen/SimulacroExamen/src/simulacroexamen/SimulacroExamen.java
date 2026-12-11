package simulacroexamen;

import java.sql.*;
import java.util.Scanner;

/**
 * Simulacro de Examen - Gestión de la base de datos 'carreras'.
 */
public class SimulacroExamen {

    private static final String URL = "jdbc:mysql://localhost/carreras";
    private static final String USER = "root";
    private static final String PASS = "";

    public static void main(String[] args) {
        boolean salir = false;

        try (Scanner s = new Scanner(System.in);
             Connection conexion = DriverManager.getConnection(URL, USER, PASS)) {

            while (!salir) {
                System.out.println("\n--- MENÚ CARRERAS ---");
                System.out.println("1. Mostrar información sobre la BD y sus tablas");
                System.out.println("2. Mostrar todos los registros de carreras");
                System.out.println("3. Mostrar todos los registros de las inscripciones de las carreras");
                System.out.println("4. Mostrar la información de un participante inscrito por código de inscripción");
                System.out.println("5. Insertar una carrera con parámetros leídos por consola");
                System.out.println("6. Borrar una carrera por su nombre (avisando si tiene inscritos)");
                System.out.println("7. Actualizar la fecha de una carrera");
                System.out.println("8. Salir");
                System.out.print("Ingrese una opción (1-8): ");

                String opcion = s.nextLine().trim();

                switch (opcion) {
                    case "1":
                        mostrarInfoBD(conexion, s);
                        break;
                    case "2":
                        mostrarCarreras(conexion);
                        break;
                    case "3":
                        mostrarInscripciones(conexion);
                        break;
                    case "4":
                        mostrarInscripcionPorCodigo(conexion, s);
                        break;
                    case "5":
                        insertarCarrera(conexion, s);
                        break;
                    case "6":
                        borrarCarreraPorNombre(conexion, s);
                        break;
                    case "7":
                        actualizarFechaCarrera(conexion, s);
                        break;
                    case "8":
                        System.out.println("Saliendo...");
                        salir = true;
                        break;
                    default:
                        System.out.println("Tienes que ingresar una opción disponible (1-8).");
                }
            }
        } catch (SQLException e) {
            System.err.println("Error de conexión con la base de datos: " + e.getMessage());
        }
    }

    private static void mostrarInfoBD(Connection conexion, Scanner s) {
        try {
            DatabaseMetaData dbmd = conexion.getMetaData();
            String catalogo = conexion.getCatalog();

            System.out.println("\nINFORMACIÓN SOBRE LA BASE DE DATOS:");
            System.out.println("===================================");
            System.out.printf("Producto : %s%n", dbmd.getDatabaseProductName());
            System.out.printf("Driver   : %s%n", dbmd.getDriverName());
            System.out.printf("URL      : %s%n", dbmd.getURL());
            System.out.printf("Usuario  : %s%n", dbmd.getUserName());

            System.out.println("\nTABLAS DE LA BASE DE DATOS '" + catalogo + "':");
            String[] tipos = {"TABLE", "VIEW"};
            try (ResultSet resul = dbmd.getTables(catalogo, null, null, tipos)) {
                while (resul.next()) {
                    System.out.printf("Tipo: %s - Catálogo: %s, Nombre: %s%n",
                            resul.getString("TABLE_TYPE"),
                            resul.getString("TABLE_CAT"),
                            resul.getString("TABLE_NAME"));
                }
            }

            System.out.print("\nIntroduce el nombre de una tabla para ver sus columnas (o Enter para omitir): ");
            String tabla = s.nextLine().trim();
            if (!tabla.isEmpty()) {
                try (ResultSet cols = dbmd.getColumns(catalogo, null, tabla, null)) {
                    boolean encontrada = false;
                    while (cols.next()) {
                        encontrada = true;
                        System.out.printf("  Columna: %s | Tipo: %s(%d) | Nula: %s%n",
                                cols.getString("COLUMN_NAME"),
                                cols.getString("TYPE_NAME"),
                                cols.getInt("COLUMN_SIZE"),
                                cols.getString("IS_NULLABLE"));
                    }
                    if (!encontrada) {
                        System.out.println("No se encontraron columnas para la tabla '" + tabla + "'.");
                    }
                }
            }
        } catch (SQLException e) {
            System.err.println("Error al obtener metadatos: " + e.getMessage());
        }
    }

    private static void mostrarCarreras(Connection conexion) {
        String sql = "SELECT id_carrera, nom_carrera, fecha_carrera, kilometros, max_participantes FROM carrera";
        System.out.println();
        try (Statement sentencia = conexion.createStatement();
             ResultSet resul = sentencia.executeQuery(sql)) {
            boolean hayDatos = false;
            while (resul.next()) {
                hayDatos = true;
                System.out.printf("%d ; %s ; %s ; %d ; %d%n",
                        resul.getInt(1),
                        resul.getString(2),
                        resul.getDate(3),
                        resul.getInt(4),
                        resul.getInt(5));
            }
            if (!hayDatos) {
                System.out.println("No hay carreras registradas.");
            }
        } catch (SQLException e) {
            System.err.println("Error al listar carreras: " + e.getMessage());
        }
    }

    private static void mostrarInscripciones(Connection conexion) {
        String sql = "SELECT i.id_inscripcion, i.nom_usuario, i.id_carrera, i.fecha_nacimiento, "
                + "i.categoria, i.dorsal, c.nom_carrera "
                + "FROM inscripcion i JOIN carrera c ON i.id_carrera = c.id_carrera";
        System.out.println();
        try (Statement sentencia = conexion.createStatement();
             ResultSet resul = sentencia.executeQuery(sql)) {
            boolean hayDatos = false;
            while (resul.next()) {
                hayDatos = true;
                System.out.printf("%d ; %s ; %d ; %s ; %s ; %d ; %s%n",
                        resul.getInt(1),
                        resul.getString(2),
                        resul.getInt(3),
                        resul.getDate(4),
                        resul.getString(5),
                        resul.getInt(6),
                        resul.getString(7));
            }
            if (!hayDatos) {
                System.out.println("No hay inscripciones registradas.");
            }
        } catch (SQLException e) {
            System.err.println("Error al listar inscripciones: " + e.getMessage());
        }
    }

    private static void mostrarInscripcionPorCodigo(Connection conexion, Scanner s) {
        System.out.print("\nIntroduce el código de inscripción (id_inscripcion): ");
        int inscripcionEscogida;
        try {
            inscripcionEscogida = Integer.parseInt(s.nextLine().trim());
        } catch (NumberFormatException e) {
            System.out.println("Código de inscripción no válido.");
            return;
        }

        String sql = "SELECT nom_usuario, id_carrera, fecha_nacimiento, categoria, dorsal "
                + "FROM inscripcion WHERE id_inscripcion = ?";
        try (PreparedStatement ps = conexion.prepareStatement(sql)) {
            ps.setInt(1, inscripcionEscogida);
            try (ResultSet rs = ps.executeQuery()) {
                if (!rs.next()) {
                    System.out.println("La inscripción " + inscripcionEscogida + " no existe.");
                    return;
                }
                System.out.printf("%s ; %d ; %s ; %s ; %d%n",
                        rs.getString(1),
                        rs.getInt(2),
                        rs.getDate(3),
                        rs.getString(4),
                        rs.getInt(5));
            }
        } catch (SQLException e) {
            System.err.println("Error al consultar inscripción: " + e.getMessage());
        }
    }

    private static void insertarCarrera(Connection conexion, Scanner s) {
        try {
            System.out.print("\nId de la carrera: ");
            int idCarrera = Integer.parseInt(s.nextLine().trim());

            System.out.print("Nombre de la carrera: ");
            String nomCarrera = s.nextLine().trim();
            if (nomCarrera.isEmpty()) {
                System.out.println("El nombre de la carrera no puede estar vacío.");
                return;
            }

            Date fechaCarrera;
            while (true) {
                try {
                    System.out.print("Fecha de la carrera (YYYY-MM-DD): ");
                    fechaCarrera = Date.valueOf(s.nextLine().trim());
                    break;
                } catch (IllegalArgumentException e) {
                    System.out.println("Formato de fecha incorrecto. Usa YYYY-MM-DD (ej. 2026-05-15).");
                }
            }

            System.out.print("Kilómetros de la carrera: ");
            int kilometros = Integer.parseInt(s.nextLine().trim());

            System.out.print("Participantes máximos de la carrera: ");
            int maxParticipantes = Integer.parseInt(s.nextLine().trim());

            String sql = "INSERT INTO carrera (id_carrera, nom_carrera, fecha_carrera, kilometros, max_participantes) "
                    + "VALUES (?, ?, ?, ?, ?)";
            try (PreparedStatement ps = conexion.prepareStatement(sql)) {
                ps.setInt(1, idCarrera);
                ps.setString(2, nomCarrera);
                ps.setDate(3, fechaCarrera);
                ps.setInt(4, kilometros);
                ps.setInt(5, maxParticipantes);

                int filas = ps.executeUpdate();
                if (filas == 1) {
                    System.out.println("FILA INSERTADA correctamente.");
                }
            }
        } catch (NumberFormatException e) {
            System.out.println("Error: debes introducir un número entero válido.");
        } catch (SQLException e) {
            System.err.println("No se pudo insertar la carrera: " + e.getMessage());
        }
    }

    private static void borrarCarreraPorNombre(Connection conexion, Scanner s) {
        System.out.print("\nIntroduce el nombre de la carrera a borrar: ");
        String nomCarrera = s.nextLine().trim();
        if (nomCarrera.isEmpty()) {
            System.out.println("El nombre de la carrera no puede estar vacío.");
            return;
        }

        String sqlBuscar = "SELECT id_carrera FROM carrera WHERE nom_carrera = ?";
        String sqlContarInscritos = "SELECT COUNT(*) FROM inscripcion WHERE id_carrera = ?";
        String sqlBorrar = "DELETE FROM carrera WHERE id_carrera = ?";

        try (PreparedStatement psBuscar = conexion.prepareStatement(sqlBuscar)) {
            psBuscar.setString(1, nomCarrera);
            try (ResultSet rs = psBuscar.executeQuery()) {
                if (!rs.next()) {
                    System.out.println("No existe ninguna carrera con el nombre '" + nomCarrera + "'.");
                    return;
                }
                int idCarrera = rs.getInt("id_carrera");

                try (PreparedStatement psContar = conexion.prepareStatement(sqlContarInscritos)) {
                    psContar.setInt(1, idCarrera);
                    try (ResultSet rsCount = psContar.executeQuery()) {
                        if (rsCount.next() && rsCount.getInt(1) > 0) {
                            System.out.println("No se puede borrar la carrera '" + nomCarrera
                                    + "' porque tiene " + rsCount.getInt(1) + " participante(s) inscrito(s).");
                            return;
                        }
                    }
                }

                try (PreparedStatement psBorrar = conexion.prepareStatement(sqlBorrar)) {
                    psBorrar.setInt(1, idCarrera);
                    int filas = psBorrar.executeUpdate();
                    if (filas > 0) {
                        System.out.println("Carrera '" + nomCarrera + "' (ID " + idCarrera + ") eliminada correctamente.");
                    }
                }
            }
        } catch (SQLException e) {
            System.err.println("Error al borrar la carrera: " + e.getMessage());
        }
    }

    private static void actualizarFechaCarrera(Connection conexion, Scanner s) {
        try {
            System.out.print("\nIntroduce el ID de la carrera a actualizar: ");
            int idCarrera = Integer.parseInt(s.nextLine().trim());

            System.out.print("Dame la nueva fecha (YYYY-MM-DD): ");
            Date fecha = Date.valueOf(s.nextLine().trim());

            String sql = "UPDATE carrera SET fecha_carrera = ? WHERE id_carrera = ?";
            try (PreparedStatement ps = conexion.prepareStatement(sql)) {
                ps.setDate(1, fecha);
                ps.setInt(2, idCarrera);
                int filas = ps.executeUpdate();
                if (filas == 0) {
                    System.out.println("No existe ninguna carrera con ID " + idCarrera + ".");
                } else {
                    System.out.println("Carrera " + idCarrera + " actualizada. Filas cambiadas: " + filas);
                }
            }
        } catch (NumberFormatException e) {
            System.out.println("ID de carrera no válido.");
        } catch (IllegalArgumentException e) {
            System.out.println("Has ingresado la fecha mal, tiene que tener este formato: (YYYY-MM-DD).");
        } catch (SQLException e) {
            System.err.println("Error al actualizar la carrera: " + e.getMessage());
        }
    }
}
