//Algoritmo venta de impresoras
Algoritmo Act5_Casa
	Definir cant, op Como Entero
	Definir pb, piv, t, desc, tp Como Real
	Definir fp Como Cadena
	
	pb = 650
	Escribir "=====VENTA DE IMPRESORAS====="
	Escribir "Ingrese la cantidad de impresoras a comprar:"
	Leer cant
	Escribir "Seleccione forma de pago:"
	Escribir "EFECTIVO (10%): 1"
	Escribir "TARJETA DE CRÉDITO (5%): 2"
	Escribir "VALE DE REGALO (15%): 3"
	Leer op
	
	piv = pb * 1.12

	t = piv * cant
	
	Segun op Hacer
		1:
			desc = t * 0.10
			fp = "Efectivo"
		2:
			desc = t * 0.05
			fp = "Tarjeta de crédito"
		3:
			desc = t * 0.15
			fp = "Vale de regalo"
		De Otro Modo:
			Escribir "Opción inválida"
	FinSegun

	tp = t - desc

	Escribir "=====T&S, S.A.====="
	Escribir "Cantidad: ", cant
	Escribir "Precio unitario con IVA: Q", piv
	Escribir "Total sin descuento: Q", t
	Escribir "Forma de pago: ", fp
	Escribir "Descuento: Q", desc
	Escribir "Total a pagar: Q", tp
	Escribir "=====GRACIAS POR SU COMPRA====="
FinAlgoritmo