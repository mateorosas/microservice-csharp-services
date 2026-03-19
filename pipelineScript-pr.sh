# ---------------------------------------
# --- SCRIPT PIPELINE PRODUCTION DEV  ---
# ---  USE FOR DEPLOYMENT PIPELINE    ---
# ---------------------------------------
mkdir artifact
mkdir artifact/deploy
mkdir artifact/src

dotnet restore
dotnet build microservice/microservice.csproj -c Release
dotnet publish microservice/microservice.csproj -c Release --output artifact/src
# ---------------------------------------
# --- DESPLEGAR AKS  ---
# ---------------------------------------
cp despliegue/desarrollo/deployment.yml artifact/deploy/deployment-dev.yml
cp despliegue/Dockerfile/Dockerfile artifact/deploy/Dockerfile
