package com.example.sharedpreference;

import android.content.SharedPreferences;
import android.os.Bundle;
import android.widget.Toast;

import androidx.activity.EdgeToEdge;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;

import com.example.sharedpreference.databinding.ActivityMainBinding;

public class MainActivity extends AppCompatActivity {
    ActivityMainBinding binding;
    SharedPreferences sharedPreferences;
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

        sharedPreferences = this.getSharedPreferences("datos", MODE_PRIVATE); //Fichero datos que solo tiene acceso la propia aplicacion
        String nombreAlmacenado = sharedPreferences.getString("nombre","Sin especificar"); //Clave valor con valor por defecto

        binding.etNombre.setHint(nombreAlmacenado);
    }

    /**
     * Metodo que se inicia a la hora de cerrar la aplicacion
     */
    @Override
    protected void onDestroy() {
        super.onDestroy();
        SharedPreferences.Editor editor = sharedPreferences.edit(); //Editor que nos permite poner datos en el archivo xml del shared preferences
        editor.putString("nombre",binding.etNombre.getText().toString());
        editor.commit(); // Guardado sincrono de los cambios realizados, si los cambios salen mal se queda para da la aplicacion
        // Con apply() es un guardado asincrono que guarda sin interferir en la aplicacion
        Toast.makeText(getApplicationContext(),"Nombre guardado: "+binding.etNombre.getText().toString(),Toast.LENGTH_LONG).show();
    }
}