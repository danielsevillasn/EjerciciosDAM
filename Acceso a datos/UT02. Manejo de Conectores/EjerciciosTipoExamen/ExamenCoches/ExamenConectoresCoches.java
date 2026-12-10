package EjerciciosTipoExamen.ExamenCoches;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileNotFoundException;
import java.io.FileReader;
import java.io.IOException;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.SQLException;
import java.sql.Statement;
import java.sql.ResultSet;
import java.sql.PreparedStatement;
import java.sql.Date;
import java.time.LocalDate;
import java.util.Scanner;

/**
 * Aplicación de gestión de alquiler de coches mediante JDBC y MySQL
 *
 * @author profesor
 */
public class ExamenConectoresCoches {

    /**
     * Método principal que gestiona la conexión a la base de datos y el menú de
     * opciones
     *
     * @param args argumentos de la línea de comandos
     */
    public static void main(String[] args) {
        try {
            Connection con = DriverManager.getConnection("jdbc:mysql://localhost/?allowMultiQueries=true",
                    "root", "");
            Scanner s = new Scanner(System.in);

            boolean salir = false;

            while (!salir) {
                System.out.println("---------------------------------------");
                System.out.println("Gestión de alquileres");
                System.out.println("---------------------------------------");
                System.out.println("0. Ejecuta el script de carga");
                System.out.println("1. Muestra los coches alquilados");
                System.out.println("2. Muestra los coches disponibles");
                System.out.println("3. Alquila un coche");
                System.out.println("4. Alta de cliente");
                System.out.println("5. Muestra los clientes");
                System.out.println("6. Salir");
                System.out.println("---------------------------------------");
                System.out.print("Introduzca opción: ");
                int op = pideNum(s);

                switch (op) {
                    case 0:
                        ejecutaScript(con);
                        break;
                    case 1:
                        muestraCochesAlquilados(con);
                        break;
                    case 2:
                        muestraCochesDisponibles(con);
                        break;
                    case 3:
                        alquilarCoche(con, s);
                        break;
                    case 4:
                        altaCliente(con, s);
                        break;
                    case 5:
                        muestraClientes(con);
                        break;
                    case 6:
                        System.out.println("Fin del programa");
                        salir = true;
                        break;
                    default:
                        System.out.println("Opción no valida.");
                }
            }

            con.close();
            s.close();
        } catch (SQLException e) {
            System.out.println("Error: " + e.getMessage());
        }
    }

    /**
     * Método que pide un número entero mediante Scanner controlando errores de
     * formato
     *
     * @param s scanner para leer la entrada del usuario
     * @return número entero introducido por el usuario
     */
    public static int pideNum(Scanner s) {
        while (true) {
            try {
                int num = Integer.parseInt(s.nextLine());

                return num;
            } catch (NumberFormatException e) {
                System.out.println("Error: Introduzca una opción.");
            }
        }
    }

    /**
     * OPCION 0
     *
     * Lee y ejecuta el script SQL para crear y cargar los datos iniciales de la
     * base de datos
     *
     * @param con conexión a la base de datos
     */
    public static void ejecutaScript(Connection con) {
        File scriptFile = new File("src/practicaexamencoches/coches.sql");
        StringBuilder stringBuilder = new StringBuilder();

        try (BufferedReader entrada = new BufferedReader(new FileReader(scriptFile))) {
            String linea;
            while ((linea = entrada.readLine()) != null) {
                stringBuilder.append(linea).append("\n");
            }
        } catch (FileNotFoundException e) {
            System.out.println("Error: No se encuentra el archivo SQL en " + scriptFile.getPath());
            return;
        } catch (IOException e) {
            System.out.println("Error en la lectura del script: " + e.getMessage());
            return;
        }

        try (Statement stmt = con.createStatement()) {
            stmt.execute(stringBuilder.toString());
            System.out.println("Script ejecutado con éxito.");
        } catch (SQLException e) {
            System.out.println("Error al ejecutar el script: " + e.getMessage());
        }
    }

    /**
     * OPCION 1
     *
     * Muestra los coches que están actualmente alquilados (fechaDevolucion IS NULL)
     *
     * @param con conexión a la base de datos
     */
    public static void muestraCochesAlquilados(Connection con) {
        System.out.println("---------------------------------------");
        System.out.printf("%-15s , %-20s , %-20s , %-10s%n", "CodigoCoche", "marca", "modelo", "precioDía");
        System.out.println("---------------------------------------");

        try {
            String sql = "SELECT a.codigoCoche, c.marca, c.modelo, c.precioDia "
                    + "FROM alquileres a INNER JOIN coches c ON a.codigoCoche = c.codigo "
                    + "WHERE a.fechaDevolucion IS NULL";
            Statement stmt = con.createStatement();
            ResultSet rs = stmt.executeQuery(sql);

            while (rs.next()) {
                int codigo = rs.getInt("codigoCoche");
                String marca = rs.getString("marca");
                String modelo = rs.getString("modelo");
                float precio = rs.getFloat("precioDia");

                System.out.printf("%-15d , %-20s , %-20s , %-10.2f%n", codigo, marca, modelo, precio);
            }
            System.out.println("---------------------------------------");

            stmt.close();
            rs.close();
        } catch (SQLException e) {
            System.out.println("Error al mostrar los alquilados: " + e.getMessage());
        }
    }

