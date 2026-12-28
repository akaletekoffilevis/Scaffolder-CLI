FROM mcr.microsoft.com/dotnet/runtime:10.0

# Utilise le binaire natif publié dans la dernière release GitHub
# (même artefact que les installations npm/Homebrew/Scoop/winget).
ARG CACHE_BUST=1
WORKDIR /app
RUN apt-get update \
 && apt-get install -y --no-install-recommends curl ca-certificates \
 && rm -rf /var/lib/apt/lists/* \
 && curl -fL "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/latest/download/scaffold-linux-x64.tar.gz" -o /tmp/scaffold.tar.gz \
 && tar -xzf /tmp/scaffold.tar.gz -C /app \
 && chmod +x /app/scaffold \
 && rm -f /tmp/scaffold.tar.gz

ENTRYPOINT ["./scaffold"]
