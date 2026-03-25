# Use Cases

## Use Case: Agregar un Activo (Add Asset)

### Descripción

Este caso de uso permite la creación y almacenamiento de un nuevo activo en el sistema de gestión de inventarios. Se genera un identificador de activo (`AssetId`) basado en el año y un número consecutivo, y se almacena la información del activo en la base de datos.

### Endpoint

**URL:**\
`inventory-api/assets`

**Método:**\
`POST`

### Componentes

- **Caso de Uso:** `AddAssetUseCase`
- **Interfaz:** `IAddAsset`
- **Controlador/Endpoint:** `AssetsController`
- **Repositorio asociado:** `EquipmentRepository`
- **Procedimientos almacenados asociados:**
  - `spInsertAsset`
- **Tabla asociada:** `Asset`

### Flujo de Proceso

1. Se recibe una solicitud `POST` con los detalles del activo.
2. Se obtiene el número consecutivo correspondiente para la fecha actual.
3. Se genera el `AssetId` en formato `APDYY-NNNN`.
4. Se almacena el `AssetId` en la tabla `Asset`.
5. Se selecciona la estrategia de almacenamiento adecuada según el tipo de activo.
6. Se almacena la información en la tabla correspondiente al tipo de activo.
7. Se confirma la transacción y se devuelve el `AssetId` generado.

### Estructura del JSON esperado

```json
{
  "assetType": 4,
  "statusAsset": "Agregado",
  "metadata": {
    "name": "Laptop Dell XPS 13",
    "brand": "Dell",
    "model": "XPS 13 9310",
    "serialNumber": "SN123456789"
  }
}
```

### Estructura del JSON de respuesta

```json
{
  "status": 200,
  "message": "Activo registrado exitosamente",
  "data": {
    "assetId": "APD24-0001",
    "createdAt": "2024-02-17T12:00:00Z"
  }
}
```

### Diagrama del Proceso

A continuación, se incluirá un diagrama del flujo del proceso de agregación de activos en futuras versiones de la documentación.

![addasset.png](/.attachments/addasset-e0199134-e5d2-49b2-95af-313ec1da7bfc.png)





```plantuml
@startuml
actor Usuario
participant "API Gateway" as API
participant "AssetsController" as Controller
participant "AddAssetUseCase" as UseCase
participant "EquipmentRepository" as Repository
database "Base de Datos" as DB

Usuario -> API : POST /inventory-api/assets
API -> Controller : Procesar solicitud
Controller -> UseCase : Ejecutar caso de uso
UseCase -> Repository : Obtener número consecutivo
Repository -> DB : Consultar último AssetId
DB --> Repository : Retorna número consecutivo
UseCase -> UseCase : Generar AssetId (APDYY-NNNN)
UseCase -> Repository : Guardar AssetId en la tabla Asset
Repository -> DB : Insertar nuevo activo
DB --> Repository : Confirmar inserción
UseCase -> UseCase : Seleccionar estrategia de almacenamiento
UseCase -> Repository : Guardar datos en tabla de tipo de activo
Repository -> DB : Insertar datos adicionales
DB --> Repository : Confirmar inserción
UseCase -> Controller : Retornar AssetId generado
Controller -> API : Responder con JSON de éxito
API -> Usuario : Retorna AssetId
@enduml
```
