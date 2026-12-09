package com.example.sharedpreferenceslistacompra;

import android.content.Context;
import android.content.SharedPreferences;
import android.os.Bundle;
import android.view.View;
import android.widget.Button;
import android.widget.EditText;
import android.widget.ListView;
import android.widget.Toast;

import androidx.activity.EdgeToEdge;
import androidx.appcompat.app.AlertDialog;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;

import java.util.ArrayList;

public class MainActivity extends AppCompatActivity {

    private EditText etArticulo;
    private static ListView lvArticulos;
    private Button btnAnnadir, btnFinalizar;

    private static ArrayList<String> listaCompra;
    private static Adaptador adaptador;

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

        etArticulo = findViewById(R.id.etArticulo);
        lvArticulos = findViewById(R.id.lvArticulos);
        btnAnnadir = findViewById(R.id.btnAnnadir);
        btnFinalizar = findViewById(R.id.btnFinalizar);

        btnFinalizar.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                finalizar(v);
            }
        });
        btnAnnadir.setOnClickListener(this::incorporar);

        listaCompra = new ArrayList<>();
        adaptador = new Adaptador(getApplicationContext(), listaCompra);
        lvArticulos.setAdapter(adaptador);

        recuperar();
    }

    public void incorporar(View v) {
        String articulo = etArticulo.getText().toString().trim();
        if (!articulo.isEmpty()) {
            // Evitar agregar elementos duplicados (ignorando mayúsculas/minúsculas)
            for (String item : listaCompra) {
                if (item.equalsIgnoreCase(articulo)) {
                    Toast.makeText(this, "El artículo ya existe en la lista", Toast.LENGTH_SHORT).show();
                    return;
                }
            }

            listaCompra.add(articulo);
            Toast.makeText(this, "Artículo incorporado", Toast.LENGTH_LONG).show();
            etArticulo.setText("");
            dibujar();
        } else {
            Toast.makeText(this, "Debe introducir un artículo", Toast.LENGTH_LONG).show();
        }
    }

    public void finalizar(View v) {
        grabar();
        finish();
    }

    public void grabar() {
        SharedPreferences preferencias = getSharedPreferences("ficheroListaCompra", Context.MODE_PRIVATE);
        SharedPreferences.Editor editor = preferencias.edit();
        editor.clear();

        for (int i = 0; i < listaCompra.size(); i++) {
            editor.putString("listaCompra" + i, listaCompra.get(i));
        }
        editor.putInt("tam", listaCompra.size());
        editor.apply();
        Toast.makeText(this, "Datos grabados", Toast.LENGTH_LONG).show();
    }

    public void recuperar() {
        SharedPreferences prefe = getSharedPreferences("ficheroListaCompra", Context.MODE_PRIVATE);
        int tamanio = prefe.getInt("tam", 0);
        listaCompra.clear();

        for (int i = 0; i < tamanio; i++) {
            String articulo = prefe.getString("listaCompra" + i, "");
            if (!articulo.isEmpty() && !listaCompra.contains(articulo)) {
                listaCompra.add(articulo);
            }
        }
        if (tamanio != 0) {
            dibujar();
        }
    }

    public static void dibujar() {
        if (adaptador != null) {
            adaptador.notifyDataSetChanged();
        }
    }

    public static void eliminar(int position) {
        if (position < 0 || position >= listaCompra.size()) return;

        new AlertDialog.Builder(lvArticulos.getContext())
                .setIcon(android.R.drawable.ic_delete)
                .setTitle("Eliminar dato")
                .setMessage("¿Deseas eliminar \"" + listaCompra.get(position) + "\"?")
                .setPositiveButton("Aceptar", (dialog, which) -> {
                    String eliminado = listaCompra.remove(position);
                    dibujar();
                    Toast.makeText(lvArticulos.getContext(), "Dato \"" + eliminado + "\" eliminado", Toast.LENGTH_LONG).show();
                })
                .setNegativeButton("Cancelar", null)
                .show();
    }

    public static void actualizar(int position) {
        if (position < 0 || position >= listaCompra.size()) return;

        final EditText input = new EditText(lvArticulos.getContext());
        input.setText(listaCompra.get(position));

        new AlertDialog.Builder(lvArticulos.getContext())
                .setTitle("Editar artículo")
                .setIcon(android.R.drawable.ic_menu_edit)
                .setView(input)
                .setPositiveButton("Guardar", (dialog, which) -> {
                    String nuevoTexto = input.getText().toString().trim();
                    if (!nuevoTexto.isEmpty()) {
                        // Evitar duplicar con otro artículo existente
                        for (int i = 0; i < listaCompra.size(); i++) {
                            if (i != position && listaCompra.get(i).equalsIgnoreCase(nuevoTexto)) {
                                Toast.makeText(lvArticulos.getContext(), "Ya existe un artículo con ese nombre", Toast.LENGTH_SHORT).show();
                                return;
                            }
                        }
                        listaCompra.set(position, nuevoTexto);
                        dibujar();
                        Toast.makeText(lvArticulos.getContext(), "Artículo actualizado", Toast.LENGTH_SHORT).show();
                    }
                })
                .setNegativeButton("Cancelar", null)
                .show();
    }
}
