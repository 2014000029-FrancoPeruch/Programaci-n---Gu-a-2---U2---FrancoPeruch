//Algoritmo que calcule el precio de entradas
Algoritmo Act3_Casa
	//Variables
	Definir sec, cant, p, t Como Entero
	//Datos
	Escribir "=====ESTADIO DOROTEO GUAMUCH FLORES====="
	Escribir "Seleccione sector:"
	Escribir "PALCO (Q300): 1"
	Escribir "TRIBUNA (Q115): 2"
	Escribir "PREFERENCIA (Q60): 3"
	Escribir "GENERALES (Q40): 4"
	Leer sec
	Escribir "Ingrese cantidad de entradas:"
	Leer cant
	
	Segun sec Hacer
		1:
			p = 300
		2:
			p = 115
		3:
			p = 60
		4:
			p = 40
		De Otro Modo:
			Escribir "Sector no dentro de los parámetros"
	FinSegun
	
	t = p * cant
	Escribir "Total a pagar es: Q", t
FinAlgoritmo