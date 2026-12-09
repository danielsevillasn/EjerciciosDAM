package Ejercicio7a7;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.net.Socket;

public class ClienteB {

	public static void main(String[] args) {
		String mensaje = "";
		try(Socket conexion = new Socket("127.0.0.1",7777)){
			BufferedReader br = new BufferedReader(new InputStreamReader(conexion.getInputStream()));
			do {				
				mensaje = br.readLine();
				if (mensaje != null) {
					System.out.println(mensaje);
				}
			} while (mensaje != null && !mensaje.equalsIgnoreCase("FIN"));
		}catch (IOException e) {
			System.out.println("Error en la conexion");
		}
		System.out.println("Terminando conexion...");

	}

}
