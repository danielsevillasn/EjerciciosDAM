package Ejercicio7a5;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.net.Socket;
import java.util.Scanner;

public class ClienteTcp {
	
	public static void main(String[] args) {
		Socket conexion = null;
		String[] productos = {"Anaconda ; 100","Pera ; 5","Macarrones ; 10","Arbol ; 20","Bici ; 100"};
		
		try {
			conexion = new Socket("127.0.0.1",5555);
			BufferedWriter bw = new BufferedWriter(new OutputStreamWriter(conexion.getOutputStream()));
			BufferedReader br = new BufferedReader(new InputStreamReader(conexion.getInputStream()));
			
			System.out.println(br.readLine());
			for (String producto : productos) {
				bw.write(producto);
				bw.newLine();
				bw.flush();
			}
			
			System.out.println(br.readLine());
			br.close();
			bw.close();
			conexion.close();
		} catch (IOException e) {
			System.out.println(e.getMessage());
		}
	}

}
