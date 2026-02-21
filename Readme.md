# HR Management System 🚀

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet&logoColor=white)](#)
[![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=c-sharp&logoColor=white)](#)
[![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat&logo=microsoft-sql-server&logoColor=white)](#)

A comprehensive, cloud-hosted HR Management Dashboard developed as a software engineering project for the German University in Cairo (GUC). This system provides a robust administrative interface for managing organizational data, employees, and internal routing.

🔗 **[View Live Demo Here](http://hr-uni.somee.com)** *(Note: Hosted on a free tier IIS server. Initial load times may be slightly delayed as the server wakes up.)*

## 🛠️ Tech Stack & Architecture
* **Backend:** C#, ASP.NET Core 8.0 (MVC Architecture)
* **Frontend:** Razor Pages (`.cshtml`), HTML5, CSS3, Bootstrap
* **Database:** Microsoft SQL Server
* **Hosting/Deployment:** IIS (Internet Information Services) via Somee Cloud

## 💡 Key Technical Highlights & Deployment
This project was built to transition from a local development environment to a live, production-grade cloud server. Key engineering achievements include:

* **Production Deployment:** Successfully published and deployed compiled `.dll` assemblies and static assets to a remote Windows Server IIS environment.
* **Configuration Management:** Overrode local database connection strings with production credentials using modified `appsettings.json` and custom `web.config` environments.
* **Server State Management:** Handled live production updates by utilizing `app_offline.htm` to gracefully sever active IIS file-locks, allowing for seamless zero-downtime deployments.
* **Security & Verification:** Managed domain reputation by verifying site ownership through HTML tag injection via Google Search Console, successfully clearing false-positive browser security flags.
* **Custom Routing & Error Handling:** Implemented custom MVC middleware to gracefully handle 404/500 errors (e.g., custom "Signal Lost" pages) and safely intercept automated web crawlers.

## ⚙️ Running Locally
To run this project on your local machine:
1. Clone the repository: `git clone https://github.com/abdelrahman-osama578/Guc_Uni_System.git`
2. Open the solution file (`.sln`) in Visual Studio 2022.
3. Update the `appsettings.Development.json` with your local SQL Server instance credentials.
4. Run the Entity Framework migrations (if applicable) or execute the `seed_data.sql` script to populate the local database.
5. Hit `F5` to build and launch in IIS Express.

---

## Contributors

- *[Ahmed Reda](https://github.com/AhmedReda61)*
- *[Abdelrahman Osama](https://github.com/abdelrahman-osama578)*
- *[Abdelrahman Elzeiny](https://github.com/a141d)*
- *[Ahmed Lotfy](https://github.com/ahmedlotfyhassanienelsamahy-hue)*
- *[Mohannad Tamer](https://github.com/Mohannad-Tamer77)*


