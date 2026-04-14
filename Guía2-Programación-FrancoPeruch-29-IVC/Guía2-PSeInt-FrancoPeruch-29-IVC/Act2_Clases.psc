//Algoritmo que muestre el día correspondiente
Algoritmo Act2_Clases
	//Variable
	Definir n1, n2, op Como Entero
	
	//Solicitar datos al usuario
	Escribir "======MENÚ DE OPCIONES======"
	Escribir "Opciones:"
	Escribir "-SUMA: 1"
	Escribir "-RESTA: 2"
	Escribir "-MULTIPLICACIÓN: 3"
	Escribir "-DIVISIÓN: 4"
	Escribir "Escriba un número: "
	leer n1
	Escribir "Escriba otro número: "
	leer n2
	Escribir "Elija una opción: "
	leer op
	
	//Según
	Segun op Hacer
		1:
			Escribir "La suma es: ",n1+n2
		2:
			Escribir "La resta es: ",n1-n2
		3:
			Escribir "La multiplicación es: ",n1*n2
		4:
			Escribir "La división es: ",n1/n2
		De Otro Modo:
			Escribir "Opción fuera de los parámetros"
	Fin Segun
FinAlgoritmo
