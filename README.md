import random


def ejercicio1():
    print("Ejercicio 1")
    numero = random.randint(1, 10)

    while True:
        intento = int(input("Adiviná el número del 1 al 10: "))

        if intento == numero:
            print("Acertaste!")
            break
        elif intento > numero:
            print("El número es menor")
        else:
            print("El número es mayor")


def ejercicio2():
    print("Ejercicio 2")
    numero = int(input("Introduzca un número: "))

    for i in range(1, numero + 1):
        if numero % i == 0:
            print(i)


def ejercicio3():
    print("Ejercicio 3")
    num1 = 0
    num2 = 1

    for i in range(20):
        print(num1)
        aux = num1 + num2
        num1 = num2
        num2 = aux


def ejercicio4():
    print("Ejercicio 4")
    num1 = int(input("Introduzca el primer número: "))
    num2 = int(input("Introduzca el segundo número: "))

    print("1 - Suma")
    print("2 - Resta")
    print("3 - Multiplicación")
    print("4 - División")

    opcion = int(input("Seleccione una operación: "))

    if opcion == 1:
        print("Resultado:", num1 + num2)
    elif opcion == 2:
        print("Resultado:", num1 - num2)
    elif opcion == 3:
        print("Resultado:", num1 * num2)
    elif opcion == 4:
        if num2 != 0:
            print("Resultado:", num1 / num2)
        else:
            print("No se puede dividir por cero")
    else:
        print("Opción incorrecta")


def ejercicio5():
    print("Ejercicio 5")
    numero = int(input("Introduzca un número: "))
    factorial = 1

    for i in range(1, numero + 1):
        factorial *= i

    print("Factorial:", factorial)


def ejercicio6():
    print("Ejercicio 6")
    turno = 1

    while True:
        nombre = input("Introduzca un nombre (fin para terminar): ")

        if nombre == "fin":
            break

        print("Turno", turno, ":", nombre)
        turno += 1


def ejercicio7():
    print("Ejercicio 7")
    contador = 0

    for i in range(1, 101):
        if i % 2 == 0:
            contador += 1

    print("Cantidad de números pares:", contador)


def ejercicio8():
    print("Ejercicio 8")

    while True:
        celsius = float(input("Introduzca los grados Celsius: "))
        fahrenheit = (celsius * 9 / 5) + 32

        print("Grados Fahrenheit:", fahrenheit)

        opcion = input("¿Desea continuar? (si/no): ")

        if opcion == "no":
            break


def ejercicio9():
    print("Ejercicio 9")
    numero = int(input("Introduzca un número: "))
    primo = True

    if numero <= 1:
        primo = False
    else:
        for i in range(2, numero):
            if numero % i == 0:
                primo = False

    if primo:
        print("El número es primo")
    else:
        print("El número no es primo")


def ejercicio10():
    print("Ejercicio 10")
    nombres = []

    while True:
        nombre = input("Introduzca un nombre (fin para terminar): ")

        if nombre == "fin":
            break

        nombres.append(nombre)

    for nombre in nombres:
        print("Hola", nombre)


def ejercicio11():
    print("Ejercicio 11")
    nombres = []
    contador = 0

    while True:
        nombre = input("Introduzca un nombre: ")

        if nombre in nombres:
            break

        nombres.append(nombre)
        contador += 1

    print("Se ingresaron", contador, "nombres antes del duplicado")


def ejercicio12():
    print("Ejercicio 12")

    for i in range(100, 201):
        if i % 7 == 0 and i % 10 == 3:
            print(i)


def ejercicio13():
    print("Ejercicio 13")
    total = 0
    contador = 0

    while total <= 1000:
        precio = float(input("Introduzca el precio del producto: "))
        total += precio
        contador += 1

    print("Total:", total)
    print("Cantidad de productos:", contador)


