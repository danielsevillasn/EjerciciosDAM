package Ejercicio7a6;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.net.ServerSocket;
import java.net.Socket;
import java.util.ArrayList;
import java.util.List;

public class CentroControl {

	public static void main(String[] args) {
		List<String> mensajesCorrecto = new ArrayList<>();
		List<String> mensajesFicticios = new ArrayList<>();
		String mensaje = "";
		
		try(ServerSocket servidor = new ServerSocket(6666)){
			System.out.println("Esperando a la conexion de un submarino...");
			Socket conexion = servidor.accept();
			
			System.out.println("Conexion establecida con: "+conexion.toString());
			
			BufferedReader br = new BufferedReader(new InputStreamReader(conexion.getInputStream()));
			BufferedWriter bw = new BufferedWriter(new OutputStreamWriter(conexion.getOutputStream()));
			
			while ((mensaje = br.readLine()) != null && !mensaje.equalsIgnoreCase("FIN")){
				if(mensaje.toLowerCase().contains("m")) {
					mensajesCorrecto.add(mensaje);
				}else {
					mensajesFicticios.add(mensaje);
				}
			}
			bw.write("Mensajes correctos: ");
			System.out.println("Mensajes correctos: ");
			bw.newLine();
			bw.flush();
			
			for (String mensajeCorrecto : mensajesCorrecto) {
				System.out.println(mensajeCorrecto);
				bw.write(mensajeCorrecto);
				bw.newLine();
				bw.flush();
			}
			
			bw.write("Mensajes ficticios: ");
			System.out.println("Mensajes ficticios: ");
			bw.newLine();
			bw.flush();
			
			for (String mensajeFicticio : mensajesFicticios) {
				System.out.println(mensajeFicticio);
				bw.write(mensajeFicticio);
				bw.newLine();
				bw.flush();
			}
			
			bw.write("FIN");
			bw.newLine();
			bw.flush();
			
			conexion.close();
		}catch (IOException e) {
			System.out.println("Error de conexion");
		}
		System.out.println("Terminando conexion...");
	}

}
