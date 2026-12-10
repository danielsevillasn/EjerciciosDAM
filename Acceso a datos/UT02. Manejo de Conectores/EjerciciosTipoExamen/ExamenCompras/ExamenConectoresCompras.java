package EjerciciosTipoExamen.ExamenCompras;

import java.sql.*;
import java.time.LocalDate;
import java.util.Scanner;

public class ExamenConectoresCompras {

    private static final String URL = "jdbc:mysql://localhost/compras2025";
    private static final String USER = "root";
    private static final String PASS = "";

    public static void main(String[] args) {
        boolean salir = false;
        try (Scanner s = new Scanner(System.in)) {
            while (!salir) {
                try (Connection conexion = DriverManager.getConnection(URL, USER, PASS)) {
                    System.out.println("----------------------------------------------------");
                    System.out.println("Gestión de compras");
                    System.out.println("----------------------------------------------------");
                    System.out.println("1. Muestra los artículos disponibles, su stock y valor total del stock");
                    System.out.println("2. Realizar un pedido");
                    System.out.println("3. Consultar un pedido y su envío");
                    System.out.println("4. Consultar los metadatos de la base de datos");
                    System.out.println("5. Salir");
                    System.out.println("----------------------------------------------------");
                    System.out.print("Ingrese una opción (1-5): ");

                    String opcion = s.nextLine().trim();

                    switch (opcion) {
                        case "1":
                            mostrarArticulosDisponibles(conexion);
                            break;
                        case "2":
                            realizarPedido(conexion, s);
                            break;
                        case "3":
                            consultarPedidoYEnvio(conexion, s);
                            break;
                        case "4":
                            mostrarMetadatosBaseDeDatos(conexion);
                            break;
                        case "5":
                            System.out.println("Saliendo...");
                            salir = true;
                            break;
                        default:
                            System.out.println("Tienes que ingresar una opción disponible (1-5).");
                    }
                } catch (SQLException e) {
                    System.err.println("Error de conexión con la base de datos: " + e.getMessage());
                }
            }
        }
    }

    /**
     * OPCION 1
     * Muestra los artículos disponibles en la base de datos, su stock y valor total
     * del stock
     * 
     * @param conexion conexion de la base de datos
     * @throws SQLException excepcion sin controlar sql
     */
    private static void mostrarArticulosDisponibles(Connection conexion) throws SQLException {
        System.out.println("Artículos disponibles: ");
        System.out.println("Id articulo\tNombre articulo\tPrecio\tStock\tPrecio total");

        String sql = "SELECT a.idArticulo, a.nombreArticulo, a.precio, i.stock "
                + "FROM articulos a JOIN inventario i ON a.idArticulo = i.idArticulo ";

        double valorTotalStock = 0.0;

        try (Statement st = conexion.createStatement();
                ResultSet rs = st.executeQuery(sql)) {
            while (rs.next()) {
                int idArticulo = rs.getInt("idArticulo");
                String nombreArticulo = rs.getString("nombreArticulo");
                double precio = rs.getDouble("precio");
                int stock = rs.getInt("stock");
                System.out.println(
                        idArticulo + "\t" + nombreArticulo + "\t" + precio + "\t" + stock + "\t" + (precio * stock));
                valorTotalStock += precio * stock;
            }
        }
        System.out.printf("Valor total del stock: %.2f%n", valorTotalStock);
    }