def ejercicio14():
    print("Ejercicio 14")
    nombre = input("Introduzca su nombre: ")

    while True:
        edad = input("Introduzca su edad: ")

        if edad.isdigit():
            edad = int(edad)
            break
        else:
            print("La edad debe ser un número")

    mail = input("Introduzca su mail: ")

    while "@" not in mail:
        print("El mail debe contener @")
        mail = input("Introduzca su mail nuevamente: ")

    print("Formulario completado")
    print("Nombre:", nombre)
    print("Edad:", edad)
    print("Mail:", mail)


def ejercicio15():
    print("Ejercicio 15")
    numero = input("Introduzca un número: ")

    for digito in numero:
        print(digito)


def ejercicio16():
    print("Ejercicio 16")
    puntos_usuario = 0
    puntos_maquina = 0

    for i in range(3):
        print("Ronda", i + 1)

        usuario = input("Piedra, papel o tijera: ")
        maquina = random.choice(["piedra", "papel", "tijera"])

        print("La máquina eligió:", maquina)

        if usuario == maquina:
            print("Empate")
        elif usuario == "piedra" and maquina == "tijera":
            print("Ganaste")
            puntos_usuario += 1
        elif usuario == "papel" and maquina == "piedra":
            print("Ganaste")
            puntos_usuario += 1
        elif usuario == "tijera" and maquina == "papel":
            print("Ganaste")
            puntos_usuario += 1
        else:
            print("Perdiste")
            puntos_maquina += 1

    print("Tus puntos:", puntos_usuario)
    print("Puntos de la máquina:", puntos_maquina)

    if puntos_usuario > puntos_maquina:
        print("Ganaste el juego")
    elif puntos_maquina > puntos_usuario:
        print("Ganó la máquina")
    else:
        print("Empate")


def ejercicio17():
    print("Ejercicio 17")
    contador = 0

    for i in range(10):
        numero = random.randint(1, 100)
        print(numero)

        if numero > 50:
            contador += 1

    print("Cantidad de números mayores a 50:", contador)


def ejercicio18():
    print("Ejercicio 18")
    acum = 0
    mayor = None
    mejor_nombre = ""

    for i in range(5):
        nombre = input("Introduzca el nombre: ")
        nota = float(input("Introduzca la nota: "))

        acum += nota

        if mayor is None or nota > mayor:
            mayor = nota
            mejor_nombre = nombre

    promedio = acum / 5

    print("Promedio general:", promedio)
    print("Mejor nota:", mayor)
    print("Alumno con mejor nota:", mejor_nombre)


def ejercicio19():
    print("Ejercicio 19")
    abecedario = "abcdefghijklmnopqrstuvwxyz"

    for i in range(len(abecedario) - 1, -1, -1):
        print(abecedario[i])


def menu():
    opcion = 0

    while opcion != 20:
        print("")
        print("===== SEGUNDO BLOQUE - EJERCICIOS =====")

        for i in range(1, 20):
            print(i, "- Ejercicio", i)

        print("20 - Salir")

        opcion = int(input("Seleccione un ejercicio: "))

        if opcion == 1:
            ejercicio1()
        elif opcion == 2:
            ejercicio2()
        elif opcion == 3:
            ejercicio3()
        elif opcion == 4:
            ejercicio4()
        elif opcion == 5:
            ejercicio5()
        elif opcion == 6:
            ejercicio6()
        elif opcion == 7:
            ejercicio7()
        elif opcion == 8:
            ejercicio8()
        elif opcion == 9:
            ejercicio9()
        elif opcion == 10:
            ejercicio10()
        elif opcion == 11:
            ejercicio11()
        elif opcion == 12:
            ejercicio12()
        elif opcion == 13:
            ejercicio13()
        elif opcion == 14:
            ejercicio14()
        elif opcion == 15:
            ejercicio15()
        elif opcion == 16:
            ejercicio16()
        elif opcion == 17:
            ejercicio17()
        elif opcion == 18:
            ejercicio18()
        elif opcion == 19:
            ejercicio19()
        elif opcion == 20:
            print("Saliendo del programa...")
        else:
            print("Opción incorrecta")


menu()
