//Algoritmo que muestre el pedido
Algoritmo Act4_Clases
	//Variable
	Definir op Como Entero
	
	//Solicitar datos al usuario
	Escribir "======MENÚ DE OPCIONES======"
	Escribir "Opciones:"
	Escribir "-HAMBURGUESA: 1"
	Escribir "-PIZZA: 2"
	Escribir "-POLLO FRITO: 3"
	Escribir "-ENSALADA: 4"
	Escribir "Elija su pedido: "
	leer op
	
	//Según
	Segun op Hacer
		1:
			Escribir "Su pedido es Hamburguesa"
		2:
			Escribir "Su pedido es Pizza"
		3:
			Escribir "Su pedido es Pollo Frito"
		4:
			Escribir "Su pedido es Ensalada"
		De Otro Modo:
			Escribir "Opción fuera de los parámetros"
	Fin Segun
FinAlgoritmo