    /**
     * OPCION 2
     * 
     * Permite realizar un pedido, que implica insertar registros en las tablas
     * "pedidos" y "envios", además de modificar el stock de los artículos en la
     * tabla "inventario"
     * 
     * @param conexion conexion de la base de datos
     * @param s        scanner para pedir los datos del pedido
     */
    private static void realizarPedido(Connection conexion, Scanner s) {
        System.out.println("Realizar pedido");
        boolean seguir = true;
        double precioTotal = 0.0;

        String sqlConsulta = "SELECT a.idArticulo, a.nombreArticulo, a.precio, i.stock "
                + "FROM articulos a INNER JOIN inventario i ON a.idArticulo = i.idArticulo "
                + "WHERE a.idArticulo = ?";

        try {
            conexion.setAutoCommit(false);
            int idPedido = maxIdPedido(conexion);

            try (PreparedStatement ps = conexion.prepareStatement(sqlConsulta)) {
                while (seguir) {
                    System.out.print("Identificador del articulo a comprar: ");
                    int idArticulo = pideNum(s);
                    System.out.print("Cantidad: ");
                    int cantidad = pideNum(s);

                    if (cantidad <= 0) {
                        System.out.println("La cantidad debe ser mayor que 0.");
                        continue;
                    }

                    ps.setInt(1, idArticulo);
                    try (ResultSet rs = ps.executeQuery()) {
                        if (!rs.next()) {
                            System.out.println("El artículo indicado no existe.");
                            continue;
                        }

                        String nombre = rs.getString("nombreArticulo");
                        int stock = rs.getInt("stock");
                        double precio = rs.getDouble("precio");

                        System.out.println("Articulo encontrado: " + nombre);
                        System.out.println("Stock: " + stock);
                        System.out.println("Precio: " + precio);

                        if (cantidad > stock) {
                            System.out.println(
                                    "La cantidad solicitada (" + cantidad + ") es superior al stock disponible (" + stock + ")");
                            continue;
                        }

                        precioTotal += precio * cantidad;
                        int cantRes = stock - cantidad;

                        generarPedido(idArticulo, cantidad, conexion, idPedido);
                        retirarStock(idArticulo, cantRes, conexion);
                    }

                    System.out.println("Para comprar otro articulo pulsa 'S'");
                    String otro = s.nextLine().trim();

                    if (!otro.equalsIgnoreCase("s")) {
                        seguir = false;
                        generarEnvio(conexion, idPedido, precioTotal);
                        conexion.commit();
                        System.out.println("Pedido realizado correctamente con ID: " + idPedido);
                    }
                }
            }
        } catch (SQLException e) {
            System.err.println("Error al realizar el pedido: " + e.getMessage());
            if (conexion != null) {
                try {
                    conexion.rollback();
                    System.out.println("Transacción deshecha (rollback).");
                } catch (SQLException sqle) {
                    System.err.println("Error en rollback: " + sqle.getMessage());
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
     * Consigue el id maximo de los pedidos
     * 
     * @param conexion conexion de la base de datos
     * @throws SQLException excepcion sql
     * @return numero entero que representa el siguiente id disponible
     */
    public static int maxIdPedido(Connection conexion) throws SQLException {
        int id = 1;
        String sql = "SELECT MAX(idPedido) AS id FROM pedidos";

        try (Statement stmt = conexion.createStatement();
             ResultSet rs = stmt.executeQuery(sql)) {
            if (rs.next()) {
                id = rs.getInt("id") + 1;
            }
        }
        return id;
    }

    /**
     * Genera o actualiza una línea de pedido tras seleccionar el artículo y la cantidad
     * 
     * @param idArticulo id del artículo
     * @param cantidad   unidades compradas
     * @param conexion   conexion de la base de datos
     * @param idPedido   id del pedido actual
     * @throws SQLException excepcion sql
     */
    public static void generarPedido(int idArticulo, int cantidad, Connection conexion, int idPedido)
            throws SQLException {
        String sql = "INSERT INTO pedidos VALUES (?, ?, ?, ?) "
                + "ON DUPLICATE KEY UPDATE cantidad = cantidad + ?";

        try (PreparedStatement ps = conexion.prepareStatement(sql)) {
            Date fecha = Date.valueOf(LocalDate.now());

            ps.setInt(1, idPedido);
            ps.setInt(2, idArticulo);
            ps.setInt(3, cantidad);
            ps.setDate(4, fecha);
            ps.setInt(5, cantidad);

            int filas = ps.executeUpdate();
            System.out.printf("%d filas actualizadas en pedidos%n", filas);
        }
    }

    /**
     * Modifica el stock en inventario tras generar la línea de pedido
     * 
     * @param idArticulo id del artículo
     * @param cantidad   nuevo stock restante
     * @param conexion   conexion de la base de datos
     * @throws SQLException excepcion sql
     */
    public static void retirarStock(int idArticulo, int cantidad, Connection conexion) throws SQLException {
        String sql = "UPDATE inventario SET stock = ? WHERE idArticulo = ?";

        try (PreparedStatement ps = conexion.prepareStatement(sql)) {
            ps.setInt(1, cantidad);
            ps.setInt(2, idArticulo);

            int filas = ps.executeUpdate();
            System.out.printf("%d filas actualizadas en inventario%n", filas);
        }
    }

    /**
     * Genera un envio tras confirmar todos los artículos del pedido
     * 
     * @param conexion conexion de la base de datos
     * @param idPedido id del pedido
     * @param precio   importe total del pedido
     * @throws SQLException excepcion sql
     */
    public static void generarEnvio(Connection conexion, int idPedido, double precio) throws SQLException {
        String sql = "INSERT INTO envios VALUES (?, ?, ?, ?)";

        try (PreparedStatement ps = conexion.prepareStatement(sql)) {
            Date fecha = Date.valueOf(LocalDate.now());

            ps.setInt(1, idPedido);
            ps.setDate(2, fecha);
            ps.setDouble(3, precio);
            ps.setString(4, "Envío generado");

            int filas = ps.executeUpdate();
            System.out.printf("%d filas actualizadas en envios%n", filas);
        }
    }

    /**
     * OPCION 3
     * 
     * Permite ver el pedido y el envío generado. Se solicita el id del pedido a
     * consultar
     * 
     * @param conexion conexion de la base de datos
     * @param s        scanner para pedir el id del pedido
     * @throws SQLException excepcion sin controlar sql
     */
    private static void consultarPedidoYEnvio(Connection conexion, Scanner s) throws SQLException {
        System.out.print("Introduce el id del pedido que quieres consultar: ");
        int idPedido = pideNum(s);

        String sqlPedido = "SELECT p.idArticulo, a.nombreArticulo, a.precio, p.cantidad "
                + "FROM pedidos p JOIN articulos a ON p.idArticulo = a.idArticulo "
                + "WHERE p.idPedido = ?";

        String sqlEnvio = "SELECT fechaEnvio, precioTotal "
                + "FROM envios WHERE idPedido = ?";

        try (PreparedStatement psPedido = conexion.prepareStatement(sqlPedido);
                PreparedStatement psEnvio = conexion.prepareStatement(sqlEnvio)) {

            psPedido.setInt(1, idPedido);

            try (ResultSet rs = psPedido.executeQuery()) {
                if (!rs.isBeforeFirst()) {
                    System.out.println("No existe ningún pedido con el ID " + idPedido + ".");
                    return;
                }

                System.out.println("Id pedido\tId articulo\tNombre articulo\tPrecio\tCantidad");
                System.out.println("-----------------------------------------------------------------");

                while (rs.next()) {
                    int idArticulo = rs.getInt("idArticulo");
                    String nombreArticulo = rs.getString("nombreArticulo");
                    double precio = rs.getDouble("precio");
                    int cantidad = rs.getInt("cantidad");

                    System.out.printf("%d\t\t%d\t\t%s\t%.2f\t%d%n",
                            idPedido, idArticulo, nombreArticulo, precio, cantidad);
                }
            }

            psEnvio.setInt(1, idPedido);

            try (ResultSet rsEnvio = psEnvio.executeQuery()) {
                if (rsEnvio.next()) {
                    Date fechaEnvio = rsEnvio.getDate("fechaEnvio");
                    double totalFactura = rsEnvio.getDouble("precioTotal");

                    System.out.println("Resumen de pedidos:");
                    System.out.printf("Fecha de envío: %s // Total factura: %.2f%n",
                            fechaEnvio, totalFactura);
                } else {
                    System.out.println("No se ha encontrado registro de envío para este pedido.");
                }
            }
        }
    }

    /**
     * OPCION 4
     * 
     * Permite consultar solo los metadatos de la base de datos compra2025 (cuatro
     * tablas y sus campos)
     * 
     * @param conexion conexion de la base de datos
     * @throws SQLException excepcion sin controlar sql
     */
    private static void mostrarMetadatosBaseDeDatos(Connection conexion) throws SQLException {
        DatabaseMetaData dbmd = conexion.getMetaData();
        String catalogo = conexion.getCatalog();

        System.out.println("INFORMACIÓN SOBRE LA BASE DE DATOS:");
        System.out.println("Nombre  : " + dbmd.getDatabaseProductName());
        System.out.println("Driver  : " + dbmd.getDriverName());
        System.out.println("URL     : " + dbmd.getURL());
        System.out.println("Usuario : " + dbmd.getUserName());

        String[] tipos = { "TABLE" };
        try (ResultSet tablas = dbmd.getTables(catalogo, null, null, tipos)) {
            while (tablas.next()) {
                String nombreTabla = tablas.getString("TABLE_NAME");
                System.out.printf("%nTABLE Catalogo: %s, Esquema: %s, Nombre: %s%n",
                        tablas.getString("TABLE_CAT"),
                        tablas.getString("TABLE_SCHEM"),
                        nombreTabla);

                try (ResultSet cols = dbmd.getColumns(catalogo, null, nombreTabla, null)) {
                    while (cols.next()) {
                        System.out.printf("  Columna: %s, Tipo: %s, Tamaño: %d, ¿Puede ser Nula?: %s%n",
                                cols.getString("COLUMN_NAME"),
                                cols.getString("TYPE_NAME"),
                                cols.getInt("COLUMN_SIZE"),
                                cols.getString("IS_NULLABLE"));
                    }
                }
            }
        }
    }

    /**
     * Metodo que pide un int mediante scanner
     * 
     * @param s scanner para pedir el id del pedido
     * @return numero entero resultado de la peticion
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
}
