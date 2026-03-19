# ----------------------------------
# Build runtime image
# ----------------------------------
FROM aproddevopsrc.azurecr.io/dotnet/sdk:8.0

WORKDIR /app

# Copia el contenido del proyecto al contenedor
COPY massive-custom-ccc .

# Actualiza los paquetes e instala las dependencias necesarias
RUN apt-get update && apt-get install -y --no-install-recommends \
    ca-certificates \
    libc6 \
    libgcc1 \
    libgssapi-krb5-2 \
    libicu72 \
    libssl3 \
    libstdc++6 \
    zlib1g \
    && rm -rf /var/lib/apt/lists/*

# Establece la zona horaria
RUN echo "America/Bogota" > /etc/timezone

# Define el punto de entrada del contenedor
ENTRYPOINT ["dotnet", "massive-custom-ccc.dll","--environment=Production"]
