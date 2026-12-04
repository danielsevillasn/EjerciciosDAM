###
# EJERCICIOS
# Cadenas
###

#Ejercicio 1
#Escribir un programa que pregunte el nombre del usuario en la consola y un número entero 
#e imprima por pantalla en líneas distintas el nombre del usuario tantas veces como el número introducido.
nombre = input("Dame un nombre de usuario:")
numeroEntero = int(input("Dame un numero entero:"))

mensaje = nombre + str("\n")
print(mensaje*numeroEntero)



#Ejercicio 2
#Escribir un programa que pregunte el nombre completo del usuario en la consola y después 
#muestre por pantalla el nombre completo del usuario tres veces, una con todas las letras minúsculas, 
#otra con todas las letras mayúsculas y otra solo con la primera letra del nombre y de los apellidos en mayúscula. 
#El usuario puede introducir su nombre combinando mayúsculas y minúsculas como quiera.
nombre = input("Dame un nombre de usuario:")
print(nombre*3)
print(nombre.lower())
print(nombre.upper())
print(nombre.capitalize())
print(nombre.title())



#Ejercicio 3
#Escribir un programa que pregunte el nombre del usuario en la consola y después de que el usuario 
#lo introduzca muestre por pantalla <NOMBRE> tiene <n> letras, donde <NOMBRE> es el nombre de usuario 
#en mayúsculas y <n> es el número de letras que tienen el nombre.
nombre = input("Dame un nombre de usuario:")
print(nombre,"tiene",len(nombre),"letras, donde",nombre.upper,"es el nombre de usuario en mayúsculas")



#Ejercicio 4
#Escribir un programa que pida al usuario que introduzca una frase en la consola y 
#muestre por pantalla la frase invertida.
frase = input("Dame una frase:")
print(frase[::-1])



#Ejercicio 5
#Escribir un programa que pida al usuario que introduzca una frase en la consola y una vocal, 
#y después muestre por pantalla la misma frase pero con la vocal introducida en mayúscula.
frase = input("Introduce una frase: ")
vocal = input("Introduce una vocal en minúscula: ")
print(frase.replace(vocal,vocal.upper()))



#Ejercicio 6
#Escribir un programa que pregunte el correo electrónico del usuario en la consola y muestre por pantalla 
#otro correo electrónico con el mismo nombre (la parte delante de la arroba @) pero con dominio avellaneda.es.
email = input("Introduce un correo electrónico: ")
partes = email.split('@')
print(partes[0],"@avellaneda.es")
#print(email[:email.find('@')] + "@avellaneda.es")



#Ejercicio 7
#Escribir un programa que pregunte por consola el precio de un producto en euros con dos decimales y 
#muestre por pantalla el número de euros y el número de céntimos del precio introducido.
precio = input("Dame el precio de un producto en euros y con dos decimales: ")

print(precio[:precio.find('.')],'euros y', precio[precio.find('.')+1:],'céntimos ')



#Ejercicio 8
#Escribe un programa que lea una cadena escrita por teclado y compruebe si el primer y el último carácter son iguales. 
#Si son iguales, mostrará un mensaje con el número total de caracteres de la cadena distintos a dicho carácter. 
#En caso contrario, mostrará un mensaje con el número total de caracteres de la cadena iguales al carácter inicial 
#y al carácter final (sin incluirlos).
cadena = input("Dame una cadena: ")
contador = 0
contadorPrimero = 0
contadorSegundo = 0

if len(cadena) > 0:
    primero = cadena[0]
    ultimo = cadena[-1]

    if primero == ultimo:
        for caracter in cadena:
            if caracter != primero:
                contador += 1
        print("El primer y el segundo caracter tienen",contador,"caracteres distintos")
    else:
        for caracter in cadena[1:-1]:
            if caracter == primero:
                iguales_primero += 1
            if caracter == ultimo:
                iguales_ultimo += 1

        total_iguales = iguales_primero + iguales_ultimo
        print("Caracteres iguales al inicial (sin incluirlo):", iguales_primero)
        print("Caracteres iguales al final (sin incluirlo):", iguales_ultimo)
        print("Total de caracteres iguales a ambos extremos:", total_iguales)
else:
    print("La cadena está vacía")



#Ejercicio 9
#Utiliza los métodos split() y join() para sustituir el nombre de la cadena "Mi nombre es minombre" (pon tu nombre)
nombre = "Mi nombre es minombre"
nombre = nombre.split('minombre')
nombre = 'Daniel'.join(nombre)

print(nombre)

"""
cadena = "Mi nombre es minombre"
nombre = cadena.split()
nombre[3] = "Daniel"
resultado = " ".join(nombre)
print(resultado)
"""
