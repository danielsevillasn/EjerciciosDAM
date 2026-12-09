package Ejercicio7a7;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.OutputStreamWriter;
import java.net.Socket;
import java.util.Scanner;

public class ClienteA {
	private static BufferedWriter bw;
	public static void main(String[] args) {
		Scanner s = new Scanner(System.in);
		String mensaje = "";
		
		try(Socket conexion = new Socket("127.0.0.1",7777)){
			bw = new BufferedWriter(new OutputStreamWriter(conexion.getOutputStream()));
			do {				
				System.out.print("Escriba un mensaje que quieras enviar al cliente b: ");
				mensaje = s.nextLine();
				mandarMensaje(mensaje);
			} while (!mensaje.equalsIgnoreCase("FIN"));
		}catch (IOException e) {
			System.out.println("Error de conexion");
		}
		s.close();
		System.out.println("Terminando conexion...");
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
