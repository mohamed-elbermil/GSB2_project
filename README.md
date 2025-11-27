# 💊 GSB Monolith — Application de Gestion Médicale

## 📌 Présentation

**GSB Monolith** est une application **Windows Forms en C#** conçue pour le groupe **GSB**.
Elle permet de **gérer les patients, les médicaments, les utilisateurs et les prescriptions** via une **base de données MySQL** dans une architecture monolithique.

---

## ⚙️ Fonctions principales

### Utilisateurs

* Connexion sécurisée (mot de passe haché)
* Rôles : **Médecins** (gèrent prescriptions), **Administrateurs** (supervision)

### Patients

* Création, modification, consultation, suppression
* Stockage des informations : nom, prénom, âge, genre, médecin référent

### Médicaments

* Fiches médicaments avec nom, dosage, molécule, description, pharmacien associé

### Prescriptions

* Création de prescriptions par patient et médecin
* Ajout automatique des médicaments associés
* Suivi de la validité et des quantités prescrites

---

## 🗄 Base de données (MySQL)

| Table        | Contenu principal                   |
| ------------ | ----------------------------------- |
| Users        | Comptes utilisateurs                |
| Patients     | Infos patient                       |
| Medicine     | Médicaments disponibles             |
| Prescription | Prescriptions créées                |
| Appartient   | Liaison prescriptions ↔ médicaments |

---

## 🏗 Organisation du projet

```
gsbMonolith/
├─ DAO/         # Gestion des données
├─ Forms/       # Interfaces WinForms
├─ Models/      # Classes entités
├─ docker-compose.yml
├─ init.sql
├─ Program.cs   # Point d'entrée
└─ README.md
```

---

## 💾 Installation

### Prérequis

* Visual Studio 2022+
* .NET 6.0+
* Docker (optionnel : MySQL + phpMyAdmin)
* MySQL Workbench ou phpMyAdmin (facultatif)

### Avec Docker (recommandé)

```bash
docker compose up -d
```

* Démarre MySQL et phpMyAdmin (port 8080)
* Initialise la base avec `init.sql`

Accès phpMyAdmin : [http://localhost:8080](http://localhost:8080)
Utilisateur : `root` / Mot de passe : *(vide)*

### Connexion MySQL depuis C#

* Depuis Docker : `server=db;database=gsbMonolith;user=root;password=;`
* Depuis local : `server=127.0.0.1;port=3306;database=gsbMonolith;user=root;password=;`

---

## 🧩 DAO disponibles

| Classe          | Rôle                                  |
| --------------- | ------------------------------------- |
| UserDAO         | Gestion des utilisateurs              |
| PatientDAO      | Gestion des patients                  |
| MedicineDAO     | Gestion des médicaments               |
| PrescriptionDAO | Gestion des prescriptions et liaisons |

---

## 🔐 Sécurité

* Mots de passe hachés
* Requêtes SQL paramétrées
* Transactions pour opérations critiques

---

## 🧑‍💻 Auteur

**Mohamed EL BERMIL** — Projet BTS SIO 2025


