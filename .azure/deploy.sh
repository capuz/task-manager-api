#!/bin/bash

# Script para desplegar Task Manager API a Azure App Service
# Uso: ./deploy.sh [resource-group] [app-name] [region]

RESOURCE_GROUP=${1:-"rg-taskapi"}
APP_NAME=${2:-"taskapi-fcapuz"}
REGION=${3:-"eastus"}
PLAN_NAME="plan-taskapi"

echo "🚀 Iniciando despliegue de Task Manager API a Azure"
echo "   Recurso: $RESOURCE_GROUP"
echo "   App: $APP_NAME"
echo "   Región: $REGION"
echo ""

# 1. Verificar que estamos loggeados en Azure
echo "✓ Verificando credenciales de Azure..."
if ! az account show > /dev/null 2>&1; then
    echo "❌ No estás loggeado en Azure. Ejecuta: az login"
    exit 1
fi

# 2. Crear resource group
echo "✓ Creando/Verificando Resource Group..."
az group create --name $RESOURCE_GROUP --location $REGION

# 3. Crear App Service Plan (B1 = $12/mes, muy barato)
echo "✓ Creando/Verificando App Service Plan..."
az appservice plan create \
    --name $PLAN_NAME \
    --resource-group $RESOURCE_GROUP \
    --sku B1 \
    --is-linux \
    2>/dev/null || echo "   (App Service Plan ya existe)"

# 4. Crear la Web App
echo "✓ Creando/Verificando Web App..."
az webapp create \
    --resource-group $RESOURCE_GROUP \
    --plan $PLAN_NAME \
    --name $APP_NAME \
    --runtime "DOTNETCORE|8.0" \
    2>/dev/null || echo "   (Web App ya existe)"

# 5. Publicar la aplicación
echo "✓ Publicando aplicación (.NET Release build)..."
dotnet publish -c Release -o ./publish

# 6. Comprimir para desplegar
echo "✓ Comprimiendo archivos para desplegar..."
cd publish
Compress-Archive -Path * -DestinationPath ../taskapi.zip -Force 2>/dev/null || zip -r ../taskapi.zip . > /dev/null
cd ..

# 7. Desplegar a Azure
echo "✓ Desplegando a Azure App Service..."
az webapp deployment source config-zip \
    --resource-group $RESOURCE_GROUP \
    --name $APP_NAME \
    --src-path ./taskapi.zip

echo ""
echo "✅ ¡Despliegue completado!"
echo ""
echo "📊 Tu API está en: https://$APP_NAME.azurewebsites.net"
echo "📖 Swagger UI: https://$APP_NAME.azurewebsites.net/swagger/index.html"
echo ""
echo "💰 Costo estimado: ~$12 USD/mes"
echo "💳 Tienes $200 USD de crédito → Aprox. 16+ meses gratis"
echo ""
echo "Próximos pasos:"
echo "  1. Prueba la API: curl https://$APP_NAME.azurewebsites.net/api/tasks"
echo "  2. Monitorea logs: az webapp log tail -n 50 -g $RESOURCE_GROUP -n $APP_NAME"
echo "  3. Configura CI/CD con GitHub Actions (ver README.md)"
