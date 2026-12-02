# language: es
Característica: Platos agotados según el stock de la cocina
  Para no aceptar pedidos que la cocina no puede servir
  Como mozo de la picantería
  Quiero que un plato se marque agotado apenas falte un insumo de su receta

  Antecedentes:
    Dado la cocina abre con la carta tacneña

  Escenario: El chicharrón se agota cuando se acaba el cerdo
    Cuando se registra un pedido el miércoles de:
      | plato      | cantidad |
      | chicharron | 20       |
      | adobo      | 12       |
    Entonces el chicharron aparece agotado el miércoles
    Y el adobo aparece agotado el miércoles
    Y la ocopa sigue disponible el miércoles

  Escenario: Un pedido que no alcanza no descuenta nada
    Cuando se intenta registrar un pedido el miércoles de:
      | plato      | cantidad |
      | chicharron | 20       |
      | adobo      | 13       |
    Entonces el pedido se rechaza con el mensaje "No alcanza Carne de cerdo"
    Y quedan 9 kg de cerdo

  Escenario: El picante a la tacneña tiene 20 porciones por día
    Dado que el sábado ya se vendieron 18 porciones de picante
    Cuando se intenta registrar un pedido el sábado de:
      | plato   | cantidad |
      | picante | 3        |
    Entonces el pedido se rechaza con el mensaje "quedan 2 porciones"

  Esquema del escenario: El picante solo sale los fines de semana
    Entonces el picante tiene <porciones> porciones disponibles el <dia>

    Ejemplos:
      | dia       | porciones |
      | miércoles | 0         |
      | sábado    | 20        |
      | domingo   | 20        |
