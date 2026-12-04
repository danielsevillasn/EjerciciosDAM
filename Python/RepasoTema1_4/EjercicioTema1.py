nombre = input("Dame el nombre del trabajador: ")
horasTrabajadas = float(input("Dame las horas trabajadas: "))
precioPorHora = float(input("Dame el precio por hora: "))

if horasTrabajadas <= 40:
    salario = horasTrabajadas * precioPorHora
else:
    horasExtras = (horasTrabajadas - 40) * (precioPorHora * 1.5)
    salario = (40 * precioPorHora) + horasExtras

print(f"{nombre} ha trabajado {horasTrabajadas} horas y va a cobrar {salario:.2f} €")