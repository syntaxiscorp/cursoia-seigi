# 🔄 CI/CD Pipeline Documentation

## 📋 Visión General

Este proyecto implementa un pipeline de CI/CD profesional usando **GitHub Actions** que automatiza el proceso completo de integración continua y despliegue continuo.

---

## 🏗️ Arquitectura del Pipeline

```mermaid
graph LR
    A[Push/PR] --> B[CI Pipeline]
    B --> C[Build & Test]
    B --> D[Code Quality]
    B --> E[Security Scan]
    C --> F[Artifacts]
    D --> G[Reports]
    E --> H[Security Tab]
    I[Release] --> J[CD Pipeline]
    J --> K[Deploy Staging]
    K --> L[Deploy Production]
```

---

## 🔧 Workflows Implementados

### 1. **CI Pipeline** (`ci.yml`)

**Trigger**: Push y Pull Requests a `main`

#### Jobs:

##### 📦 Build and Test
- **Runner**: Ubuntu Latest
- **Strategy**: Matrix (Debug + Release)
- **Pasos**:
  1. ✅ Checkout del código
  2. ✅ Setup .NET 10
  3. ✅ Cache de dependencias NuGet
  4. ✅ Restore de paquetes
  5. ✅ Build en modo Debug y Release
  6. ✅ Ejecución de tests con cobertura
  7. ✅ Upload de resultados de tests (.trx)
  8. ✅ Upload de reportes de cobertura
  9. ✅ Publish (solo Release)
  10. ✅ Upload de artifacts

**Características Avanzadas**:
- 🚀 **Cache de NuGet** para builds más rápidos
- 📊 **Code Coverage** con coverlet
- 📈 **Test Reports** en formato TRX
- 📦 **Artifacts** de build publicados

##### 🔍 Code Quality & Security
- Análisis de vulnerabilidades en dependencias
- Detección de paquetes NuGet vulnerables
- Preparado para Codecov integration

##### 📊 Build Summary
- Generación de resumen detallado
- Estado de todos los jobs
- Información del commit y branch

---

### 2. **CD Pipeline** (`cd.yml`)

**Trigger**: 
- Release publicado
- Manual workflow_dispatch

#### Features:
- ✅ Deploy a múltiples ambientes (staging/production)
- ✅ Validación pre-deployment (tests)
- ✅ Preparado para Azure Web Apps
- ✅ Deploy manual con selección de ambiente

**Ambientes**:
- `staging`: Para pruebas pre-producción
- `production`: Ambiente de producción

---

### 3. **Security Analysis** (`codeql.yml`)

**Trigger**: 
- Push y Pull Requests a `main`
- Programado: Lunes a las 9 AM UTC
- Manual workflow_dispatch

#### Características:
- 🔒 **CodeQL Analysis** para C#
- 🔍 **Security Extended Queries**
- 📊 **Security Dashboard** en GitHub
- ⏰ **Análisis semanal automático**

**Queries**:
- `security-extended`: Reglas de seguridad extendidas
- `security-and-quality`: Calidad y seguridad

---

### 4. **Dependabot** (`dependabot.yml`)

**Automatización de dependencias**:

#### NuGet Packages:
- 📦 Revisión semanal (Lunes 9 AM)
- 🔄 Máximo 10 PRs abiertos
- 🏷️ Labels: `dependencies`, `nuget`
- ✍️ Commits: `chore(deps): ...`

#### GitHub Actions:
- 🔄 Revisión semanal (Lunes 9 AM)
- 🔄 Máximo 5 PRs abiertos
- 🏷️ Labels: `dependencies`, `github-actions`
- ✍️ Commits: `chore(ci): ...`

---

## 📊 Build Matrix

### Configuraciones:
```yaml
strategy:
  matrix:
    configuration: [Debug, Release]
```

**Ventajas**:
- ✅ Validación en múltiples configuraciones
- ✅ Detección temprana de errores
- ✅ Artifacts optimizados para producción

---

## 🔐 Secrets Requeridos

Para deployment completo, configurar en GitHub Settings → Secrets:

| Secret | Descripción | Uso |
|--------|-------------|-----|
| `AZURE_WEBAPP_PUBLISH_PROFILE` | Perfil de publicación de Azure | CD Pipeline |
| `CODECOV_TOKEN` | Token de Codecov (opcional) | Code Coverage |

---

## 📈 Optimizaciones Implementadas

### 1. **Cache de Dependencias**
```yaml
- uses: actions/cache@v4
  with:
    path: ~/.nuget/packages
    key: ${{ runner.os }}-nuget-${{ hashFiles('**/*.csproj') }}
```

**Beneficio**: Reduce tiempo de build en ~30-40%

### 2. **Paralelización de Jobs**
```yaml
needs: [build-and-test, code-quality]
```

