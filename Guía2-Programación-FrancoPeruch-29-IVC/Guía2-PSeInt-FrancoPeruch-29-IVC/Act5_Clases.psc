//Algoritmo que muestre el mes y sus días
Algoritmo Act5_Clases
	//Variable
	Definir m Como Entero
	
	//Solicitar datos al usuario
	Escribir "Escriba un número de un mes: "
	leer m
	
	//Según
	Segun m Hacer
		1:
			Escribir "ENERO - 31 Días"
		2:
			Escribir "FEBRERO - 28 Días"
		3:
			Escribir "MARZO - 31 Días"
		4:
			Escribir "ABRIL - 30 Días"
		5:
			Escribir "MAYO - 31 Días"
		6:
			Escribir "JUNIO - 30 Días"
		7:
			Escribir "JULIO - 31 Días"
		8:
			Escribir "AGOSTO - 31 Días"
		9:
			Escribir "SEPTIEMBRE - 30 Días"
		10:
			Escribir "OCTUBRE - 31 Días"
		11:
			Escribir "NOVIEMBRE - 30 Días"
		12:
			Escribir "DICIEMBRE - 31 Días"
		De Otro Modo:
			Escribir "Número fuera de 1 al 12"
	Fin Segun
FinAlgoritmo