# PraxisERP Demo API

Proyecto de práctica desarrollado en C# y .NET 10 inspirado en funcionalidades habituales de un ERP empresarial.

El objetivo del proyecto es aplicar conceptos utilizados en entornos profesionales como Clean Architecture, Repository Pattern, Entity Framework Core, SQL Server, Dependency Injection y diseño de APIs REST.

## Tecnologías

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Clean Architecture
- Repository Pattern
- Dependency Injection

## Funcionalidades implementadas

### Clientes

- Obtener listado de clientes

### Productos

- Obtener listado de productos
- Consulta de productos almacenados

### Pedidos

- Crear pedidos
- Obtener todos los pedidos
- Obtener un pedido por identificador
- Gestión de líneas de pedido

### Stock

- Validación de stock disponible antes de realizar una venta
- Descuento automático de stock al crear pedidos
- Registro automático de movimientos de stock

## Arquitectura

La solución está organizada siguiendo una estructura de capas:

```text
CSI_Demo_Test.API
CSI_Demo_Test.Application
CSI_Demo_Test.Domain
CSI_Demo_Test.Infrastructure
CSI_Demo_Test.Shared
```

### Domain

Contiene:

- Entidades
- Interfaces de repositorio
- Reglas de negocio

### Application

Contiene:

- Servicios
- DTOs
- Casos de uso

### Infrastructure

Contiene:

- Entity Framework Core
- Repositorios
- Persistencia SQL Server

### API

Contiene:

- Controllers
- Endpoints REST
- Configuración de dependencias

## Base de datos

Tablas principales:

- Clientes
- Productos
- Pedidos
- LineasPedido
- MovimientosStock

## Endpoints disponibles

### Clientes

```http
GET /api/clientes
```

### Productos

```http
GET /api/productos
```

### Pedidos

```http
GET /api/pedidos

GET /api/pedidos/{id}

POST /api/pedidos
```

## Ejemplo de creación de pedido

```json
{
  "clienteId": 1,
  "lineas": [
    {
      "productoId": 1,
      "cantidad": 2
    }
  ]
}
```

## Próximas mejoras

- Consulta de movimientos de stock
- Estados de pedido
- Cancelación de pedidos
- Reposición automática de stock
- Transacciones de base de datos
- Autenticación y autorización
- Pruebas unitarias

## Autor

Fernando Ortiz