**Beneficio**: Ejecución paralela de jobs independientes

### 3. **Artifacts Selectivos**
- Solo se publican artifacts en configuración Release
- Test results se guardan siempre (para análisis)

---

## 🎯 Resultados de Tests

### Formato TRX
Los tests generan reportes `.trx` que incluyen:
- ✅ Cantidad de tests pasados/fallados
- ⏱️ Tiempo de ejecución
- 📝 Detalles de fallos
- 📊 Estadísticas por categoría

### Code Coverage
Formato: **Cobertura Cobertura XML**
- Compatible con Codecov, SonarQube
- Métricas por línea, branch, método

---

## 🚀 Ejecución Manual

### CI Pipeline
```bash
# Ir a GitHub Actions → CI/CD Pipeline → Run workflow
```

### CD Pipeline
```bash
# Ir a GitHub Actions → CD - Deploy to Production
# Seleccionar ambiente: staging | production
# Click en "Run workflow"
```

---

## 📊 Badges de Estado

Agregar al README.md:

```markdown
[![CI/CD Pipeline](https://github.com/syntaxiscorp/cursoia-seigi/actions/workflows/ci.yml/badge.svg)](https://github.com/syntaxiscorp/cursoia-seigi/actions/workflows/ci.yml)
[![CodeQL](https://github.com/syntaxiscorp/cursoia-seigi/actions/workflows/codeql.yml/badge.svg)](https://github.com/syntaxiscorp/cursoia-seigi/actions/workflows/codeql.yml)
```

---

## 🔍 Monitoreo y Alertas

### GitHub Checks
- ✅ Cada workflow crea un check
- 🚫 Bloqueo de merge si CI falla (configurable)
- 📧 Notificaciones por email

### Logs y Debugging
```bash
# Ver logs en tiempo real:
# GitHub Actions → Workflow run → Job → Step
```

---

## 🏆 Best Practices Implementadas

1. ✅ **Fail Fast**: Matrix con `fail-fast: false`
2. ✅ **Caching**: NuGet packages cacheados
3. ✅ **Minimal Permissions**: `permissions` explícitos
4. ✅ **Artifact Management**: Limpieza automática (GitHub)
5. ✅ **Secrets Management**: Uso de GitHub Secrets
6. ✅ **Idempotencia**: Comandos `--no-restore`, `--no-build`
7. ✅ **Versionado**: Uso de `@v4` para actions
8. ✅ **Summary Reports**: `$GITHUB_STEP_SUMMARY`

---

## 📋 Checklist de Configuración

### GitHub Repository Settings

- [ ] Habilitar GitHub Actions
- [ ] Configurar branch protection rules para `main`
- [ ] Requerir status checks (CI Pipeline)
- [ ] Habilitar Dependabot alerts
- [ ] Habilitar CodeQL analysis
- [ ] Configurar environments (staging, production)
- [ ] Agregar secrets necesarios

### CI/CD Settings

- [ ] Configurar retention de artifacts (90 días recomendado)
- [ ] Configurar timeout de workflows (60 minutos)
- [ ] Configurar concurrency limits
- [ ] Habilitar workflow approvals para production

---

## 🔄 Workflow de Desarrollo

```mermaid
sequenceDiagram
    participant Dev as Developer
    participant Git as Git/GitHub
    participant CI as CI Pipeline
    participant CD as CD Pipeline
    participant Prod as Production

    Dev->>Git: git push
    Git->>CI: Trigger CI
    CI->>CI: Build & Test
    CI->>CI: Security Scan
    CI-->>Git: ✅ Success
    Dev->>Git: Create Release
    Git->>CD: Trigger CD
    CD->>CD: Build
    CD->>CD: Test
    CD->>Prod: Deploy
```

---

## 📚 Referencias

- [GitHub Actions Documentation](https://docs.github.com/en/actions)
- [.NET CI/CD Best Practices](https://docs.microsoft.com/en-us/dotnet/devops/)
- [CodeQL for .NET](https://codeql.github.com/docs/codeql-language-guides/codeql-for-csharp/)
- [Dependabot Configuration](https://docs.github.com/en/code-security/dependabot)

---

## 🎓 Comandos Útiles

### Localmente (Simular CI)
```bash
# Simular build de CI
dotnet restore
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build

# Con coverage
dotnet test --collect:"XPlat Code Coverage"

# Publish
dotnet publish --configuration Release --output ./publish
```

### GitHub CLI
```bash
# Ver workflows
gh workflow list

# Ver runs
gh run list

# Ver logs de último run
gh run view --log

# Re-run workflow
gh run rerun <run-id>
```

---

**Versión**: 1.0  
**Última actualización**: 2025-12-11  
**Mantenido por**: DevSecOps Team
