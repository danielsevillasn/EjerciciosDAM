package Ejercicio7a4;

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
		int nAleatorio = (int) (Math.random() * 101);
		int numeroRecibido = 0;
		int intentos = 0;

		try {
			ServerSocket servidor = new ServerSocket(4444);

			System.out.println("Esperando a que se conecte un concursante...");
			Socket conexion = servidor.accept();

			System.out.println("Concursante " + conexion.toString() + " conectado");

			BufferedReader br = new BufferedReader(new InputStreamReader(conexion.getInputStream()));
			bw = new BufferedWriter(new OutputStreamWriter(conexion.getOutputStream()));

			mandarMensaje("Adivina el numero aleatorio del 0 al 100 que estoy pensando: ");

			while (true) {
				intentos++;
				try {
					numeroRecibido = Integer.parseInt(br.readLine().trim());

					if (numeroRecibido == nAleatorio) {
						mandarMensaje("Has acertado!");
						break;
					} else if (nAleatorio > numeroRecibido) {
						mandarMensaje("El numero ingresado es menor que el que he pensado");
					} else {
						mandarMensaje("El numero ingresado es mayor que el que he pensado");
					}
				} catch (NumberFormatException e) {
					mandarMensaje("El mensaje introducido no es un numero");
				}
				mandarMensaje("CONTINUA");
			}
			mandarMensaje("FIN");
			mandarMensaje("El numero de intentos realizados para acertarlo es de: " + intentos);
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
