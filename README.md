# Menú Picante

API y pizarra web del menú del día de una picantería tacneña. La cocina lleva el stock de insumos y la pizarra muestra en tiempo real qué platos quedan y cuáles ya se agotaron.

Reglas de negocio:

- **Porciones según el stock:** cada plato tiene una receta. Las porciones disponibles salen del insumo más escaso; si falta uno, el plato aparece como agotado.
- **Pedido todo o nada:** si dos platos comparten insumo (el chicharrón y el adobo usan cerdo) y la suma no alcanza, se rechaza el pedido entero y el stock queda intacto.
- **Picante a la tacneña:** solo sábados y domingos, con un máximo de 20 porciones por día, y no entra al menú.
- **Menú del día:** entrada + segundo a S/ 15, con chicha morada incluida. Lo que no forma pareja se cobra a precio de carta.

El proyecto es un caso práctico de automatización de pruebas con **GitLab CI/CD** y despliegue continuo en **Render**.

## Estructura

| Carpeta | Contenido |
|---|---|
| `src/MenuPicante.Dominio` | `Cocina`, `Caja`, `Plato`, `Insumo` y la carta tacneña |
| `src/MenuPicante.Api` | API mínima ASP.NET Core 8 y pizarra web (`wwwroot`) |
| `tests/MenuPicante.Pruebas` | Pruebas unitarias (xUnit), escenarios BDD en español (Reqnroll) y pruebas de la API |
| `.gitlab-ci.yml` | Pipeline de GitLab: pruebas, umbral de cobertura, reporte en GitLab Pages, despliegue en Render y prueba de humo |
| `Dockerfile` | Imagen que Render construye y publica |

## Ejecutar en local

```bash
dotnet test
dotnet run --project src/MenuPicante.Api
```

## Pipeline

| Etapa | Job | Qué hace |
|---|---|---|
| pruebas | `pruebas` | Ejecuta 42 pruebas, publica el reporte JUnit en la pestaña *Tests* y el porcentaje de cobertura del pipeline |
| calidad | `umbral-cobertura` | Falla si la cobertura de líneas baja del 85 % |
| calidad | `pages` | Publica el reporte HTML de cobertura en GitLab Pages |
| despliegue | `desplegar-render` | Llama al Deploy Hook de Render (solo en `main`) |
| humo | `prueba-de-humo` | Consulta `/salud` hasta ver el commit recién subido y comprueba que `/menu` sirve la carta |

Variable necesaria en *Settings → CI/CD → Variables*: `RENDER_DEPLOY_HOOK` (enmascarada).

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/salud` | Estado y versión desplegada |
| GET | `/menu?fecha=2026-12-05` | Carta del día con porciones disponibles y agotados |
| POST | `/pedidos` | `{ "fecha": "2026-12-05", "lineas": [{ "plato": "ocopa", "cantidad": 1 }] }` |
| GET | `/insumos` | Stock actual de la cocina |
| POST | `/insumos/{codigo}/reposicion` | `{ "cantidad": 2.5 }` |
