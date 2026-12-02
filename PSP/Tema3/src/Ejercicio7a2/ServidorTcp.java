package Ejercicio7a2;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.net.ServerSocket;
import java.net.Socket;

public class ServidorTcp {

	public static void main(String[] args) {
		ServerSocket servidor = null;
		String[] frutas = {"manzana","pera","platano","sandia","mandarina"};
		int aciertos = 0;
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
			
			bw.write("Adivina las 5 frutas escogidas:");
			bw.newLine();
			bw.flush();
			
			for(int i = 1;i <= 3;i++) {
				acertado = false;
				mensajeRecibido = br.readLine().trim().toLowerCase();
				for(int j = 0;j<frutas.length;j++) {
					if (mensajeRecibido.equalsIgnoreCase(frutas[j])) {
						acertado = true;
						frutas[j] = "";
						break;
					}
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
			conexion.close();
			servidor.close();
		} catch (IOException e) {
			e.printStackTrace();
		}

	}

}
