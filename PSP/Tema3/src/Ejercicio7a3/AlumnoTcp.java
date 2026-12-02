package Ejercicio7a3;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.net.Socket;
import java.util.Scanner;

public class AlumnoTcp {
	private static Scanner s = new Scanner(System.in);

	public static void main(String[] args) {
		String mensaje = "";
		String mensajeRecibido = "";
		String estado = "";
		
		try {
			Socket cliente = new Socket("127.0.0.1", 2222);
			BufferedReader br = new BufferedReader(new InputStreamReader(cliente.getInputStream()));
			BufferedWriter bw = new BufferedWriter(new OutputStreamWriter(cliente.getOutputStream()));
			
			
			while (true) {
				mensajeRecibido = br.readLine();
				System.out.println(mensajeRecibido);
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
			
			br.close();
			bw.close();
			cliente.close();
		} catch (IOException e) {
			e.printStackTrace();
		}
	}
	
	private static String pedirMensaje() {
		System.out.print("> ");
		String resultado = s.nextLine().trim();
		return resultado;
	}

}
