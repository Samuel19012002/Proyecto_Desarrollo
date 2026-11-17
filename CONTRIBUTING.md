# Guía de contribución

Este documento define las reglas de trabajo para el repositorio.

## Ramas permanentes

### `Main`

Contiene las versiones estables del proyecto.

- No se trabaja directamente sobre esta rama.
- Recibe cambios únicamente desde `Develop`.
- Se actualiza cuando existe una entrega estable.

### `Develop`

Es la rama principal de integración.

- Todas las ramas de trabajo se crean desde `Develop`.
- Todos los Pull Requests de tareas apuntan hacia `Develop`.
- No se deben hacer cambios directamente, excepto ajustes administrativos acordados por el equipo.

## Iniciales del colaborador

Las iniciales se forman con:

1. La primera letra del primer nombre.
2. La primera letra del primer apellido.
3. La primera letra del segundo apellido.

Ejemplos:

```text
Samuel Rivadeneira Alcivar → SRA
Antonella Rendón Orozco    → ARO
```

## Nombres de ramas

Formato:

```text
<INICIALES>/<NombreDeLaTarea>
```

El nombre de la tarea debe:

- Estar escrito en inglés.
- Utilizar PascalCase.
- No contener espacios.
- No contener guiones.
- Describir una sola tarea.

Ejemplos:

```text
ARO/FirstIssue
SRA/CourseList
SRA/CourseForm
ARO/BootstrapSetup
```

## Crear una rama

Primero se debe actualizar `Develop`:

```bash
git switch Develop
git pull origin Develop
```

Después se crea la rama:

```bash
git switch -c ARO/FirstIssue
```

Y se publica:

```bash
git push -u origin ARO/FirstIssue
```

## Commits

Los mensajes de commit deben:

- Estar escritos en inglés.
- Describir claramente el cambio.
- Comenzar con un verbo en presente.
- Representar un cambio coherente.
- Evitar mensajes genéricos como `changes`, `update` o `things`.

Ejemplos:

```text
Initialize Angular frontend
Configure Bootstrap global styles
Add global color tokens
Correct Bootstrap stylesheet order
```

## Pull Requests

Las ramas de trabajo apuntan hacia `Develop`:

```text
ARO/FirstIssue → Develop
SRA/CourseList → Develop
```

Para una entrega estable:

```text
Develop → Main
```

Una rama de trabajo nunca debe apuntar directamente hacia `Main`.

Cada Pull Request debe:

- Tener como base la rama correcta.
- Describir los cambios realizados.
- Relacionar el Issue correspondiente.
- Compilar sin errores.
- No incluir cambios fuera del alcance de la tarea.
- Ser revisado antes de integrarse.

## Después del merge

- Eliminar la rama de trabajo integrada.
- Actualizar `Develop`.
- No reutilizar una rama ya integrada.
- Crear una nueva rama para cada tarea.
- Después de promover `Develop` hacia `Main`, volver a alinear ambas ramas.
