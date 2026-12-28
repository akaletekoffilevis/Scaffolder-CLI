FROM mcr.microsoft.com/dotnet/runtime:10.0

# Utilise le binaire natif publié dans la dernière release GitHub
# (même artefact que les installations npm/Homebrew/Scoop/winget).
ARG CACHE_BUST=1
WORKDIR /app
ADD https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/latest/download/scaffold-linux-x64.tar.gz /app/
RUN chmod +x /app/scaffold

ENTRYPOINT ["./scaffold"]
