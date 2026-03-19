dotnet restore
dotnet build microservice/microservice.csproj -c Release
dotnet publish microservice/microservice.csproj -c Release --output publish_output
mkdir -p publish_output/deploy
# ---------------------------------------
# --- DESPLEGAR AKS  ---
# ---------------------------------------
cp despliegue/Dockerfile/Dockerfile publish_output/deploy
cp despliegue/desarrollo/deployment.yml publish_output/deploy/deployment-test.yml
