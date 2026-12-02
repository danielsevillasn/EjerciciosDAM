package Ejercicio7a5;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.net.ServerSocket;
import java.net.Socket;

public class ServidorTcp {
	private static BufferedWriter bw = null;

	public static void main(String[] args) {
		String[] productos = new String[5];

		try {
			ServerSocket servidor = new ServerSocket(5555);

			System.out.println("Esperando a que se conecte un cliente...");
			Socket conexion = servidor.accept();

			System.out.println("Cliente " + conexion.toString() + " conectado");

			BufferedReader br = new BufferedReader(new InputStreamReader(conexion.getInputStream()));
			bw = new BufferedWriter(new OutputStreamWriter(conexion.getOutputStream()));

			mandarMensaje("--Ingresa 5 productos de tal manera que cada mensaje se vea asi: (nombre ; importe)--");

			for(int i = 0; i<productos.length;i++) {
				productos[i] = br.readLine();
			}
			
			Double totalFactura = 0.0;
			for (String producto : productos) {
				String[] divisionProducto = producto.split(";");
				String nombreProducto = divisionProducto[0].trim();
				Double importeProducto = Double.parseDouble(divisionProducto[1].trim());
				
				if(nombreProducto.toUpperCase().startsWith("A")) {
					importeProducto += importeProducto * 0.1;
				}else {
					importeProducto += importeProducto * 0.21;
				}
				totalFactura += importeProducto;
			}
			mandarMensaje("El importe total de la factura es de: "+String.format("%.2f", totalFactura));
			
			System.out.println("Cerrando conexion, concurso terminado");
			bw.close();
			br.close();
			conexion.close();
			servidor.close();

		} catch (IOException e) {
			System.out.println(e.getMessage());
		}

	}

	/**
	 * Metodo que manda un mensaje al remitente cuando el buffered writer esta
	 * instanciado
	 * 
	 * @param mensaje Cadena que quieres mandar al remitente
	 * @throws IOException Excepcion que se lanza cuando no es correcto el stream
	 *                     del buffered
	 */
	private static void mandarMensaje(String mensaje) throws IOException {
		if (bw != null) {
			bw.write(mensaje.trim());
			bw.newLine();
			bw.flush();
		}
	}

}
