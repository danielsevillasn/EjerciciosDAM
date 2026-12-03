package com.example.bancosharedpreferences;

import android.app.AlertDialog;
import android.content.DialogInterface;
import android.content.SharedPreferences;
import android.graphics.Color;
import android.graphics.drawable.Icon;
import android.os.Bundle;
import android.os.Handler;
import android.view.Menu;
import android.view.MenuInflater;
import android.view.MenuItem;
import android.view.View;

import androidx.activity.EdgeToEdge;
import androidx.annotation.NonNull;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;

import com.example.bancosharedpreferences.databinding.ActivityMainBinding;

public class MainActivity extends AppCompatActivity {
    ActivityMainBinding binding;
    SharedPreferences sharedPreferences;
    float saldoActual;
    float movimientoActual;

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
        sharedPreferences = this.getSharedPreferences("datos",MODE_PRIVATE);
        saldoActual = sharedPreferences.getFloat("Saldo",100);
        movimientoActual = sharedPreferences.getFloat("UltimoMovimiento",0);
        comprobarColores();

        binding.tvSaldoActual.setText("Saldo actual: "+saldoActual);
        binding.tvUltimoMovimiento.setText("Último movimiento: "+movimientoActual);

        binding.btnAceptar.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                if(!binding.etMovimiento.getText().toString().isEmpty()){
                    float movimiento = Float.parseFloat(binding.etMovimiento.getText().toString());

                    if(binding.cbIngreso.isChecked()){
                        saldoActual = movimiento+saldoActual;
                        movimientoActual = movimiento;
                    }else{
                        saldoActual = saldoActual-movimiento;
                        if (movimiento == 0){
                            movimientoActual = movimiento;
                        }else{
                            movimientoActual = -movimiento;
                        }
                    }
                    comprobarColores();
                    binding.tvSaldoActual.setText("Saldo actual: "+saldoActual);
                    binding.etMovimiento.setText("");

                    SharedPreferences.Editor editor = sharedPreferences.edit();
                    editor.putFloat("Saldo",saldoActual);
                    editor.putFloat("UltimoMovimiento",movimientoActual);
                    editor.apply();
                }else{
                    new AlertDialog.Builder(MainActivity.this)
                            .setIcon((android.R.drawable.ic_dialog_alert))
                            .setTitle("Error de la transaccion")
                            .setMessage("Debe introducir un movimiento")
                            .setPositiveButton("Aceptar",null)
                            .show();
                }
            }
        });
    }

    @Override
    public boolean onCreateOptionsMenu(Menu menu) {
        MenuInflater menuInflater = this.getMenuInflater();
        menuInflater.inflate(R.menu.menu_aplicacion,menu);
        return super.onCreateOptionsMenu(menu);
    }

    @Override
    public boolean onOptionsItemSelected(@NonNull MenuItem item) {
        if (item.getItemId() == R.id.itemReinicioSaldo){
            new AlertDialog.Builder(MainActivity.this)
                    .setIcon(android.R.drawable.ic_menu_info_details)
                    .setTitle("¿Estas seguro de que quieres poner tu saldo a 0?")
                    .setMessage("Confirma si lo deseas, o sino")
                    .setPositiveButton("Aceptar", new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            saldoActual = 0;
                            binding.tvSaldoActual.setText("Saldo actual: "+saldoActual);
                            comprobarColores();
                        }
                    })
                    .setNegativeButton("Cancelar",null)
                    .show();
        }
        if (item.getItemId() == R.id.itemUltimoMovimiento){
            binding.tvUltimoMovimiento.setText("Último movimiento: "+movimientoActual);
            comprobarColores();
            AlertDialog dialog = new AlertDialog.Builder(MainActivity.this)
                    .setIcon(android.R.drawable.ic_menu_info_details)
                    .setTitle("Ultimo movimiento")
                    .setMessage("Su último movimiento ha sido: "+movimientoActual+" €")
                    .setPositiveButton("Aceptar",null)
                    .show();
            //Creacion de un hilo que tras 3 segundos cierra el dialog
            new Handler().postDelayed(new Runnable() {
                @Override
                public void run() {
                    if (dialog.isShowing()){
                        dialog.dismiss();
                    }
                }
            },3000);
        }
        return super.onOptionsItemSelected(item);
    }

    private void comprobarColores(){
        if(saldoActual < 0){
            binding.tvSaldoActual.setTextColor(Color.RED);
        }else if (saldoActual == 0){
            binding.tvSaldoActual.setTextColor(Color.BLACK);
        }else{
            binding.tvSaldoActual.setTextColor(Color.GREEN);
        }

        if(movimientoActual < 0){
            binding.tvUltimoMovimiento.setTextColor(Color.RED);
        }else if (movimientoActual == 0){
            binding.tvUltimoMovimiento.setTextColor(Color.BLACK);
        }else{
            binding.tvUltimoMovimiento.setTextColor(Color.GREEN);
        }
    }

    /**
     * Se invoca cuando la actividad deja de verse por completo
     */
    @Override
    protected void onStop() {
        super.onStop();
        SharedPreferences.Editor editor = sharedPreferences.edit();
        editor.putFloat("Saldo",saldoActual);
        editor.putFloat("UltimoMovimiento",movimientoActual);
        editor.apply();
    }
}