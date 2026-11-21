# NODO Cursos API

API REST construida con ASP.NET Core para administrar la oferta académica.

## Ejecutar

```bash
dotnet run --project NodoCursos.Api
```

La API queda disponible en `http://localhost:5080/api/cursos`. Los datos se guardan en `NodoCursos.Api/Data/courses.json`, creado automáticamente en la primera ejecución.

## Endpoints

| Método | Ruta | Acción |
| --- | --- | --- |
| GET | `/api/cursos?search=` | Lista y filtra cursos |
| GET | `/api/cursos/{id}` | Obtiene un curso |
| POST | `/api/cursos` | Crea un curso |
| PUT | `/api/cursos/{id}` | Edita un curso |
| PATCH | `/api/cursos/{id}/estado` | Cambia su estado |
| DELETE | `/api/cursos/{id}` | Elimina un curso |
