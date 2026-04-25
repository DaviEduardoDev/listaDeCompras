# ══════════════════════════════════════════════════════════════════════════
#  Stage 1 — Build (SDK)
# ══════════════════════════════════════════════════════════════════════════
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar apenas o .csproj primeiro para cache de restore
COPY ShoppingListApp.csproj ./
RUN dotnet restore

# Copiar o restante do código e compilar em Release
COPY . ./
RUN dotnet publish -c Release -o /app/publish

# ══════════════════════════════════════════════════════════════════════════
#  Stage 2 — Runtime (ASP.NET)
# ══════════════════════════════════════════════════════════════════════════
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Criar diretório dedicado para dados persistentes (SQLite)
RUN mkdir -p /app/data && chown -R $APP_UID:$APP_UID /app/data

# Copiar artefatos publicados do stage de build
COPY --from=build --chown=$APP_UID:$APP_UID /app/publish ./

# Porta padrão da aplicação
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Usuário não-root para segurança em produção
USER $APP_UID
ENTRYPOINT ["dotnet", "ShoppingListApp.dll"]
