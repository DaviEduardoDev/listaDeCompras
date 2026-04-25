#!/usr/bin/env bash
# ══════════════════════════════════════════════════════════════════════════
#  deploy.sh — Script de deploy para ShoppingListApp
#  Uso: chmod +x deploy.sh && ./deploy.sh
# ══════════════════════════════════════════════════════════════════════════
set -euo pipefail

# ── Cores para output ────────────────────────────────────────────────────
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

# ── Configurações ────────────────────────────────────────────────────────
APP_NAME="shopping-list-app"
COMPOSE_FILE="docker-compose.yml"
DATA_VOLUME="shoppinglistapp_shopping_data"

# ── Funções utilitárias ──────────────────────────────────────────────────
log()   { echo -e "${CYAN}[$(date +'%H:%M:%S')]${NC} $1"; }
ok()    { echo -e "${GREEN}  ✔ $1${NC}"; }
warn()  { echo -e "${YELLOW}  ⚠ $1${NC}"; }
fail()  { echo -e "${RED}  ✖ $1${NC}"; exit 1; }

# ── Verificar pré-requisitos ─────────────────────────────────────────────
command -v git            >/dev/null 2>&1 || fail "Git não encontrado. Instale com: sudo apt install git"
command -v docker         >/dev/null 2>&1 || fail "Docker não encontrado. Instale em: https://docs.docker.com/engine/install/ubuntu/"
command -v docker compose >/dev/null 2>&1 || fail "Docker Compose (plugin) não encontrado."

echo ""
echo -e "${CYAN}═══════════════════════════════════════════════${NC}"
echo -e "${CYAN}   🛒  Deploy — ShoppingListApp${NC}"
echo -e "${CYAN}═══════════════════════════════════════════════${NC}"
echo ""

# ══════════════════════════════════════════════════════════════════════════
#  1. Git Pull — Buscar alterações mais recentes
# ══════════════════════════════════════════════════════════════════════════
log "📥 Buscando alterações do repositório..."

if [ -d ".git" ] || git rev-parse --git-dir >/dev/null 2>&1; then
    git pull --ff-only || { warn "git pull falhou. Verifique conflitos manualmente."; }
    ok "Repositório atualizado"
else
    warn "Não é um repositório Git. Pulando git pull."
fi

echo ""

# ══════════════════════════════════════════════════════════════════════════
#  2. Parar e remover containers antigos
# ══════════════════════════════════════════════════════════════════════════
log "🛑 Parando containers existentes..."

if docker compose -f "$COMPOSE_FILE" ps -q 2>/dev/null | grep -q .; then
    docker compose -f "$COMPOSE_FILE" down --remove-orphans
    ok "Containers antigos removidos"
else
    ok "Nenhum container em execução"
fi

echo ""

# ══════════════════════════════════════════════════════════════════════════
#  3. Construir nova imagem
# ══════════════════════════════════════════════════════════════════════════
log "🔨 Construindo nova imagem Docker..."

docker compose -f "$COMPOSE_FILE" build --no-cache
ok "Imagem construída com sucesso"

echo ""

# ══════════════════════════════════════════════════════════════════════════
#  4. Ajustar permissões do volume SQLite
# ══════════════════════════════════════════════════════════════════════════
log "🔐 Configurando permissões do volume de dados..."

# Obter o mountpoint real do volume Docker
VOLUME_PATH=$(docker volume inspect "$DATA_VOLUME" --format '{{ .Mountpoint }}' 2>/dev/null || true)

if [ -z "$VOLUME_PATH" ]; then
    # Volume ainda não existe — criar antes do primeiro up
    docker volume create "$DATA_VOLUME" >/dev/null 2>&1
    VOLUME_PATH=$(docker volume inspect "$DATA_VOLUME" --format '{{ .Mountpoint }}')
    ok "Volume criado: $DATA_VOLUME"
fi

# Aplicar permissões: o user $APP_UID (1654 por padrão no aspnet:10.0) precisa de rw
sudo chown -R 1654:1654 "$VOLUME_PATH" 2>/dev/null || warn "Não foi possível alterar owner (sem sudo?)."
sudo chmod -R 755 "$VOLUME_PATH" 2>/dev/null || warn "Não foi possível alterar permissões."
ok "Permissões aplicadas em $VOLUME_PATH"

echo ""

# ══════════════════════════════════════════════════════════════════════════
#  5. Subir serviço em modo daemon
# ══════════════════════════════════════════════════════════════════════════
log "🚀 Iniciando serviço em background..."

docker compose -f "$COMPOSE_FILE" up -d
ok "Container em execução"

echo ""

# ══════════════════════════════════════════════════════════════════════════
#  6. Status final
# ══════════════════════════════════════════════════════════════════════════
log "📋 Status do deploy:"
echo ""
docker compose -f "$COMPOSE_FILE" ps
echo ""

CONTAINER_STATUS=$(docker inspect -f '{{.State.Status}}' "$APP_NAME" 2>/dev/null || echo "unknown")

if [ "$CONTAINER_STATUS" = "running" ]; then
    echo -e "${GREEN}═══════════════════════════════════════════════${NC}"
    echo -e "${GREEN}   ✅  Deploy concluído com sucesso!${NC}"
    echo -e "${GREEN}   🌐  http://localhost:5001${NC}"
    echo -e "${GREEN}═══════════════════════════════════════════════${NC}"
else
    echo -e "${RED}═══════════════════════════════════════════════${NC}"
    echo -e "${RED}   ❌  Container não está running ($CONTAINER_STATUS)${NC}"
    echo -e "${RED}   📄  Verifique os logs: docker logs $APP_NAME${NC}"
    echo -e "${RED}═══════════════════════════════════════════════${NC}"
    exit 1
fi

echo ""
