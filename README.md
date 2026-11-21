# NODO Cursos

Aplicación full stack para administrar una oferta académica. Incluye búsqueda, detalle, creación, edición, cambio de estado y eliminación de cursos.

## Estructura

```text
Proyecto_Desarrollo/
├── Front/                    # Angular standalone + Bootstrap
│   └── src/app/
│       ├── core/             # Configuración global e inyección
│       ├── layout/           # Cabecera y pie de la aplicación
│       ├── shared/           # Servicios y componentes reutilizables
│       └── features/courses/ # Modelos, acceso a datos, componentes y páginas
└── Back/
    └── NodoCursos.Api/       # ASP.NET Core Web API
        ├── Application/      # Casos de uso y reglas de aplicación
        ├── Contracts/        # DTO de entrada y salida
        ├── Controllers/      # Endpoints HTTP
        ├── Domain/           # Entidades del dominio
        └── Infrastructure/   # Persistencia local en JSON
```

## Ejecutar localmente

En una terminal:

```bash
cd Back
dotnet run --project NodoCursos.Api
```

En otra terminal:

```bash
cd Front
npm install
npm start
```

Abre `http://localhost:4200`. La API se ejecuta en `http://localhost:5080`.

## Bootstrap

El frontend utiliza Bootstrap 5.3 como base visual y responsiva. La implementación incluye su grid (`container-fluid`, `row` y `col-*`), utilidades flexibles y de espaciado, formularios, botones, alertas, badges, cards, switches y spinners. Los estilos propios de NODO extienden estos componentes mediante los tokens definidos en `Front/src/styles.css`.

## Flujo de ramas

Consulta [CONTRIBUTING.md](CONTRIBUTING.md) antes de comenzar una tarea.
