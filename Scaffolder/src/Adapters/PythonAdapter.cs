using Scaffolder.Services;

namespace Scaffolder.Adapters;

public class PythonAdapter : IAdapter
{
    public string Name => "python";
    public string Description => "Projets Python (FastAPI, Django, CLI, package)";
    public string[] Languages => ["python"];
    public string[] SubTemplates => ["fastapi", "django", "cli", "package"];
    public bool IsAvailable => ProcessService.CommandExists("python") || ProcessService.CommandExists("python3");

    public async Task<(int ExitCode, string Message)> ScaffoldAsync(
        string name, string outputDir, string subTemplate, string? language)
    {
        Directory.CreateDirectory(outputDir);

        var tpl = string.IsNullOrWhiteSpace(subTemplate) ? "fastapi" : subTemplate.Trim().ToLowerInvariant();

        switch (tpl)
        {
            case "fastapi":
                await GenerateFastApi(outputDir, name);
                break;
            case "django":
                await GenerateDjango(outputDir, name);
                break;
            case "cli":
                await GenerateCli(outputDir, name);
                break;
            case "package":
                await GeneratePackage(outputDir, name);
                break;
            default:
                await GenerateFastApi(outputDir, name);
                break;
        }

        return (0, $"Projet Python ({tpl}) créé avec succès");
    }

    private static async Task GenerateFastApi(string outputDir, string name)
    {
        var pkg = SanitizeName(name);

        // main.py
        File.WriteAllText(Path.Combine(outputDir, "main.py"), $$"""
        from fastapi import FastAPI
        from fastapi.middleware.cors import CORSMiddleware

        app = FastAPI(title="{{name}}", version="0.1.0")

        app.add_middleware(
            CORSMiddleware,
            allow_origins=["*"],
            allow_credentials=True,
            allow_methods=["*"],
            allow_headers=["*"],
        )


        @app.get("/")
        async def root():
            return {"message": "Welcome to {{name}} API"}


        @app.get("/health")
        async def health():
            return {"status": "ok"}
        """);

        // requirements.txt
        File.WriteAllText(Path.Combine(outputDir, "requirements.txt"), """
        fastapi>=0.115.0
        uvicorn[standard]>=0.32.0
        pydantic>=2.9.0
        python-dotenv>=1.0.0
        """);

        // .env
        File.WriteAllText(Path.Combine(outputDir, ".env"), """
        APP_NAME=app
        DEBUG=true
        HOST=0.0.0.0
        PORT=8000
        """);

        // .env.example
        File.WriteAllText(Path.Combine(outputDir, ".env.example"), """
        APP_NAME=app
        DEBUG=true
        HOST=0.0.0.0
        PORT=8000
        """);

        // Dockerfile
        File.WriteAllText(Path.Combine(outputDir, "Dockerfile"), """
        FROM python:3.12-slim
        WORKDIR /app
        COPY requirements.txt .
        RUN pip install --no-cache-dir -r requirements.txt
        COPY . .
        EXPOSE 8000
        CMD ["uvicorn", "main:app", "--host", "0.0.0.0", "--port", "8000"]
        """);

        // .gitignore
        File.WriteAllText(Path.Combine(outputDir, ".gitignore"), """
        __pycache__/
        *.py[cod]
        .env
        .venv/
        venv/
        dist/
        build/
        *.egg-info/
        .pytest_cache/
        """);

        // README
        File.WriteAllText(Path.Combine(outputDir, "README.md"), $$"""
        # {{name}}

        API FastAPI générée par Scaffolder.

        ## Démarrage

        ```bash
        python -m venv .venv
        source .venv/bin/activate  # ou .venv\\Scripts\\activate sur Windows
        pip install -r requirements.txt
        uvicorn main:app --reload
        ```

        ## Documentation

        - Swagger UI : http://localhost:8000/docs
        - ReDoc : http://localhost:8000/redoc

        ## Docker

        ```bash
        docker build -t {{name}} .
        docker run -p 8000:8000 {{name}}
        ```
        """);

        // tests
        var testsDir = Path.Combine(outputDir, "tests");
        Directory.CreateDirectory(testsDir);
        File.WriteAllText(Path.Combine(testsDir, "test_main.py"), $$"""
        from fastapi.testclient import TestClient
        from main import app

        client = TestClient(app)


        def test_root():
            response = client.get("/")
            assert response.status_code == 200
            assert "message" in response.json()


        def test_health():
            response = client.get("/health")
            assert response.status_code == 200
            assert response.json()["status"] == "ok"
        """);

        await Task.CompletedTask;
    }

