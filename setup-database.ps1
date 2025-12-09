# Script PowerShell pour initialiser la base de données MySQL
# Ce script exécute le fichier init.sql pour créer la base de données et toutes les tables

Write-Host "=== Initialisation de la base de données GSB Monolith ===" -ForegroundColor Cyan

# Vérifier si Docker est disponible
$dockerAvailable = Get-Command docker -ErrorAction SilentlyContinue

if ($dockerAvailable) {
    Write-Host "`nDocker détecté. Vérification des conteneurs MySQL..." -ForegroundColor Yellow
    
    # Vérifier si le conteneur MySQL Docker est en cours d'exécution
    $mysqlContainer = docker ps --filter "name=gsb_mysql_db" --format "{{.Names}}" 2>$null
    
    if ($mysqlContainer -eq "gsb_mysql_db") {
        Write-Host "Conteneur MySQL Docker trouvé et en cours d'exécution." -ForegroundColor Green
        
        # Exécuter le script SQL via Docker
        Write-Host "Exécution du script init.sql via Docker..." -ForegroundColor Yellow
        docker exec -i gsb_mysql_db mysql -uroot < init.sql
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "`n✓ Base de données initialisée avec succès via Docker!" -ForegroundColor Green
            Write-Host "Vous pouvez maintenant lancer votre application." -ForegroundColor Green
            exit 0
        } else {
            Write-Host "`n✗ Erreur lors de l'exécution du script SQL via Docker." -ForegroundColor Red
            exit 1
        }
    } else {
        Write-Host "Le conteneur MySQL Docker n'est pas en cours d'exécution." -ForegroundColor Yellow
        Write-Host "Démarrage du conteneur avec: docker compose up -d" -ForegroundColor Yellow
    }
}

# Si Docker n'est pas disponible ou le conteneur n'est pas en cours d'exécution,
# essayer de se connecter à MySQL local
Write-Host "`nTentative de connexion à MySQL local..." -ForegroundColor Yellow

# Chemins possibles pour MySQL sur Windows
$mysqlPaths = @(
    "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe",
    "C:\Program Files\MySQL\MySQL Server 8.1\bin\mysql.exe",
    "C:\xampp\mysql\bin\mysql.exe",
    "C:\wamp64\bin\mysql\mysql8.0.xx\bin\mysql.exe",
    "C:\laragon\bin\mysql\mysql-8.0.xx\bin\mysql.exe"
)

$mysqlExe = $null
foreach ($path in $mysqlPaths) {
    if (Test-Path $path) {
        $mysqlExe = $path
        Write-Host "MySQL trouvé à: $mysqlExe" -ForegroundColor Green
        break
    }
}

if ($null -eq $mysqlExe) {
    Write-Host "`n✗ MySQL n'a pas été trouvé dans les emplacements standards." -ForegroundColor Red
    Write-Host "Options disponibles:" -ForegroundColor Yellow
    Write-Host "1. Installer MySQL localement" -ForegroundColor White
    Write-Host "2. Utiliser Docker: docker compose up -d" -ForegroundColor White
    Write-Host "3. Ajouter MySQL au PATH de Windows" -ForegroundColor White
    Write-Host "`nSi MySQL est installé ailleurs, veuillez exécuter manuellement:" -ForegroundColor Yellow
    Write-Host "mysql -uroot < init.sql" -ForegroundColor Cyan
    exit 1
}

# Exécuter le script SQL
Write-Host "`nExécution du script init.sql..." -ForegroundColor Yellow
& $mysqlExe -uroot < init.sql

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n✓ Base de données initialisée avec succès!" -ForegroundColor Green
    Write-Host "Vous pouvez maintenant lancer votre application." -ForegroundColor Green
} else {
    Write-Host "`n✗ Erreur lors de l'exécution du script SQL." -ForegroundColor Red
    Write-Host "Assurez-vous que MySQL est démarré et que l'utilisateur 'root' n'a pas de mot de passe." -ForegroundColor Yellow
    exit 1
}

