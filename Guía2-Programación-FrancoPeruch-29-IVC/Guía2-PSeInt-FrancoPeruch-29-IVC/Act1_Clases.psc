//Algoritmo que muestre el día correspondiente
Algoritmo Act1_Clases
	//Variable
	Definir d Como Entero
	
	//Solicitar datos al usuario
	Escribir "Escriba un número de un día de la semana: "
	leer d
	
	//Según
	Segun d Hacer
		1:
			Escribir "Lunes"
		2:
			Escribir "Martes"
		3:
			Escribir "Miércoles"
		4:
			Escribir "Jueves"
		5:
			Escribir "Viernes"
		6:
			Escribir "Sábado"
		7:
			Escribir "Domingo"
		De Otro Modo:
			Escribir "Número fuera de 1 al 7"
	Fin Segun
FinAlgoritmo