    private static async Task GenerateDjango(string outputDir, string name)
    {
        var pkg = SanitizeName(name);

        File.WriteAllText(Path.Combine(outputDir, "manage.py"), $$"""
        #!/usr/bin/env python
        import os
        import sys

        def main():
            os.environ.setdefault("DJANGO_SETTINGS_MODULE", "{{pkg}}.settings")
            try:
                from django.core.management import execute_from_command_line
            except ImportError as exc:
                raise ImportError("Couldn't import Django.") from exc
            execute_from_command_line(sys.argv)

        if __name__ == "__main__":
            main()
        """);

        var projectDir = Path.Combine(outputDir, pkg);
        Directory.CreateDirectory(projectDir);
        File.WriteAllText(Path.Combine(projectDir, "__init__.py"), "");
        File.WriteAllText(Path.Combine(projectDir, "settings.py"), $$"""
        import os
        from pathlib import Path

        BASE_DIR = Path(__file__).resolve().parent.parent
        SECRET_KEY = os.environ.get("SECRET_KEY", "dev-secret-key-change-in-production")
        DEBUG = os.environ.get("DEBUG", "true").lower() == "true"
        ALLOWED_HOSTS = ["*"]

        INSTALLED_APPS = [
            "django.contrib.admin",
            "django.contrib.auth",
            "django.contrib.contenttypes",
            "django.contrib.sessions",
            "django.contrib.messages",
            "django.contrib.staticfiles",
        ]

        MIDDLEWARE = [
            "django.middleware.security.SecurityMiddleware",
            "django.contrib.sessions.middleware.SessionMiddleware",
            "django.middleware.common.CommonMiddleware",
            "django.middleware.csrf.CsrfViewMiddleware",
            "django.contrib.auth.middleware.AuthenticationMiddleware",
            "django.contrib.messages.middleware.MessageMiddleware",
        ]

        ROOT_URLCONF = "{{pkg}}.urls"
        WSGI_APPLICATION = "{{pkg}}.wsgi.application"

        DATABASES = {
            "default": {
                "ENGINE": "django.db.backends.sqlite3",
                "NAME": BASE_DIR / "db.sqlite3",
            }
        }

        LANGUAGE_CODE = "fr-fr"
        TIME_ZONE = "UTC"
        USE_I18N = True
        USE_TZ = True
        STATIC_URL = "static/"
        """);

        File.WriteAllText(Path.Combine(projectDir, "urls.py"), $$"""
        from django.contrib import admin
        from django.urls import path

        urlpatterns = [
            path("admin/", admin.site.urls),
        ]
        """);

        File.WriteAllText(Path.Combine(projectDir, "wsgi.py"), $$"""
        import os
        from django.core.wsgi import get_wsgi_application

        os.environ.setdefault("DJANGO_SETTINGS_MODULE", "{{pkg}}.settings")
        application = get_wsgi_application()
        """);

        File.WriteAllText(Path.Combine(outputDir, "requirements.txt"), """
        Django>=5.1.0
        gunicorn>=23.0.0
        python-dotenv>=1.0.0
        """);

        File.WriteAllText(Path.Combine(outputDir, ".gitignore"), """
        __pycache__/
        *.py[cod]
        .env
        .venv/
        venv/
        db.sqlite3
        staticfiles/
        """);

        File.WriteAllText(Path.Combine(outputDir, "README.md"), $$"""
        # {{name}}

        Projet Django généré par Scaffolder.

        ## Démarrage

        ```bash
        python -m venv .venv
        source .venv/bin/activate
        pip install -r requirements.txt
        python manage.py migrate
        python manage.py runserver
        ```
        """);

        await Task.CompletedTask;
    }

    private static async Task GenerateCli(string outputDir, string name)
    {
        var pkg = SanitizeName(name);

        File.WriteAllText(Path.Combine(outputDir, "main.py"), $$"""
        import argparse
        import sys


        def main():
            parser = argparse.ArgumentParser(description="{{name}} CLI")
            parser.add_argument("--name", default="world", help="Nom a afficher")
            parser.add_argument("--version", action="version", version="%(prog)s 0.1.0")
            args = parser.parse_args()
            print(f"Hello, {args.name}!")


        if __name__ == "__main__":
            main()
        """);

        File.WriteAllText(Path.Combine(outputDir, "requirements.txt"), "");

        File.WriteAllText(Path.Combine(outputDir, ".gitignore"), """
        __pycache__/
        *.py[cod]
        .venv/
        venv/
        """);

        File.WriteAllText(Path.Combine(outputDir, "README.md"), $$"""
        # {{name}}

        CLI Python généré par Scaffolder.

        ## Usage

        ```bash
        python main.py --name Alice
        python main.py --version
        ```
        """);

        await Task.CompletedTask;
    }

    private static async Task GeneratePackage(string outputDir, string name)
    {
        var pkg = SanitizeName(name);

        Directory.CreateDirectory(Path.Combine(outputDir, "src", pkg));
        Directory.CreateDirectory(Path.Combine(outputDir, "tests"));

        File.WriteAllText(Path.Combine(outputDir, "src", pkg, "__init__.py"), $"__version__ = \"0.1.0\"\n");
        File.WriteAllText(Path.Combine(outputDir, "src", pkg, "core.py"), $$"""
        def greet(name: str) -> str:
            return f"Hello, {name}!"
        """);

        File.WriteAllText(Path.Combine(outputDir, "tests", "test_core.py"), $$"""
        from {{pkg}}.core import greet


        def test_greet():
            assert greet("World") == "Hello, World!"
        """);

        File.WriteAllText(Path.Combine(outputDir, "pyproject.toml"), $$"""
        [build-system]
        requires = ["setuptools>=68.0"]
        build-backend = "setuptools.build_meta"

        [project]
        name = "{{name}}"
        version = "0.1.0"
        description = "Package Python genere par Scaffolder"
        requires-python = ">=3.10"

        [tool.setuptools.packages.find]
        where = ["src"]
        """);

        File.WriteAllText(Path.Combine(outputDir, "README.md"), $$"""
        # {{name}}

        Package Python généré par Scaffolder.

        ## Installation

        ```bash
        pip install -e .
        ```

        ## Tests

        ```bash
        pip install pytest
        pytest
        ```
        """);

        await Task.CompletedTask;
    }

    private static string SanitizeName(string value)
    {
        var result = new string(value.Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-').ToArray());
        return string.IsNullOrEmpty(result) ? "app" : result.Replace("-", "_");
    }
}
