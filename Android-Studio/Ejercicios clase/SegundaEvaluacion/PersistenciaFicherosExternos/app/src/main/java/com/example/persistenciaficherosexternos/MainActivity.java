package com.example.persistenciaficherosexternos;

import android.os.Bundle;
import android.os.Environment;
import android.util.Log;
import android.view.View;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Toast;

import androidx.activity.EdgeToEdge;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;

public class MainActivity extends AppCompatActivity {

    private EditText et1, et2;
    private Button btnGrabar, btnCargar;
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        EdgeToEdge.enable(this);
        setContentView(R.layout.activity_main);
        ViewCompat.setOnApplyWindowInsetsListener(findViewById(R.id.main), (v, insets) -> {
            Insets systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars());
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom);
            return insets;
        });

        et1=(EditText) findViewById(R.id.et1);
        et2=(EditText) findViewById(R.id.et2);
        btnGrabar=(Button) findViewById(R.id.btnGrabar);
        btnCargar=(Button) findViewById(R.id.btnCargar);

        btnGrabar.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                grabar();
            }
        });

        btnCargar.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                cargar();
            }
        });
    }

    private File obtenerDirectorioAlmacenamiento(){
        if (Environment.MEDIA_MOUNTED.equals((Environment.getExternalStorageState()))){
            File directorioExterno = getExternalFilesDir(null);
            if (directorioExterno != null){
                return directorioExterno;
            }
        }
        return getFilesDir();
    }
    private void grabar(){
        String nomArchivo = et1.getText().toString().trim();
        if(nomArchivo.isEmpty()) {
            Toast.makeText(this, "Debe escribir nombre de los archivo", Toast.LENGTH_LONG).show();
            return;
        }
        String contenido = et2.getText().toString();
        File tarjeta = obtenerDirectorioAlmacenamiento();
        File file = new File(tarjeta, nomArchivo);
        try {
            OutputStreamWriter flujo = new OutputStreamWriter(new FileOutputStream(file));
            flujo.write(contenido);
            flujo.flush();
            flujo.close();
            Toast.makeText(this, "Datos almacenados correctamente", Toast.LENGTH_LONG).show();
            et1.setText("");
            et2.setText("");
        } catch (IOException e){
            Toast.makeText(this, "No se ha podido escribir el fichero", Toast.LENGTH_LONG).show();
            Log.e("ERRORFICHE", e.getMessage());
        }
    }
    private void cargar(){
        String nomArchivo = et1.getText().toString().trim();
        if(nomArchivo.isEmpty()) {
            Toast.makeText(this, "Debe escribir nombre de los archivo", Toast.LENGTH_LONG).show();
            return;
        }
        File tarjeta = obtenerDirectorioAlmacenamiento();
        File file = new File(tarjeta, nomArchivo);

        try {
            if(!file.exists()){
                Toast.makeText(this, "El archivo no existe", Toast.LENGTH_LONG).show();
                return;
            }

            FileInputStream fis = new FileInputStream(file);
            InputStreamReader archivo = new InputStreamReader(fis);
            BufferedReader br = new BufferedReader(archivo);
            String linea = br.readLine();
            StringBuilder todo = new StringBuilder();
            while (linea != null) {
                todo.append(linea).append("\n");
                linea=br.readLine();
            }
            br.close();
            archivo.close();
            fis.close();

            et2.setText(todo.toString());
            Toast.makeText(this, "Archivo cargado correctamente", Toast.LENGTH_LONG).show();

        } catch (IOException e){
            Toast.makeText(this, "No se ha podido cargar el fichero", Toast.LENGTH_LONG).show();
            Log.e("ERRORFICHE", e.getMessage());
        }
    }


}