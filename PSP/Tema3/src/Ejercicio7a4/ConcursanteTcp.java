package Ejercicio7a4;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.net.Socket;
import java.util.Scanner;

public class ConcursanteTcp {
	
	public static void main(String[] args) {
		String mensajeRecibido = "";
		Scanner s = new Scanner(System.in);
		String estado = "";
		Socket conexion = null;
		
		try {
			conexion = new Socket("127.0.0.1",4444);
			BufferedWriter bw = new BufferedWriter(new OutputStreamWriter(conexion.getOutputStream()));
			BufferedReader br = new BufferedReader(new InputStreamReader(conexion.getInputStream()));
			
			System.out.println(br.readLine());
			while (true) {
				bw.write(s.nextLine());
				bw.newLine();
				bw.flush();
				
				mensajeRecibido = br.readLine();
				estado = br.readLine();
				System.out.println(mensajeRecibido);
				if (estado.equalsIgnoreCase("FIN")) {
					break;
				}
			}
			System.out.println(br.readLine());
			s.close();
			br.close();
			bw.close();
			conexion.close();
		} catch (IOException e) {
			System.out.println(e.getMessage());
		}
	}

}