    /**
     * OPCION 2
     *
     * Muestra los coches disponibles para alquilar (aquellos que no tienen un
     * alquiler activo)
     *
     * @param con conexión a la base de datos
     */
    public static void muestraCochesDisponibles(Connection con) {
        System.out.println("---------------------------------------");
        System.out.printf("%-15s , %-20s , %-20s , %-10s%n", "CodigoCoche", "marca", "modelo", "precioDía");
        System.out.println("---------------------------------------");

        try {
            String sql = "SELECT c.codigo, c.marca, c.modelo, c.precioDia "
                    + "FROM coches c "
                    + "WHERE c.codigo NOT IN ( "
                    + "SELECT codigoCoche FROM alquileres WHERE fechaDevolucion IS NULL)";
            Statement stmt = con.createStatement();
            ResultSet rs = stmt.executeQuery(sql);

            while (rs.next()) {
                int codigo = rs.getInt("codigo");
                String marca = rs.getString("marca");
                String modelo = rs.getString("modelo");
                float precio = rs.getFloat("precioDia");

                System.out.printf("%-15d , %-20s , %-20s , %-10.2f%n", codigo, marca, modelo, precio);
            }
            System.out.println("---------------------------------------");

            stmt.close();
            rs.close();
        } catch (SQLException e) {
            System.out.println("Error al mostrar los disponibles: " + e.getMessage());
        }
    }

    /**
     * OPCION 3
     *
     * Gestiona el proceso transaccional de alquiler de un coche, comprobando su
     * existencia y disponibilidad, verificando el cliente, registrando el
     * alquiler y sumando 10 puntos al cliente
     *
     * @param con conexión a la base de datos
     * @param s   scanner para solicitar el código del coche y el DNI del cliente
     */
    public static void alquilarCoche(Connection con, Scanner s) {
        System.out.print("Introduce el código del coche a alquilar: ");
        int codigo = pideNum(s);

        if (!existeCoche(con, codigo) || !disponibleCoche(con, codigo)) {
            return;
        }

        System.out.print("Introduce el DNI del cliente: ");
        String dni = s.nextLine().trim();

        if (!existeCliente(con, dni)) {
            return;
        }

        String sql = "INSERT INTO alquileres (codigoCoche, fechaAlquiler, dni, fechaDevolucion) VALUES (?, ?, ?, ?)";
        String sql2 = "UPDATE clientes SET puntos = puntos + 10 WHERE dni = ?";

        try {
            con.setAutoCommit(false);

            try (PreparedStatement ps = con.prepareStatement(sql);
                    PreparedStatement ps2 = con.prepareStatement(sql2)) {

                ps.setInt(1, codigo);
                ps.setDate(2, Date.valueOf(LocalDate.now()));
                ps.setString(3, dni);
                ps.setNull(4, java.sql.Types.DATE);
                int res = ps.executeUpdate();
                System.out.println("Alquiler insertado, resultado: " + res);

                ps2.setString(1, dni);
                res = ps2.executeUpdate();
                System.out.println("Puntos del cliente actualizados, resultado: " + res);

                con.commit();
            }
        } catch (SQLException e) {
            try {
                con.rollback();
            } catch (SQLException sqle) {
                System.out.println("Error en rollback: " + sqle.getMessage());
            }
            System.out.println("Error alquilando un coche: " + e.getMessage());
        } finally {
            try {
                con.setAutoCommit(true);
            } catch (SQLException e) {
                System.out.println("Error al restaurar autoCommit: " + e.getMessage());
            }
        }
    }

    /**
     * Comprueba si existe un coche en la base de datos a partir de su código
     *
     * @param con    conexión a la base de datos
     * @param codigo identificador del coche
     * @return true si el coche existe, false en caso contrario
     */
    public static boolean existeCoche(Connection con, int codigo) {
        boolean existe = false;

        try {
            String sql = "SELECT * FROM coches WHERE codigo = ?";
            PreparedStatement ps = con.prepareStatement(sql);
            ps.setInt(1, codigo);
            ResultSet rs = ps.executeQuery();

            if (!rs.next()) {
                System.out.println("El coche indicado no existe.");
            } else {
                System.out.println("El coche indicado existe.");
                existe = true;
            }

            ps.close();
            rs.close();
        } catch (SQLException e) {
            System.out.println("Error al comprobar si el coche existe: " + e.getMessage());
        }

        return existe;
    }

