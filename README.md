# Contact Manager Application

A full-stack CRUD (Create, Read, Update, Delete) web application built with **ASP.NET Core MVC** and **Entity Framework Core**. This application allows users to organize, manage, and categorize their personal or professional contacts efficiently.

This project demonstrates database integration using EF Core, relational data modeling (Contacts and Categories), form validation, and responsive UI design with Bootstrap.

## 📋 Table of Contents

* [Features](#-features)
* [Technologies Used](#-technologies-used)
* [Prerequisites](#-prerequisites)
* [Getting Started](#-getting-started)
* [Usage](#-usage)
* [Project Structure](#-project-structure)
* [Future Improvements](#-future-improvements)
* [License](#-license)

## ✨ Features

* **Full CRUD Operations:** Easily add new contacts, view detailed contact profiles, edit existing information, and delete outdated entries.
* **Category Organization:** Assign contacts to specific categories (e.g., Family, Friend, Work, General) using relational database tables.
* **Clean URLs:** Configured with custom routing and URL slugs (e.g., `/contact/details/1/john-doe`) for better readability and SEO.
* **Data Validation:** Server-side and client-side validation ensuring required fields (First Name, Last Name, Phone, Email, Category) are properly formatted before saving to the database.
* **Delete Confirmation:** Dedicated confirmation view to prevent accidental deletion of contact records.
* **Responsive Interface:** Built with Bootstrap 5 for a clean, mobile-friendly user experience.

## 🛠 Technologies Used

* **Framework:** ASP.NET Core MVC (.NET 8.0 / .NET 9.0)
* **Language:** C#
* **Database & ORM:** Entity Framework Core (Code-First approach) with SQL Server / SQLite
* **Frontend:** Razor Views (`.cshtml`), HTML5, CSS3, Bootstrap 5
* **Validation:** Data Annotations & jQuery Unobtrusive Validation

## 📦 Prerequisites

Before running this project locally, ensure you have the following installed:

* [.NET SDK](https://dotnet.microsoft.com/download) (Version 8.0 or later recommended)
* [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express, Developer, or LocalDB)
* An IDE such as [Visual Studio 2022](https://visualstudio.microsoft.com/), [JetBrains Rider](https://www.jetbrains.com/rider/), or [VS Code](https://code.visualstudio.com/)

## 🚀 Getting Started

1. **Clone the repository:**
   ```bash
   git clone https://github.com/shagiya17/contact-manager-app.git
   cd contact-manager-app
   ```

2. **Configure the Database Connection:**
   Open `appsettings.json` and update the `ConnectionStrings` section to match your local SQL Server instance if necessary:
   ```json
   "ConnectionStrings": {
     "ContactContext": "Server=(localdb)\\mssqllocaldb;Database=ContactManagerDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Apply Database Migrations:**
   Run the following command to create the database and seed initial category data:
   ```bash
   dotnet ef database update
   ```
   *(Note: If you are using Visual Studio, you can run `Update-Database` in the Package Manager Console).*

4. **Run the application:**
   ```bash
   dotnet run
   ```

5. **Access the app:**
   Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000` (check your terminal output for the exact port).

## 💻 Usage

* **View Contacts:** The home page displays a list of all saved contacts with quick links to view details, edit, or delete.
* **Add a Contact:** Click the **Add Contact** link, fill out the contact's details, select a category from the dropdown, and click **Save**.
* **View Details:** Click on a contact's name to view their full details, including their email, phone number, category, and the date they were added.
* **Edit / Delete:** Use the action buttons on the home page or details page to modify contact info or remove a contact after confirming on the delete screen.

## 📁 Project Structure

```text
ContactManagerApp/
├── Controllers/
│   ├── HomeController.cs          # Displays the main list of contacts
│   └── ContactController.cs       # Handles Add, Edit, Details, and Delete actions
├── Models/
│   ├── Contact.cs                 # Contact entity model with validation attributes
│   ├── Category.cs                # Category entity model
│   └── ContactContext.cs          # EF Core DbContext and seed data configuration
├── Migrations/                    # EF Core database migration files
├── Views/
│   ├── Home/
│   │   └── Index.cshtml           # Main contact list table
│   ├── Contact/
│   │   ├── Details.cshtml         # Read-only view of a single contact
│   │   ├── Edit.cshtml            # Shared form view for Adding and Editing contacts
│   │   └── Delete.cshtml          # Confirmation page before deleting a contact
│   └── Shared/
│       └── _Layout.cshtml         # Common layout wrapper (Bootstrap, Navbar, Footer)
├── wwwroot/
│   ├── css/                       # Custom stylesheets
│   └── lib/                       # Client-side libraries (Bootstrap, jQuery)
├── appsettings.json               # Database connection strings and app settings
└── Program.cs                     # Service registration (DbContext, Routing) and middleware
```

## 🔮 Future Improvements

* [ ] Add search and filtering functionality (filter by category or search by name).
* [ ] Implement pagination for large contact lists.
* [ ] Add user authentication (ASP.NET Core Identity) so users have private contact lists.
* [ ] Support importing and exporting contacts via CSV or vCard (`.vcf`) files.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
