# language: es
Característica: Cobro del menú del día
  Para cobrar lo justo
  Como cajera de la picantería
  Quiero que entrada más segundo se cobre como menú de S/ 15 con refresco incluido

  Antecedentes:
    Dado la cocina abre con la carta tacneña

  Esquema del escenario: Combinaciones de menú y carta
    Cuando se registra un pedido el sábado de:
      | plato     | cantidad     |
      | <plato1>  | <cantidad1>  |
      | <plato2>  | <cantidad2>  |
      | <plato3>  | <cantidad3>  |
    Entonces se cobran <menus> menús y un total de S/ <total>

    Ejemplos:
      | plato1  | cantidad1 | plato2     | cantidad2 | plato3     | cantidad3 | menus | total |
      | ocopa   | 1         | chicharron | 1         | chicha     | 1         | 1     | 15    |
      | chairo  | 1         | adobo      | 1         | chicha     | 2         | 1     | 19    |
      | ocopa   | 2         | chicharron | 2         | chicha     | 2         | 2     | 30    |
      | ocopa   | 2         | chicharron | 1         | chicha     | 1         | 1     | 23    |
      | picante | 1         | ocopa      | 1         | chicha     | 1         | 0     | 47    |
      | chairo  | 1         | ocopa      | 1         | chicharron | 1         | 1     | 23    |
