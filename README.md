def ejercicio1():
    print("Ejercicio 1")
    for i in range(1, 101):
        if i % 3 == 0:
            print(i)


def ejercicio2():
    print("Ejercicio 2")
    edad = int(input("Introduzca su edad: "))

    if edad < 18:
        print("Sos menor de edad")
    elif edad > 18:
        print("Sos mayor de edad")
    else:
        print("Tenés justo 18")


def ejercicio3():
    print("Ejercicio 3")
    palabra = input("Introduzca una palabra: ")
    print("Cantidad de letras:", len(palabra))


def ejercicio4():
    print("Ejercicio 4")
    contraseña = "papa1234"
    intento = 5

    while intento != 0:
        palabra = input("Escriba la contraseña: ")

        if palabra == contraseña:
            print("Acertaste!")
            break
        else:
            intento -= 1
            print("No acertaste, intentos restantes:", intento)

    if intento == 0:
        print("Perdiste, la contraseña era:", contraseña)


def ejercicio5():
    print("Ejercicio 5")
    mayor = None

    for i in range(10):
        num = int(input("Introduzca un número: "))

        if mayor is None or num > mayor:
            mayor = num

    print("El número más alto es:", mayor)


def ejercicio6():
    print("Ejercicio 6")
    nombre = input("Introduzca su nombre: ")
    print("Hola", nombre.title())


def ejercicio7():
    print("Ejercicio 7")
    print("Tabla del 7")

    for i in range(1, 11):
        print(i, "x 7 =", i * 7)


def ejercicio8():
    print("Ejercicio 8")
    for i in range(10, 0, -1):
        print(i)

    print("Oa")


def ejercicio9():
    print("Ejercicio 9")
    numero = int(input("Introduzca un número: "))

    if numero % 2 == 0:
        print("Par")
    else:
        print("Impar")


def ejercicio10():
    print("Ejercicio 10")
    frase = input("Introduzca una frase: ")
    contador = 0

    for letra in frase:
        if letra in "aeiouAEIOU":
            contador += 1

    print("Cantidad de vocales:", contador)


def ejercicio11():
    print("Ejercicio 11")
    numero = int(input("Introduzca un número: "))

    for i in range(1, 13):
        print(numero, "x", i, "=", numero * i)


def ejercicio12():
    print("Ejercicio 12")
    acum = 0

    while acum <= 100:
        numero = int(input("Introduzca un número: "))
        acum += numero

    print("Superaste los 100. Total acumulado:", acum)


def ejercicio13():
    print("Ejercicio 13")
    palabra = input("Introduzca una palabra: ")

    for letra in palabra:
        print(letra)


def ejercicio14():
    print("Ejercicio 14")
    edad = int(input("Introduzca su edad: "))

    if edad >= 18:
        print("Puede votar y manejar")
    elif edad >= 16:
        print("Puede votar")
    elif edad >= 17:
        print("Puede manejar")
    else:
        print("No puede votar ni manejar")


def ejercicio15():
    print("Ejercicio 15")

    for numero in range(50, -1, -5):
        print(numero)


def ejercicio16():
    print("Ejercicio 16")

    while True:
        contrasena1 = input("Escriba su contraseña: ")
        contrasena2 = input("Repita su contraseña: ")

        if contrasena1 == contrasena2:
            print("Acceso permitido")
            break
        else:
            print("Las contraseñas no coinciden, intente nuevamente")


def ejercicio17():
    print("Ejercicio 17")
    oracion = input("Introduzca una oración: ")
    contador = 0

    for letra in oracion:
        if letra == "a" or letra == "A":
            contador += 1

    print("Cantidad de letras a:", contador)


def menu():
    opcion = 0

    while opcion != 18:
        print("")
        print("===== PRIMER BLOQUE - EJERCICIOS BÁSICOS =====")

        for i in range(1, 18):
            print(i, "- Ejercicio", i)

        print("18 - Salir")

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
            print("Saliendo del programa...")
        else:
            print("Opción incorrecta")


menu()
