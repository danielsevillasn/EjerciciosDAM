package Ejercicio7a6;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.net.Socket;

public class Submarino {
	private static BufferedWriter bw;

	public static void main(String[] args) {
		String [] mensajes = {"vamos al norte", "vamos al sur","yendo al sur","yendo al norte","mas al sur","giro al sur","no nos movemos", "sin avanzar"};
		int aleatorio = 0;
		String mensaje = "";
		
		try(Socket conexion = new Socket("127.0.0.1",6666)) {
			bw = new BufferedWriter(new OutputStreamWriter(conexion.getOutputStream()));
			BufferedReader br = new BufferedReader(new InputStreamReader(conexion.getInputStream()));
			
			for (int i = 0; i<10;i++) {
				aleatorio = aleatorio(0,mensajes.length);
				mandarMensaje(mensajes[aleatorio]);
				Thread.sleep(200);
			}
			mandarMensaje("FIN");
			
			while ((mensaje = br.readLine()) != null && !mensaje.equalsIgnoreCase("FIN")){
				System.out.println(mensaje);
			}
			
		} catch (IOException e) {
			System.out.println("Error de conexion");
		}catch (InterruptedException e) {
			System.out.println("Secuencia interrumpida");
		}
		System.out.println("Terminando conexion...");
	}
	
	/**
	 * Metodo que crea un numero aleatorio segun el maximo y el minimo que se le pase por parametro
	 * 
	 * @param min numero minimo
	 * @param max numero maximo
	 * @return numero aleatorio
	 */
	private static int aleatorio(int min, int max) {
		return (int)(Math.random()*(max-min)+min);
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