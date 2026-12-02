package com.example.bancosharedpreferences;

import android.content.SharedPreferences;
import android.graphics.Color;
import android.os.Bundle;
import android.view.View;

import androidx.activity.EdgeToEdge;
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
                binding.tvUltimoMovimiento.setText("Último movimiento: "+movimientoActual);

                SharedPreferences.Editor editor = sharedPreferences.edit();
                editor.putFloat("Saldo",saldoActual);
                editor.putFloat("UltimoMovimiento",movimientoActual);
                editor.commit();
            }
        });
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
}