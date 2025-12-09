# Script PowerShell pour creer la base de donnees gsbMonolith sur MySQL local
Write-Host "=== Creation de la base de donnees GSB Monolith ===" -ForegroundColor Cyan

# Tentative de connexion a MySQL local (port 3306)
Write-Host "`nConnexion a MySQL sur localhost:3306..." -ForegroundColor Yellow

# Essayer d'utiliser mysql.exe depuis differents emplacements courants
$mysqlPaths = @(
    "mysql",
    "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe",
    "C:\Program Files\MySQL\MySQL Server 8.1\bin\mysql.exe",
    "C:\Program Files\MySQL\MySQL Server 8.2\bin\mysql.exe",
    "C:\Program Files\MySQL\MySQL Server 8.3\bin\mysql.exe",
    "C:\Program Files\MySQL\MySQL Server 8.4\bin\mysql.exe",
    "C:\xampp\mysql\bin\mysql.exe",
    "C:\wamp64\bin\mysql\mysql8.0.xx\bin\mysql.exe",
    "C:\laragon\bin\mysql\mysql-8.0.xx\bin\mysql.exe"
)

$mysqlExe = $null
foreach ($path in $mysqlPaths) {
    if ($path -eq "mysql") {
        # Essayer directement si dans le PATH
        $mysqlExe = Get-Command mysql -ErrorAction SilentlyContinue
        if ($mysqlExe) {
            $mysqlExe = $mysqlExe.Source
            break
        }
    } else {
        if (Test-Path $path) {
            $mysqlExe = $path
            Write-Host "MySQL trouve a: $mysqlExe" -ForegroundColor Green
            break
        }
    }
}

if ($null -eq $mysqlExe) {
    Write-Host "`nMySQL n'a pas ete trouve dans le PATH ou les emplacements standards." -ForegroundColor Red
    Write-Host "`nOptions:" -ForegroundColor Yellow
    Write-Host "1. Ajoutez MySQL au PATH systeme" -ForegroundColor White
    Write-Host "2. Executez manuellement: mysql -uroot < init.sql" -ForegroundColor White
    Write-Host "3. Utilisez phpMyAdmin ou MySQL Workbench pour executer le script init.sql" -ForegroundColor White
    exit 1
}

# Tester la connexion
Write-Host "Test de connexion a MySQL..." -ForegroundColor Yellow
$testConnection = & $mysqlExe -uroot -e "SELECT 1;" 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "Impossible de se connecter a MySQL avec l'utilisateur 'root' sans mot de passe." -ForegroundColor Red
    Write-Host "Message d'erreur: $testConnection" -ForegroundColor Red
    Write-Host "`nVerifiez que:" -ForegroundColor Yellow
    Write-Host "- MySQL est demarre" -ForegroundColor White
    Write-Host "- L'utilisateur 'root' n'a pas de mot de passe (ou utilisez: mysql -uroot -p)" -ForegroundColor White
    exit 1
}

Write-Host "Connexion MySQL reussie" -ForegroundColor Green

# Verifier si la base de donnees existe deja
Write-Host "`nVerification de l'existence de la base de donnees..." -ForegroundColor Yellow
$dbExists = & $mysqlExe -uroot -e "SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = 'gsbMonolith';" 2>&1 | Select-String "gsbMonolith"

if ($dbExists) {
    Write-Host "La base de donnees 'gsbMonolith' existe deja." -ForegroundColor Yellow
    $response = Read-Host "Voulez-vous la reinitialiser ? (O/N)"
    if ($response -ne "O" -and $response -ne "o") {
        Write-Host "Operation annulee." -ForegroundColor Yellow
        exit 0
    }
    Write-Host "Suppression de la base de donnees existante..." -ForegroundColor Yellow
    & $mysqlExe -uroot -e "DROP DATABASE IF EXISTS gsbMonolith;" 2>&1 | Out-Null
}

# Executer le script init.sql
Write-Host "`nExecution du script init.sql..." -ForegroundColor Yellow
if (Test-Path "init.sql") {
    Get-Content init.sql | & $mysqlExe -uroot 2>&1 | Out-String | ForEach-Object {
        if ($_ -match "ERROR" -or $_ -match "error") {
            Write-Host $_ -ForegroundColor Red
        }
    }
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "`nBase de donnees 'gsbMonolith' creee avec succes!" -ForegroundColor Green
        Write-Host "Tables initialisees avec les donnees par defaut." -ForegroundColor Green
        Write-Host "`nVous pouvez maintenant lancer votre application Visual Studio." -ForegroundColor Green
    } else {
        Write-Host "`nErreur lors de l'execution du script SQL." -ForegroundColor Red
        Write-Host "Verifiez les messages d'erreur ci-dessus." -ForegroundColor Yellow
        exit 1
    }
} else {
    Write-Host "Le fichier init.sql n'a pas ete trouve dans le repertoire actuel." -ForegroundColor Red
    exit 1
}

Write-Host "`n=== Termine ===" -ForegroundColor Cyan
