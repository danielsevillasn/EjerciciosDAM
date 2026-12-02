package Ejercicio7a2;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.net.Socket;
import java.util.Scanner;

public class ClienteTcp {
	private static Scanner s = new Scanner(System.in);

	public static void main(String[] args) {
		String mensaje = "";
		String mensajeRecibido = "";
		String estado = "";
		
		try {
			Socket cliente = new Socket("127.0.0.1", 2222);
			BufferedReader br = new BufferedReader(new InputStreamReader(cliente.getInputStream()));
			BufferedWriter bw = new BufferedWriter(new OutputStreamWriter(cliente.getOutputStream()));
			
			mensajeRecibido = br.readLine();
			System.out.println(mensajeRecibido);
			
			while (true) {
				mensaje = pedirMensaje();
				bw.write(mensaje);
				bw.newLine();
				bw.flush();

				estado = br.readLine();
				mensajeRecibido = br.readLine();
				System.out.println(mensajeRecibido);
				if (estado.equalsIgnoreCase("fin")) {
					break;
				}
			}
			System.out.println(br.readLine());
			
			cliente.close();
		} catch (IOException e) {
			e.printStackTrace();
		}
	}
	
	private static String pedirMensaje() {
		System.out.print("Ingrese una fruta para enviarlo al servidor: ");
		String resultado = s.nextLine().trim();
		return resultado;
	}

}
