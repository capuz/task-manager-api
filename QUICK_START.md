# ⚡ Quick Start - Task Manager API

Tu API .NET está **lista para desplegar** en Azure con $200 de crédito.

## 📦 Qué tenemos

✅ **API REST** completa (CRUD de tareas)  
✅ **Swagger UI** para documentación interactiva  
✅ **Base de datos en memoria** (lista para migrar a SQL)  
✅ **Código compilable** (sin errores)  
✅ **Docker support** (Dockerfile incluido)  
✅ **CI/CD configurado** (Azure Pipelines + GitHub Actions)  

---

## 🚀 Deploy en 5 minutos

### 1. Instalar Azure CLI
```powershell
# Descargar: https://aka.ms/installazurecliwindows
# O con Chocolatey:
choco install azure-cli
```

### 2. Login en Azure
```powershell
az login
```

Se abrirá tu navegador. Selecciona tu cuenta con $200 de crédito.

### 3. Ejecutar despliegue
```powershell
cd c:\dev\open-test
.\.azure\deploy.sh
```

**Eso es todo.** El script hace:
- Crea Resource Group
- Crea App Service (B1 = $12/mes)
- Publica código
- Despliega automáticamente

### 4. Tu API estará en
```
https://taskapi-fcapuz.azurewebsites.net
```

**Prueba:**
```powershell
curl https://taskapi-fcapuz.azurewebsites.net/api/tasks
```

---

## 📊 Costos

| Mes | Costo | Crédito Restante |
|-----|-------|------------------|
| 1   | $12   | $188              |
| 6   | $72   | $128              |
| 12  | $144  | $56               |
| 16  | $192  | $8                |
| 17  | $204  | **AGOTADO** ⚠️     |

Con $200 tienes **~16 meses gratis**.

---

## 🔧 Desarrollo local

### Ejecutar en tu máquina
```powershell
cd c:\dev\open-test
dotnet run
```

Abre: `https://localhost:5001/swagger/index.html`

### Crear una tarea
```powershell
$body = @{
    title = "Aprender Azure"
    description = "Desplegar API en Azure"
} | ConvertTo-Json

curl -X POST https://localhost:5001/api/tasks `
  -ContentType "application/json" `
  -Body $body
```

### Ver todas las tareas
```powershell
curl https://localhost:5001/api/tasks
```

---

## 📁 Estructura del proyecto

```
c:\dev\open-test\
├── Controllers/
│   └── TasksController.cs      # Endpoints de API
├── Models/
│   └── Task.cs                 # Modelo de datos
├── Data/
│   └── TaskDbContext.cs        # Base de datos
├── Program.cs                  # Configuración
├── TaskApi.csproj              # Configuración .NET
├── Dockerfile                  # Para containers
├── .azure/
│   └── deploy.sh              # Script de despliegue
├── AZURE_DEPLOY.md            # Docs de despliegue
├── azure-pipelines.yml        # CI/CD (Azure DevOps)
└── README.md                  # Docs completos
```

---

## 🔄 CI/CD (Automático)

Cuando hagas `git push` a `main`:

**Azure Pipelines** (en dev.azure.com):
1. Compila el código
2. Ejecuta tests
3. Publica a Azure automáticamente

```yaml
# Ver: azure-pipelines.yml
```

O **GitHub Actions** si usas GitHub:
```yaml
# Ver: .github/workflows/deploy.yml
```

---

## 📚 Próximos pasos

### 1. Agregar base de datos SQL real
```csharp
// En appsettings.json
"ConnectionStrings": {
  "DefaultConnection": "Server=tcp:server.database.windows.net;..."
}

// En Program.cs
options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"))
```

### 2. Agregar validación
```bash
dotnet add package FluentValidation
```

### 3. Agregar autenticación (JWT)
```bash
dotnet add package System.IdentityModel.Tokens.Jwt
```

### 4. Agregar tests
```bash
dotnet new xunit -n TaskApi.Tests
dotnet add TaskApi.Tests reference TaskApi
```

### 5. Monitorear en Azure
```powershell
# Ver logs en tiempo real
az webapp log tail -g rg-taskapi -n taskapi-fcapuz

# Habilitar Application Insights
az monitor app-insights component create --app taskapi-insights --location eastus -g rg-taskapi
```

---

## ⚠️ Importante

- **No compartas** tus credenciales de Azure
- **Limpia** recursos que no uses (`az group delete`)
- **Monitorea** tu crédito en [portal.azure.com](https://portal.azure.com)
- **Haz backup** de datos importantes

---

## 🆘 Troubleshooting

### Error: "dotnet: The term 'dotnet' is not recognized"
Instala [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) y reinicia PowerShell.

### Error: "Port 5001 already in use"
```powershell
dotnet run --urls "https://localhost:5002"
```

### Error: "No subscription found"
```powershell
az account list  # Ver suscripciones
az account set --subscription "{id}"
```

### Ver logs de despliegue
```powershell
az webapp log tail -g rg-taskapi -n taskapi-fcapuz
```

---

## 📞 Recursos

- [ASP.NET Core Docs](https://docs.microsoft.com/aspnet/core)
- [Azure App Service](https://docs.microsoft.com/azure/app-service)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [Azure CLI](https://docs.microsoft.com/cli/azure)
- [Mi Azure DevOps](https://dev.azure.com/fcapuz)

---

**¡Listo! Tu API está lista para conquistar Azure. 🚀**

Cualquier pregunta, revisa [AZURE_DEPLOY.md](AZURE_DEPLOY.md) o [README.md](README.md).
