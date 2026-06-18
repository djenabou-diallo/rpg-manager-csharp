# Réservations de Lieux — Reine des Anneaux
Application WinForms (SQL Server, ADO.NET, Repository Pattern)

--

##  Description

Cette application permet de gérer des missions dans l’univers du Seigneur des Anneaux.

Elle permet de :
- Gérer les lieux (Minas Tirith, Fondcombe, etc.)
- Gérer les personnages (Gandalf, Aragorn, etc.)
- Planifier des missions avec des dates
- Empêcher les conflits de missions dans un même lieu

Technologies utilisées :
- C#
- Windows Forms
- SQL Server
- ADO.NET (mode connecté et déconnecté)

--

## Architecture

Le projet est structuré en plusieurs couches :
/UI
/Domain
/Repositories
/DatabaseScripts

### Repository Pattern
- `IRepository<T>` : interface générique
- `RepositoryBase<T>` : gestion connexion
- Repositories :
  - LieuRepository
  - PersonnageRepository
  - MissionRepository

---

##  Base de données

Tables principales :
- Lieu (Id, NomLieu, Royaume, Dangerosite)
- Personnage (Id, Nom, Race, Faction)
- Mission (Id, LieuId, PersonnageId, DateDebut, DateFin)

Contraintes :
- Clés étrangères entre Mission, Lieu et Personnage

Scripts fournis :
- create_database.sql
- create_tables.sql
- insert_data.sql

--

## Exécution

### Prérequis
- SQL Server (LocalDB)
- Visual Studio

### Étapes
1. Exécuter :
   - create_database.sql
   - create_tables.sql
   - insert_data.sql

2. Ouvrir la solution Visual Studio

3. Lancer le projet (F5)

ConnectionString utilisée :
Server=(localdb)\mssqllocaldb;Database=TP1_LSDA;Trusted_Connection=True;

--

##  Fonctionnalités

### Onglet Lieux
- Ajouter un lieu
- Modifier un lieu
- Supprimer un lieu
- Sauvegarder

### Onglet Personnages
- Ajouter
- Modifier
- Supprimer
- Sauvegarder

### Onglet Missions
- Création d’une mission (Lieu + Personnage + Dates)
- Vérification de conflit (ADO.NET connecté)
- Affichage des missions avec noms (jointure SQL)
- Recherche filtrée par dates

--

##  Tests / Validation

### Conflit
- Deux missions au même lieu et même période → refus

###  Validation des dates
- DateFin <= DateDebut → erreur

###  Fonctionnement CRUD
- Ajout / suppression / sauvegarde testés

--

##  Membre1

 Nom : Djenabou Diallo  
Rôle :
- Développement UI (WinForms)
- Gestion des DataGridView
- Implémentation des ComboBox (Lieu, Personnage)
- Validation des données (dates, conflits)

### Membre 2
Nom : Victor Chanel Fouda 
Rôle :
- Création de la base de données (SQL scripts)
- Implémentation des Repositories
- ADO.NET (mode connecté et déconnecté)
- Requêtes SQL (jointures, recherche filtrée)

--

## Conclusion

L’application respecte les exigences du TP :
- SQL FIRST
- ADO.NET connecté et déconnecté
- Repository Pattern
- Interface WinForms fonctionnelle
- Validation des données