package Ejercicio7a7;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.net.ServerSocket;
import java.net.Socket;

public class ServidorTcp {

	public static void main(String[] args) {
		String mensaje = "";
		try(ServerSocket servidor = new ServerSocket(7777)){
			System.out.println("Esperando a la conexion del primer cliente...");
			Socket conexionA = servidor.accept();
			
			System.out.println("Esperando a la conexion del segundo cliente...");
			Socket conexionB = servidor.accept();
			
			BufferedReader br = new BufferedReader(new InputStreamReader(conexionA.getInputStream()));
			BufferedWriter bw = new BufferedWriter(new OutputStreamWriter(conexionB.getOutputStream()));
			
			
			while ((mensaje = br.readLine()) != null) {
				if(!mensaje.equalsIgnoreCase("FIN")) {
					String[] cadenasMensaje = mensaje.split(" ");
					StringBuilder sb = new StringBuilder();
					for (String cadena : cadenasMensaje) {
						sb.append(censurarPalabra(cadena)+" ");
					}
					bw.write(sb.toString().trim());
					bw.newLine();
					bw.flush();
				}else {
					bw.write("FIN");
					bw.newLine();
					bw.flush();
					break;
				}
			}
			conexionA.close();
			conexionB.close();
			
		}catch (IOException e) {
			System.out.println("Error en la conexion");
		}
		System.out.println("Terminando conexion");

	}
	
	private static String censurarPalabra(String token) {
		int inicio = 0;
		int fin = token.length() - 1;

		// Avanzamos mientras haya signos al principio (ej. '¿', '¡')
		while (inicio <= fin && !Character.isLetterOrDigit(token.charAt(inicio))) {
			inicio++;
		}

		// Retrocedemos mientras haya signos al final (ej. ',', '?', '!')
		while (fin >= inicio && !Character.isLetterOrDigit(token.charAt(fin))) {
			fin--;
		}

		// Extraemos las partes
		String prefijo = token.substring(0, inicio);
		String palabra = token.substring(inicio, fin + 1);
		String sufijo = token.substring(fin + 1);

		// Comprobamos solo la longitud de la palabra real
		if (!palabra.isEmpty() && palabra.length() < 4) {
			return prefijo + "****" + sufijo;
		}
		return token;
	}

}
