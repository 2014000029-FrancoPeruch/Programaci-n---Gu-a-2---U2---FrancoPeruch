//Algoritmo de funciones trigonométricas
Algoritmo Act1_Casa
	Definir ang, rd Como Real
	Definir op Como Entero
	
	Escribir "Opciones:"
	Escribir "-SENO: 1"
	Escribir "-COSENO: 2"
	Escribir "-TANGENTE: 3"
	Escribir "Ingrese el ángulo en grados: "
	Leer ang
	Escribir "Seleccione una opción:"
	leer op
	
	rd = ang * PI/180
	
	Segun op Hacer
		1:
			Escribir "Seno: ", Sen(rd)
		2:
			Escribir "Coseno: ", Cos(rd)
		3:
			Escribir "Tangente: ", Tan(rd)
		De Otro Modo:
			Escribir "Opción inválida"
	FinSegun
FinAlgoritmo