    /**
     * Comprueba si un coche está disponible verificando que no tenga alquileres
     * sin fecha de devolución
     *
     * @param con    conexión a la base de datos
     * @param codigo identificador del coche
     * @return true si el coche está disponible, false si está alquilado
     */
    public static boolean disponibleCoche(Connection con, int codigo) {
        boolean disponible = true;

        try {
            String sql = "SELECT fechaDevolucion FROM alquileres WHERE codigoCoche = ?";
            PreparedStatement ps = con.prepareStatement(sql);
            ps.setInt(1, codigo);
            ResultSet rs = ps.executeQuery();

            if (!rs.next()) {
                System.out.println("El coche indicado no presenta alquileres pasados.");
                return disponible;
            }

            do {
                if (rs.getDate("fechaDevolucion") == null) {
                    System.out.println("El coche indicado no esta disponible.");
                    disponible = false;
                    break;
                }
            } while (rs.next());

            ps.close();
            rs.close();
        } catch (SQLException e) {
            System.out.println("Error al comprobar si el coche esta disponible: " + e.getMessage());
        }

        return disponible;
    }

    /**
     * Comprueba si un cliente está registrado en la tabla clientes mediante su DNI
     *
     * @param con conexión a la base de datos
     * @param dni DNI del cliente a buscar
     * @return true si el cliente existe, false en caso contrario
     */
    public static boolean existeCliente(Connection con, String dni) {
        boolean existe = true;

        try {
            String sql = "SELECT * FROM clientes WHERE dni = ?";
            PreparedStatement ps = con.prepareStatement(sql);
            ps.setString(1, dni);
            ResultSet rs = ps.executeQuery();

            if (!rs.next()) {
                System.out.println("El cliente indicado no existe.");
                existe = false;
            }

            ps.close();
            rs.close();
        } catch (SQLException e) {
            System.out.println("Error al comprobar si el cliente existe: " + e.getMessage());
        }

        return existe;
    }

    /**
     * OPCION 4
     *
     * Da de alta a un nuevo cliente tras comprobar que el DNI es válido y no está
     * registrado previamente
     *
     * @param con conexión a la base de datos
     * @param s   scanner para solicitar DNI, nombre y dirección del cliente
     */
    public static void altaCliente(Connection con, Scanner s) {
        System.out.print("Introduce el DNI del cliente (9 caracteres): ");
        String dni = s.nextLine().trim();

        if (dni.isEmpty() || dni.length() > 9) {
            System.out.println("DNI no válido. Debe tener entre 1 y 9 caracteres.");
            return;
        }

        // Comprobación silenciosa para no imprimir "El cliente indicado no existe"
        String sqlCheck = "SELECT 1 FROM clientes WHERE dni = ?";
        try (PreparedStatement psCheck = con.prepareStatement(sqlCheck)) {
            psCheck.setString(1, dni);
            try (ResultSet rs = psCheck.executeQuery()) {
                if (rs.next()) {
                    System.out.println("El DNI indicado ya está dado de alta.");
                    return;
                }
            }
        } catch (SQLException e) {
            System.out.println("Error al comprobar el DNI: " + e.getMessage());
            return;
        }

        System.out.print("Introduce el nombre del cliente: ");
        String nombre = s.nextLine().trim();
        System.out.print("Introduce la dirección del cliente: ");
        String direccion = s.nextLine().trim();

        String sql = "INSERT INTO clientes (dni, nombre, domicilio, puntos) VALUES (?, ?, ?, 0)";

        try {
            con.setAutoCommit(false);

            try (PreparedStatement ps = con.prepareStatement(sql)) {
                ps.setString(1, dni);
                ps.setString(2, nombre);
                ps.setString(3, direccion);

                int filas = ps.executeUpdate();
                con.commit();
                System.out.println("Cliente dado de alta con éxito, resultado: " + filas);
            }
        } catch (SQLException e) {
            try {
                con.rollback();
            } catch (SQLException sqle) {
                System.out.println("Error en rollback: " + sqle.getMessage());
            }
            System.out.println("Error dando de alta el cliente: " + e.getMessage());
        } finally {
            try {
                con.setAutoCommit(true);
            } catch (SQLException e) {
                System.out.println("Error al restaurar autoCommit: " + e.getMessage());
            }
        }
    }

    /**
     * OPCION 5
     *
     * Muestra por consola el listado completo de clientes dados de alta
     *
     * @param con conexión a la base de datos
     */
    public static void muestraClientes(Connection con) {
        System.out.println("---------------------------------------");
        System.out.printf("%-15s , %-25s , %-25s%n", "DNI", "Nombre", "Dirección");
        System.out.println("---------------------------------------");

        try {
            String sql = "SELECT dni, nombre, domicilio FROM clientes";
            Statement stmt = con.createStatement();
            ResultSet rs = stmt.executeQuery(sql);

            while (rs.next()) {
                String dni = rs.getString("dni");
                String nombre = rs.getString("nombre");
                String direccion = rs.getString("domicilio");

                System.out.printf("%-15s , %-25s , %-25s%n", dni, nombre, direccion);
            }

            System.out.println("---------------------------------------");

            stmt.close();
            rs.close();
        } catch (SQLException e) {
            System.out.println("Error mostrando los clientes: " + e.getMessage());
        }
    }

}