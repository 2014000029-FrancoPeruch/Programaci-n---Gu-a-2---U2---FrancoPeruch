//Algoritmo que convierta medidas
Algoritmo Act4_Casa
	Definir cm, resul Como Real
	Definir op Como Entero
	
	Escribir "====CONVERSOR DE MEDIDAS====="
	Escribir "Ingrese la cantidad en centímetros:"
	Leer cm
	Escribir "Seleccione a qué desea convertir:"
	Escribir "METROS: 1"
	Escribir "PIES: 2"
	Escribir "PULGADAS: 3"
	Leer op
	
	Segun op Hacer
		1:
			resultado <- cm / 100
			Escribir "Equivale a ", resultado, " metros"
		2:
			resultado <- cm / 30.48
			Escribir "Equivale a ", resultado, " pies"
		3:
			resultado <- cm / 2.54
			Escribir "Equivale a ", resultado, " pulgadas"
		De Otro Modo:
			Escribir "Opción inválida"
	FinSegun
FinAlgoritmo