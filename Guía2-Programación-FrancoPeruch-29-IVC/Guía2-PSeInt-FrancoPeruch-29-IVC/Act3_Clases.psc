//Algoritmo que muestre el significado de una letra
Algoritmo Act3_Clases
	//Variable
	Definir l Como Caracter
	
	//Solicitar datos al usuario
	Escribir "Elija una letra: "
	leer l
	
	//Según
	Segun l Hacer
		"A":
			Escribir "EXCELENTE"
		"B":
			Escribir "BUENO"
		"C":
			Escribir "REGULAR"
		"D":
			Escribir "DEFICIENTE"
		"F":
			Escribir "REPROBADO"
		De Otro Modo:
			Escribir "Opción fuera de los parámetros"
	Fin Segun
FinAlgoritmo
