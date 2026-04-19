# Task Manager API

Una API REST simple para gestionar tareas, construida con ASP.NET Core 8 y Entity Framework Core.

## Características

- ✅ CRUD completo de tareas
- ✅ Swagger UI para documentación interactiva
- ✅ Base de datos en memoria (InMemory)
- ✅ CORS habilitado
- ✅ Logging integrado
- ✅ Lista para desplegar en Azure App Service

## Requisitos Previos

- .NET 8 SDK ([descargar](https://dotnet.microsoft.com/download/dotnet/8.0))
- Visual Studio Code (opcional pero recomendado)

## Ejecución Local

### 1. Clonar o navegar al proyecto
```bash
cd c:\dev\open-test
```

### 2. Restaurar dependencias
```bash
dotnet restore
```

### 3. Ejecutar la aplicación
```bash
dotnet run
```

La API estará disponible en `https://localhost:5001` (o el puerto que muestre en consola).

### 4. Acceder a Swagger UI
Abre en tu navegador: `https://localhost:5001/swagger/index.html`

## Endpoints disponibles

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/tasks` | Obtener todas las tareas |
| GET | `/api/tasks/{id}` | Obtener una tarea específica |
| POST | `/api/tasks` | Crear una nueva tarea |
| PUT | `/api/tasks/{id}` | Actualizar una tarea |
| DELETE | `/api/tasks/{id}` | Eliminar una tarea |

## Ejemplos de uso

### Crear una tarea
```bash
curl -X POST https://localhost:5001/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"title":"Aprender Azure","description":"Desplegar API en Azure"}'
```

### Obtener todas las tareas
```bash
curl https://localhost:5001/api/tasks
```

### Actualizar una tarea
```bash
curl -X PUT https://localhost:5001/api/tasks/1 \
  -H "Content-Type: application/json" \
  -d '{"title":"Aprender Azure","isCompleted":true}'
```

### Eliminar una tarea
```bash
curl -X DELETE https://localhost:5001/api/tasks/1
```

## Desplegar en Azure

### Opción 1: Usando Azure CLI (Recomendado)

#### Paso 1: Instalar Azure CLI
- [Descargar Azure CLI](https://docs.microsoft.com/cli/azure/install-azure-cli-windows)

#### Paso 2: Login en Azure
```bash
az login
```

#### Paso 3: Crear un Resource Group
```bash
az group create --name rg-taskapi --location eastus
```

#### Paso 4: Crear un App Service Plan (tier gratuito/B1)
```bash
az appservice plan create --name plan-taskapi --resource-group rg-taskapi --sku B1 --is-linux
```

#### Paso 5: Crear la App Service
```bash
az webapp create --resource-group rg-taskapi --plan plan-taskapi --name taskapi-fcapuz --runtime "DOTNETCORE|8.0"
```

#### Paso 6: Publicar el código
```bash
# Compilar en Release
dotnet publish -c Release -o ./publish

# Desplegar usando zip
cd publish
az webapp deployment source config-zip --resource-group rg-taskapi --name taskapi-fcapuz --src-path ../publish.zip
```

Alternativamente con az webapp up:
```bash
az webapp up --resource-group rg-taskapi --plan plan-taskapi --name taskapi-fcapuz --runtime "DOTNETCORE|8.0"
```

### Opción 2: Usando Visual Studio Code

1. Instala la extensión "Azure App Service"
2. Conecta tu cuenta Azure
3. Haz clic derecho en el proyecto → "Deploy to Web App"
4. Sigue el asistente

### Opción 3: GitHub Actions (CI/CD)

Crear archivo `.github/workflows/deploy.yml`:
```yaml
name: Deploy to Azure

on:
  push:
    branches: [ main ]

jobs:
  build-and-deploy:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'
    
    - name: Publish
      run: dotnet publish -c Release -o './publish'
    
    - name: Deploy
      uses: azure/webapps-deploy@v2
      with:
        app-name: taskapi-fcapuz
        publish-profile: ${{ secrets.AZURE_WEBAPP_PUBLISH_PROFILE }}
        package: './publish'
```

## Costos en Azure (con $200 de crédito)

Con tu crédito de $200 puedes:

| Servicio | Tier | Costo/mes | Meses |
|----------|------|-----------|-------|
| App Service Plan | B1 | ~$12 USD | 16+ meses |
| SQL Database | Básico | ~$5 USD | 40+ meses |
| Application Insights | Free tier | $0 | Ilimitado |

**Total estimado: ~$17/mes** → Tienes para 11+ meses sin gastar más.

## Próximos pasos

1. **Agregar autenticación**: JWT, Azure AD
2. **Agregar base de datos real**: Azure SQL Database o PostgreSQL
3. **Agregar validación**: FluentValidation
4. **Agregar tests**: xUnit, Moq
5. **Agregar CI/CD**: GitHub Actions, Azure DevOps Pipelines
6. **Monitoreo**: Application Insights

## Troubleshooting

### Error: "dotnet command not found"
- Verifica que .NET 8 SDK está instalado: `dotnet --version`
- Reinicia PowerShell después de instalar

### Error: "Port 5001 already in use"
```bash
dotnet run --urls "https://localhost:5002"
```

### Error al desplegar a Azure
```bash
# Verificar credenciales
az account show

# Listar apps
az webapp list --resource-group rg-taskapi
```

## Licencia

MIT

## Recursos

- [ASP.NET Core Docs](https://docs.microsoft.com/aspnet/core)
- [Azure App Service](https://docs.microsoft.com/azure/app-service)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [Azure CLI Docs](https://docs.microsoft.com/cli/azure)
