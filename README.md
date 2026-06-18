# RPG Manager — Application Windows Forms 🗡️

Application de bureau développée en C# avec Windows Forms et MS SQL Server.
Gestion complète de personnages, lieux et missions dans un univers RPG.

---

## 🛠️ Technologies

**Langage :** C# (.NET Framework 4.7.2)  
**Interface :** Windows Forms  
**Base de données :** MS SQL Server + ADO.NET  
**Architecture :** Repository Pattern (3 tiers)

---

## ✨ Fonctionnalités

- Gestion des personnages (races, factions)
- Gestion des lieux
- Gestion des missions
- Interface CRUD complète avec DataGridView
- Connexion à une base de données SQL Server

---

## ⚙️ Installation

### Prérequis
- Visual Studio 2022+
- MS SQL Server
- .NET Framework 4.7.2

### Base de données
Exécuter les scripts dans l'ordre :
1. `DatabaseScripts/create_database.sql`
2. `DatabaseScripts/create_tables.sql`
3. `DatabaseScripts/insert_data.sql`

### Lancer le projet
Ouvrir `TP1_LSDA.slnx` dans Visual Studio et lancer avec **F5**.
