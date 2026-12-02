package Ejercicio7a3;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.net.ServerSocket;
import java.net.Socket;

public class ExaminadorTcp {

	public static void main(String[] args) {
		ServerSocket servidor = null;
		String[] preguntas = {
				"Elementos de los que esta compuesto un byte",
				"Nombre del metodo que inicia un programa java",
				"Interfaz de la que hereda ArrayList",
				"Tipo primitivo para almacenar un entero lo mas grande posible",
				"Clase para arrancar un servidor de sockets",
				"Tipo de sockets que no pierden la conexion"
				};
		String[] respuestas = {
				"bit",
				"main",
				"List",
				"long",
				"ServerSocket",
				"TCP"
				};
		int aciertos = 0;
		int nPregunta = 0;
		boolean acertado = false;
		Socket conexion = null;
		try {
			servidor = new ServerSocket(2222);

			System.out.println("Esperando conexion con el cliente");
			conexion = servidor.accept();

			System.out.println("Cliente conectado, " + conexion.getChannel() + ", " + conexion.getPort() + ", "
					+ conexion.toString());

			String mensajeRecibido = "";
			BufferedReader br = null;
			BufferedWriter bw = null;
			br = new BufferedReader(new InputStreamReader(conexion.getInputStream()));
			bw = new BufferedWriter(new OutputStreamWriter(conexion.getOutputStream()));
			
			
			for(int i = 1;i <= 3;i++) {
				nPregunta = (int)(Math.random()*preguntas.length);
				bw.write(preguntas[nPregunta]);
				bw.newLine();
				bw.flush();
				acertado = false;
				mensajeRecibido = br.readLine().trim().toLowerCase();
				if (mensajeRecibido.equalsIgnoreCase(respuestas[nPregunta])) {
					acertado = true;
				}
				if (i == 3) {
					bw.write("fin");
					bw.newLine();
					bw.flush();
				}else {
					bw.write("continua");
					bw.newLine();
					bw.flush();
				}
				if(!acertado){
					bw.write("Has fallado");
					bw.newLine();
					bw.flush();
				}else {
					aciertos++;
					bw.write("Has acertado!");
					bw.newLine();
					bw.flush();
				}
			}
			bw.write("El numero de aciertos es de: ("+aciertos+"/3)");
			bw.newLine();
			bw.flush();
			bw.close();
			br.close();
			conexion.close();
			servidor.close();
		} catch (IOException e) {
			e.printStackTrace();
		}

	}

}
