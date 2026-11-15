# Guía de contribución

Este documento define las reglas de trabajo para el repositorio.

## Ramas permanentes

### `Main`

Contiene las versiones estables del proyecto. No se debe trabajar directamente en esta rama. Los cambios llegan a `Main` mediante un Pull Request desde `Develop`.

### `Develop`

Es la rama de integración. Todas las ramas de trabajo deben crearse desde una versión actualizada de `Develop` y regresar a ella mediante un Pull Request.

## Iniciales del colaborador

Las siglas se forman con:

1. La primera letra del primer nombre.
2. La primera letra del primer apellido.
3. La primera letra del segundo apellido.

Ejemplo:

```text
Samuel Rivadeneira Alcivar → SRA
```

Cada integrante debe utilizar sus propias iniciales al nombrar sus ramas.

## Nombres de ramas

Formato:

```text
<INICIALES>_<TIPO>/<NombreEnPascalCase>
```

Tipos permitidos:

```text
Feat
Fix
Bug
```

Ejemplos:

```text
SRA_Feat/InitialFrontendSetup
SRA_Fix/FormValidation
SRA_Bug/CourseStatus
```

Reglas:

- Utilizar las iniciales del primer nombre y los dos apellidos.
- Escribir el tipo como `Feat`, `Fix` o `Bug`.
- Escribir el nombre descriptivo en inglés.
- Utilizar PascalCase en el nombre descriptivo.
- No utilizar espacios ni guiones en el nombre descriptivo.
- Cada rama debe atender una sola tarea.

## Commits

Los mensajes deben estar escritos en inglés y comenzar con uno de estos prefijos en minúsculas:

```text
feat:
fix:
bug:
```

Ejemplos:

```text
feat: initialize Angular frontend
feat: add Bootstrap theme variables
fix: correct course form validation
bug: resolve incorrect course status
```

Cada commit debe representar un cambio coherente. Se deben evitar mensajes genéricos como `changes`, `update` o `fix`.

## Flujo de trabajo

Actualizar `Develop` antes de comenzar:

```bash
git switch Develop
git pull origin Develop
```

Crear una rama de trabajo:

```bash
git switch -c SRA_Feat/InitialFrontendSetup
```

Publicarla:

```bash
git push -u origin SRA_Feat/InitialFrontendSetup
```

Destinos de los Pull Requests:

```text
<INICIALES>_Feat/* → Develop
<INICIALES>_Fix/*  → Develop
<INICIALES>_Bug/*  → Develop
Develop            → Main
```

Las ramas de trabajo nunca deben apuntar directamente hacia `Main`.

## Después del merge

- Eliminar la rama de trabajo que ya fue integrada.
- Actualizar la rama local `Develop`.
- No continuar trabajando en una rama ya integrada.
- Crear cada nueva rama desde `Develop`.
- Después de promover `Develop` hacia `Main`, volver a alinear `Develop` con `Main` mediante fast-forward.

## Pull Requests

Cada Pull Request debe:

- Tener como base la rama correcta.
- Describir claramente los cambios.
- Relacionar el Issue correspondiente.
- Compilar sin errores.
- Respetar las convenciones de ramas y commits.
- No incluir cambios fuera del alcance de la tarea.
- Ser revisado antes de integrarse.
