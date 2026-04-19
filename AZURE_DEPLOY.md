# Despliegue en Azure

## Opción 1: Despliegue rápido con Azure CLI (RECOMENDADO)

### Paso 1: Instalar Azure CLI
- [Descargar Azure CLI para Windows](https://aka.ms/installazurecliwindows)

### Paso 2: Login en Azure
```powershell
az login
```

### Paso 3: Ejecutar script de despliegue
```powershell
cd c:\dev\open-test
.\.azure\deploy.sh
```

Listo. El script hace todo automáticamente:
- Crea Resource Group
- Crea App Service Plan (B1 = barato)
- Crea Web App
- Publica código
- Despliega

Tu API estará en: **https://taskapi-fcapuz.azurewebsites.net**

---

## Opción 2: Usando Azure Portal

1. Ve a [portal.azure.com](https://portal.azure.com)
2. Crea nuevo recurso → App Service
3. Configura:
   - **Suscripción**: Tu Azure Pass ($200)
   - **Grupo de Recursos**: Crear nuevo (rg-taskapi)
   - **Nombre**: taskapi-fcapuz
   - **Publicar**: Código
   - **Pila de tiempo de ejecución**: .NET 8
   - **Plan de App Service**: Crear nuevo (B1)
   - **Región**: East US (más barato)

4. Desplegar código:
   - En el App Service → Deployment Center
   - Conectar GitHub o Azure DevOps
   - Seleccionar este repo
   - GitHub Actions se configura automáticamente

---

## Opción 3: GitHub Actions + CI/CD (Automático)

### Paso 1: Obtener perfil de publicación

```powershell
# Reemplaza con tus valores
az webapp deployment list-publishing-profiles `
  --resource-group rg-taskapi `
  --name taskapi-fcapuz `
  --query "[?publishMethod=='MSDeploy'].publishProfile" `
  --output json | jq -r '.[0]' > publishprofile.xml
```

### Paso 2: Agregar secreto a GitHub

1. Repo → Settings → Secrets → New secret
2. Name: `AZURE_WEBAPP_PUBLISH_PROFILE`
3. Value: Contenido del `publishprofile.xml`

### Paso 3: Ya está - cada push a `main` despliega automáticamente

El archivo `.github/workflows/deploy.yml` ya está configurado (ver en GitHub Actions).

---

## Monitoreo y Logs

### Ver logs en tiempo real
```powershell
az webapp log tail --resource-group rg-taskapi --name taskapi-fcapuz
```

### Ver métricas
```powershell
# CPU, memoria, requests
az monitor metrics list --resource /subscriptions/{sub-id}/resourceGroups/rg-taskapi/providers/Microsoft.Web/sites/taskapi-fcapuz
```

### Habilitar Application Insights (gratis en nivel básico)
```powershell
az monitor app-insights component create \
  --app taskapi-insights \
  --location eastus \
  --resource-group rg-taskapi \
  --application-type web
```

---

## Costos estimados

Con $200 USD de crédito:

| Recurso | Tier | Costo/mes |
|---------|------|-----------|
| App Service (B1) | Básico | $12.17 |
| Application Insights | Free (5GB/day) | $0 |
| Almacenamiento (logs) | Estándar | ~$1 |
| **Total** | | **~$13/mes** |

**Con tu crédito:** 200 ÷ 13 = **15+ meses gratis**

---

## Troubleshooting

### Error: "Resource group not found"
```powershell
# Listar tus resource groups
az group list --query "[].name"
```

### Error: "Name already in use"
Usa un nombre único para tu app, ej: `taskapi-fcapuz-{random}`

### Error: ".NET 8 not available"
Cambia el runtime a una versión disponible:
```powershell
az webapp list-runtimes --os linux --output table
```

### Ver qué versión de .NET se desplegó
```powershell
curl https://taskapi-fcapuz.azurewebsites.net/api/tasks
```

### Limpiar recursos (si quieres borrar todo)
```powershell
# Esto BORRA el resource group y todos los recursos dentro
az group delete --name rg-taskapi --yes --no-wait
```

---

## Próximos pasos

1. **Agregar base de datos real**:
   ```bash
   # Azure SQL Database (tier gratuito disponible)
   az sql server create --name taskapi-sqlserver --resource-group rg-taskapi --admin-user admin --admin-password "ComplexPassword123!"
   ```

2. **Agregar autenticación**:
   - OAuth 2.0 con GitHub
   - Azure AD
   - JWT personalizado

3. **Agregar validación**:
   ```csharp
   dotnet add package FluentValidation
   ```

4. **Tests automatizados**:
   ```bash
   dotnet new xunit -n TaskApi.Tests
   ```

5. **Configurar alertas**:
   - Email si hay errores
   - Slack integration

---

## Recursos útiles

- [Azure App Service Docs](https://docs.microsoft.com/azure/app-service/)
- [ASP.NET Core en Azure](https://docs.microsoft.com/aspnet/core/tutorials/publish-to-azure-webapp-using-vscode)
- [Precios Azure](https://azure.microsoft.com/pricing/)
- [Azure CLI Reference](https://docs.microsoft.com/cli/azure/reference-index)
