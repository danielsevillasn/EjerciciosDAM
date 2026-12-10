package com.example.persistenciaficherointerno;

import android.os.Bundle;
import android.util.Log;
import android.view.View;
import android.widget.Toast;

import androidx.activity.EdgeToEdge;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;

import com.example.persistenciaficherointerno.databinding.ActivityMainBinding;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;

public class MainActivity extends AppCompatActivity {
    ActivityMainBinding binding;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        EdgeToEdge.enable(this);
        binding = ActivityMainBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        ViewCompat.setOnApplyWindowInsetsListener(binding.main, (v, insets) -> {
            Insets systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars());
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom);
            return insets;
        });

        // Nombre de fichero por defecto al iniciar
        binding.etNombreFichero.setText("Datos.txt");

        // Intentar cargar fichero inicial por defecto
        cargarFichero("Datos.txt");

        // Evento para GUARDAR
        binding.btnGuardar.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String nombreFichero = binding.etNombreFichero.getText().toString().trim();
                if (nombreFichero.isEmpty()) {
                    Toast.makeText(getApplicationContext(), "Introduce un nombre de fichero", Toast.LENGTH_SHORT).show();
                    return;
                }
                guardarFichero(nombreFichero, binding.etTextoFichero.getText().toString());
            }
        });

        // Evento para CARGAR
        binding.btnCargar.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                String nombreFichero = binding.etNombreFichero.getText().toString().trim();
                if (nombreFichero.isEmpty()) {
                    Toast.makeText(getApplicationContext(), "Introduce un nombre de fichero", Toast.LENGTH_SHORT).show();
                    return;
                }
                cargarFichero(nombreFichero);
            }
        });
    }

    private void cargarFichero(String nombreFichero) {
        File fichero = new File(getFilesDir(), nombreFichero);
        if (!fichero.exists()) {
            binding.etTextoFichero.setText("");
            binding.tvRuta.setText(fichero.getAbsolutePath());
            Toast.makeText(getApplicationContext(), "El fichero '" + nombreFichero + "' no existe", Toast.LENGTH_SHORT).show();
            return;
        }

        try {
            InputStreamReader is = new InputStreamReader(new FileInputStream(fichero));
            BufferedReader br = new BufferedReader(is);
            String linea = "";
            StringBuilder todo = new StringBuilder();
            while ((linea = br.readLine()) != null) {
                todo.append(linea).append("\n");
            }
            br.close();
            is.close();

            binding.etTextoFichero.setText(todo.toString());
            binding.tvRuta.setText(fichero.getAbsolutePath());
            Toast.makeText(getApplicationContext(), "Fichero '" + nombreFichero + "' cargado", Toast.LENGTH_SHORT).show();
        } catch (IOException e) {
            Toast.makeText(getApplicationContext(), "Error al cargar: " + e.getMessage(), Toast.LENGTH_LONG).show();
            Log.e("ERROR", e.getMessage());
        }
    }

    private void guardarFichero(String nombreFichero, String contenido) {
        try {
            OutputStreamWriter os = new OutputStreamWriter(openFileOutput(nombreFichero, MODE_PRIVATE));
            os.write(contenido);
            os.flush();
            os.close();

            File fichero = new File(getFilesDir(), nombreFichero);
            binding.tvRuta.setText(fichero.getAbsolutePath());
            Toast.makeText(getApplicationContext(), "Fichero '" + nombreFichero + "' guardado", Toast.LENGTH_SHORT).show();
        } catch (IOException e) {
            Toast.makeText(getApplicationContext(), "Error al guardar: " + e.getMessage(), Toast.LENGTH_LONG).show();
            Log.e("ERROR", e.getMessage());
        }
    }
}