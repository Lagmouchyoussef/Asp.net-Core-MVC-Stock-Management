<div align="center">

# 📦 BTC · Stock Management

### A complete ASP.NET Core MVC application built with Entity Framework Core (Code First) and SQL Server

<br/>

![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Entity Framework](https://img.shields.io/badge/EF%20Core-Code%20First-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)

<br/>

<img src="https://skillicons.dev/icons?i=cs,dotnet,bootstrap,html,css,js,jquery,visualstudio,git&perline=9" alt="Technologies used" />

<br/><br/>

<img src="docs/images/01-home.png" alt="BTC home page" width="85%" />

</div>

---

## 📑 Table of contents

1. [About the project](#-about-the-project)
2. [Features](#-features)
3. [Screenshots](#-screenshots)
4. [Tech stack](#-tech-stack)
5. [Data model](#-data-model)
6. [Project structure](#-project-structure)
7. [Quick start](#-quick-start)
8. [Step-by-step guide for beginners](#-step-by-step-guide-for-beginners)
9. [How the advanced search works](#-how-the-advanced-search-works)
10. [Requirements checklist](#-requirements-checklist)
11. [Known limitations](#-known-limitations)
12. [Troubleshooting](#-troubleshooting)
13. [Author](#-author)

---

## 🎯 About the project

**BTC** is a stock management web application. It lets you manage **categories**, **products** and **suppliers**, and it includes an **advanced multi-criteria search** on suppliers.

The project demonstrates the main building blocks of an ASP.NET Core MVC application:

- the **MVC pattern** (Models, Views, Controllers),
- the **Code First** approach with Entity Framework Core,
- **data annotations** used for validation and database configuration,
- **migrations** that keep a history of every database change,
- a **Bootstrap** theme applied to the whole site,
- **exception handling** with `try / catch` in the controllers.

---

## ✨ Features

| | Feature | Details |
|---|---|---|
| 🗂️ | **Categories** | Create, read, update, delete, and view the details of a category |
| 🛒 | **Products** | Full CRUD, each product belongs to a category chosen from a drop-down list |
| 🚚 | **Suppliers** | Full CRUD plus an advanced search form |
| 🔎 | **Advanced search** | 9 combinable criteria covering every attribute of a supplier |
| ✅ | **Validation** | Server-side and client-side validation with clear error messages |
| 🛡️ | **Error handling** | `try / catch` blocks in the controllers, with friendly messages |
| 🎨 | **Responsive UI** | Bootstrap 5 with the *Flatly* Bootswatch theme |
| 🕘 | **Migration history** | The database evolved in several steps, all recorded by EF Core |

---

## 📸 Screenshots

> All screenshots were taken from the running application.

<table>
  <tr>
    <td align="center" width="50%">
      <img src="docs/images/02-categories.png" alt="Category list" /><br/>
      <sub><b>Category list</b></sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/images/03-products.png" alt="Product list" /><br/>
      <sub><b>Product list</b> with the category loaded through <code>Include()</code></sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="docs/images/04-suppliers-list.png" alt="Supplier list with the search form" /><br/>
      <sub><b>Suppliers</b> and the advanced search form</sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/images/05-suppliers-advanced-search.png" alt="Advanced search result" /><br/>
      <sub><b>Advanced search</b> combining city, date range, rating and status</sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="docs/images/06-form-validation.png" alt="Form validation" /><br/>
      <sub><b>Validation</b> messages on an empty product form</sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/images/07-product-edit.png" alt="Edit a product" /><br/>
      <sub><b>Edit a product</b> with its category pre-selected</sub>
    </td>
  </tr>
</table>

---

## 🧰 Tech stack

| Layer | Technology | Version |
|---|---|---|
| Language | C# | with nullable reference types enabled |
| Framework | ASP.NET Core MVC | .NET 11 |
| ORM | Entity Framework Core (Code First) | 11.0.0 |
| Database | Microsoft SQL Server | any recent edition (LocalDB or full instance) |
| Front end | Bootstrap + Bootswatch *Flatly* theme | 5.3.3 |
| Client validation | jQuery Validation + Unobtrusive Validation | bundled in `wwwroot/lib` |
| IDE | Visual Studio | 2026 (or the `dotnet` CLI) |

---

## 🧬 Data model

```mermaid
erDiagram
    CATEGORY ||--o{ PRODUCT : "contains"

    CATEGORY {
        int Id PK
        string Name
        string Description
    }

    PRODUCT {
        int Id PK
        string Name
        decimal Price
        int Quantity
        int CategoryId FK
    }

    SUPPLIER {
        int Id PK
        string CompanyName
        string City
        string Email
        string Phone
        datetime CreationDate
        int Rating
        bool IsActive
    }
```

- A **category** has many **products**. A product belongs to exactly one category.
- A **supplier** is an independent entity.

---

## 📁 Project structure

```text
Youssef Lagmouch/
├── README.md
├── Youssef Lagmouch.slnx
├── docs/
│   └── images/                    ← screenshots used in this README
└── BTC/
    ├── Controllers/
    │   ├── HomeController.cs
    │   ├── CategoriesController.cs
    │   ├── ProductsController.cs
    │   └── SuppliersController.cs ← advanced search lives here
    ├── Data/
    │   └── ApplicationDbContext.cs
    ├── Migrations/                ← generated by EF Core, one file per change
    │   ├── …_InitialCreate.cs
    │   ├── …_AddSupplier.cs
    │   └── ApplicationDbContextModelSnapshot.cs
    ├── Models/
    │   ├── Category.cs
    │   ├── Product.cs
    │   ├── Supplier.cs
    │   └── ErrorViewModel.cs
    ├── Views/
    │   ├── Categories/   (Index, Create, Edit, Details, Delete)
    │   ├── Products/     (Index, Create, Edit, Details, Delete)
    │   ├── Suppliers/    (Index, Create, Edit, Details, Delete)
    │   ├── Home/
    │   └── Shared/       (_Layout, Error, _ValidationScriptsPartial)
    ├── wwwroot/                   ← CSS, JavaScript and libraries (Bootstrap, jQuery…)
    ├── appsettings.json           ← connection string
    ├── Program.cs                 ← services and request pipeline
    └── BTC.csproj
```

---

## 🚀 Quick start

### Prerequisites

| Tool | Why you need it | Check it with |
|---|---|---|
| **.NET 11 SDK** | builds and runs the application | `dotnet --version` |
| **SQL Server** (LocalDB, Express or full) | stores the data | `sqlcmd -S . -Q "SELECT @@VERSION"` |
| **`dotnet-ef` tool** | creates and applies migrations | `dotnet ef --version` |

Install the EF Core command-line tool once:

```bash
dotnet tool install --global dotnet-ef
```

### Run the application

```bash
# 1. go to the project folder
cd BTC

# 2. check the connection string in appsettings.json (see below)

# 3. create the database from the migrations
dotnet ef database update

# 4. start the application
dotnet run --launch-profile https
```

Open **https://localhost:7002** in your browser.

### Connection string

`BTC/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=BTC_DB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

| Part | Meaning |
|---|---|
| `Server=.` | the default SQL Server instance on this machine. Use `.\SQLEXPRESS` for SQL Server Express or `(localdb)\MSSQLLocalDB` for LocalDB |
| `Database=BTC_DB` | name of the database that EF Core creates |
| `Trusted_Connection=True` | Windows authentication, so no password is stored in the file |
| `TrustServerCertificate=True` | accepts the local development certificate |

The application starts with an **empty** database. Add a few categories, products and suppliers through the interface to try it out.

---

## 🎓 Step-by-step guide for beginners

This guide rebuilds the whole project from nothing. Follow the steps in order and run the application after each major step to see the result.

> 💡 **Vocabulary**
> **MVC**: *Model* = the data, *View* = what the user sees, *Controller* = the code that connects the two.
> **ORM**: a library that turns C# classes into database tables, so you do not write SQL by hand.
> **Code First**: you write the C# classes first and the database is generated from them.
> **Migration**: a file that describes one change to the database.

### Step 1 · Install the tools

1. Install **Visual Studio** with the *ASP.NET and web development* workload.
2. Install the **.NET 11 SDK** and check it:
   ```bash
   dotnet --version
   ```
3. Install **SQL Server** (the free *Express* or *Developer* edition is enough).
4. Install the EF Core tool:
   ```bash
   dotnet tool install --global dotnet-ef
   ```

### Step 2 · Create the project

In Visual Studio: **Create a new project → ASP.NET Core Web App (Model-View-Controller)**.

- Project name: `BTC`
- Framework: `.NET 11`
- Authentication: `None`
- Leave **Configure for HTTPS** ticked.

Or from the command line:

```bash
dotnet new mvc -n BTC -f net11.0
```

Run it once (`F5`) to check that the default site opens.

### Step 3 · Add the Entity Framework packages

Right-click the project → **Manage NuGet Packages**, then install both packages in version **11.0.0**:

| Package | Purpose |
|---|---|
| `Microsoft.EntityFrameworkCore.SqlServer` | talk to SQL Server |
| `Microsoft.EntityFrameworkCore.Design` | create migrations |

Command-line equivalent:

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 11.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 11.0.0
```

### Step 4 · Create the models

Create a `Models` folder if it does not exist, then add the following classes. Each *property* becomes a *column*. The *attributes* between square brackets are **data annotations**: they configure the column and the validation.

**`Models/Category.cs`**

```csharp
using System.ComponentModel.DataAnnotations;

namespace BTC.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The name is required")]
        [MaxLength(100)]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
```

**`Models/Product.cs`**

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTC.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The name is required")]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 1000000, ErrorMessage = "Invalid price")]
        public decimal Price { get; set; }

        [Display(Name = "Quantity in stock")]
        [Range(0, int.MaxValue, ErrorMessage = "Invalid quantity")]
        public int Quantity { get; set; }

        [Display(Name = "Category")]
        [Required(ErrorMessage = "The category is required")]
        public int CategoryId { get; set; }

        [Display(Name = "Category")]
        public Category? Category { get; set; }
    }
}
```

| Annotation | Effect |
|---|---|
| `[Required]` | the field cannot be empty (also creates a `NOT NULL` column) |
| `[MaxLength(n)]` | limits the length and sets the column size |
| `[Range(a, b)]` | the value must be between `a` and `b` |
| `[Column(TypeName = …)]` | chooses the exact SQL type. `decimal(18,2)` is right for money |
| `[Display(Name = …)]` | the label shown in forms and tables |

> 🔗 **The relationship**: `Product.CategoryId` is the *foreign key* and `Product.Category` is the *navigation property*. Together with `Category.Products` they tell EF Core that one category has many products.

### Step 5 · Create the database context

The context is the bridge between your classes and the database.

**`Data/ApplicationDbContext.cs`**

```csharp
using BTC.Models;
using Microsoft.EntityFrameworkCore;

namespace BTC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
```

Each `DbSet<T>` becomes a table.

### Step 6 · Configure the connection

Add the connection string to `appsettings.json` (see [Connection string](#connection-string)), then register the context in `Program.cs`, **before** `builder.Build()`:

```csharp
using BTC.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
```

Build the project (`Ctrl + Shift + B`) and fix any error before moving on.

### Step 7 · Create the first migration and the database

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

(In Visual Studio's *Package Manager Console* the equivalents are `Add-Migration InitialCreate` and `Update-Database`.)

What happened:

1. `migrations add` created a `Migrations` folder with the C# code that builds the tables.
2. `database update` created the database and ran that code.

Open SQL Server (SSMS or the *SQL Server Object Explorer*) and check that `BTC_DB` contains `Categories`, `Products` and `__EFMigrationsHistory`.

### Step 8 · Generate the controllers and views

Right-click the `Controllers` folder → **Add → Controller… → MVC Controller with views, using Entity Framework**.

| Field | Value |
|---|---|
| Model class | `Category` |
| DbContext class | `ApplicationDbContext` |
| Controller name | `CategoriesController` |

Repeat for `Product` (`ProductsController`). Visual Studio generates one controller and **five views** for each model: `Index`, `Create`, `Edit`, `Details` and `Delete`.

### Step 9 · Add the menu

In `Views/Shared/_Layout.cshtml`, add a link for each controller:

```html
<li class="nav-item"><a class="nav-link" asp-controller="Categories" asp-action="Index">Categories</a></li>
<li class="nav-item"><a class="nav-link" asp-controller="Products" asp-action="Index">Products</a></li>
```

`asp-controller` and `asp-action` are *tag helpers*: they build the correct URL for you.

### Step 10 · Apply a Bootstrap theme to the whole site

1. Download a theme from [bootswatch.com](https://bootswatch.com) (this project uses **Flatly**) and save `bootstrap.min.css` as `wwwroot/lib/bootswatch/bootstrap.min.css`.
2. In `_Layout.cshtml`, replace the default stylesheet link:

```html
<link rel="stylesheet" href="~/lib/bootswatch/bootstrap.min.css" />
```

Because `_Layout.cshtml` wraps **every** page, one change styles the entire site.

### Step 11 · Choose a category from a drop-down list

Typing a numeric `CategoryId` is not user friendly. Load the categories in the controller and send them to the view with `ViewBag`.

**In `ProductsController`:**

```csharp
private void LoadCategories(int? selection = null)
{
    ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", selection);
}
```

`SelectList(items, valueField, textField, selectedValue)`. The **fourth parameter** pre-selects the right category when editing.

Call `LoadCategories()` in the `Create` action, and `LoadCategories(product.CategoryId)` in `Edit`.

**In `Views/Products/Create.cshtml`:**

```html
<select asp-for="CategoryId" class="form-select" asp-items="ViewBag.CategoryId">
    <option value="">-- Choose --</option>
</select>
```

To display the **category name** instead of its number in the product list, load the related data with `Include`:

```csharp
var list = await _context.Products.Include(p => p.Category).ToListAsync();
```

> Without `Include`, `product.Category` would be `null`, because EF Core does not load related data automatically.

### Step 12 · Add a third class and keep the migration history

This is the key idea of *migrations*: the database evolves step by step and every step is recorded.

1. Create `Models/Supplier.cs`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace BTC.Models
{
    public class Supplier
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The company name is required")]
        [MaxLength(150)]
        [Display(Name = "Company name")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "The city is required")]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid email")]
        [MaxLength(150)]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        [MaxLength(30)]
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Phone")]
        public string? Phone { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Creation date")]
        public DateTime CreationDate { get; set; } = DateTime.Today;

        [Range(0, 5, ErrorMessage = "The rating must be between 0 and 5")]
        public int Rating { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}
```

2. Add the table to the context: `public DbSet<Supplier> Suppliers { get; set; }`
3. Create a **second** migration, **do not** delete the first one:

```bash
dotnet ef migrations add AddSupplier
dotnet ef database update
```

4. Generate `SuppliersController` and its views like in Step 8.

Check the history in SQL Server:

```sql
SELECT MigrationId FROM BTC_DB.dbo.__EFMigrationsHistory ORDER BY MigrationId;
```

You should see both `InitialCreate` and `AddSupplier`.

### Step 13 · Build the advanced search

See [How the advanced search works](#-how-the-advanced-search-works) for the full explanation and the code.

### Step 14 · Handle exceptions

Wrap every database access in `try / catch` so that an error never crashes the page. Example from `CategoriesController`:

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create([Bind("Name,Description")] Category category)
{
    if (!ModelState.IsValid) return View(category);
    try
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    catch (DbUpdateException)
    {
        ModelState.AddModelError("", "Error while saving to the database.");
        return View(category);
    }
}
```

| Piece | Role |
|---|---|
| `ModelState.IsValid` | checks the data annotations on the server |
| `[ValidateAntiForgeryToken]` | blocks forged requests (CSRF) |
| `[Bind("Name,Description")]` | accepts only the listed fields, so nobody can post extra data |
| `try / catch` | turns a database error into a readable message |

### Step 15 · Test everything

| # | Test | Expected result |
|---|---|---|
| 1 | Create a category, edit it, view its details | it appears in the list |
| 2 | Create a product and pick a category | the list shows the category **name** |
| 3 | Submit an empty product form | validation messages appear |
| 4 | Create three suppliers with different cities and ratings | they appear in the list |
| 5 | Search by city, then add a rating filter | only matching suppliers remain |
| 6 | Click **Reset** | the full list comes back |

🎉 **Congratulations**, you have rebuilt the whole project.

---

## 🔎 How the advanced search works

The search form on the **Suppliers** page sends its values in the URL (`GET`). Each field is an **optional** parameter of the `Index` action: an empty field means *no filter*.

| Form field | Parameter | Applied filter |
|---|---|---|
| Company name | `companyName` | contains the text |
| City | `city` | contains the text |
| Email | `email` | contains the text |
| Phone | `phone` | contains the text |
| Creation date (from) | `dateFrom` | `CreationDate >= dateFrom` |
| Creation date (to) | `dateTo` | `CreationDate <= dateTo` |
| Minimum rating | `ratingMin` | `Rating >= ratingMin` |
| Maximum rating | `ratingMax` | `Rating <= ratingMax` |
| Active | `isActive` | `IsActive == value` |

```csharp
var suppliers = _context.Suppliers.AsQueryable();

if (!string.IsNullOrWhiteSpace(city))
    suppliers = suppliers.Where(f => f.City.Contains(city));

if (ratingMin.HasValue)
    suppliers = suppliers.Where(f => f.Rating >= ratingMin.Value);

// … same pattern for the other criteria …

return View(await suppliers.OrderBy(f => f.CompanyName).ToListAsync());
```

**Why `AsQueryable()`?** It lets you add the filters one by one. Nothing is sent to SQL Server until `ToListAsync()` runs, so the database receives **one single query** that contains only the filters that were filled in, and SQL Server does the filtering.

**What does `Contains` become?** `WHERE City LIKE '%text%'`. With the default SQL Server collation the search is not case sensitive.

**Why are the values stored in `ViewBag`?** So that the form shows again what the user typed after the page reloads.

Try it by URL:

```text
https://localhost:7002/Suppliers?city=Rabat&ratingMin=4&isActive=true
```

---

## ✅ Requirements checklist

| # | Requirement | Status |
|---|---|---|
| 1 | Empty ASP.NET Core MVC project with the Code First approach (EF Core) | ✅ |
| 2 | A Bootstrap template applied to the whole site | ✅ Bootswatch *Flatly* in `_Layout` |
| 3 | Two model classes created with Code First | ✅ `Category`, `Product` |
| 4 | User interfaces to add, edit, delete and view the details of both classes | ✅ 5 views each |
| 5 | A third class added with the database update history kept | ✅ `Supplier` and the `AddSupplier` migration |
| 6 | A controller and views for the third class, with an advanced search on every attribute | ✅ 9 criteria |
| 7 | C# code that handles exceptions with `try / catch` | ✅ in all three controllers |

---

## 🚧 Known limitations

Being honest about the limits is part of good engineering. These are the points worth improving:

| | Limitation | Suggested improvement |
|---|---|---|
| 🗑️ | **Deleting a category also deletes its products.** EF Core uses *cascade delete* by default for a required relationship, so the "category contains products" message in `CategoriesController` never appears | Configure `DeleteBehavior.Restrict` in `OnModelCreating` and add a migration, or check `Any()` before deleting |
| ⚙️ | `DbUpdateConcurrencyException` handlers cannot trigger, because no entity has a concurrency token | Add `[Timestamp] public byte[] RowVersion { get; set; }` to the entities |
| 📝 | Several `catch (Exception)` blocks show a generic message and do not record the error | Inject `ILogger<T>` and log the exception |
| 🔐 | No authentication or authorization | Add ASP.NET Core Identity |
| 🧪 | No automated tests | Add xUnit tests for the controllers |
| 🌱 | The database is not seeded | Add `HasData` seed data in `OnModelCreating` |

---

## 🔧 Troubleshooting

<details>
<summary><b>❌ "A network-related or instance-specific error occurred…"</b></summary>

SQL Server is not reachable. Check that the service is running and that the `Server=` value in `appsettings.json` matches your instance (`.`, `.\SQLEXPRESS` or `(localdb)\MSSQLLocalDB`).

</details>

<details>
<summary><b>❌ "dotnet ef" is not recognized</b></summary>

Install the tool: `dotnet tool install --global dotnet-ef`, then open a new terminal.

</details>

<details>
<summary><b>❌ The browser shows a certificate warning</b></summary>

Trust the development certificate: `dotnet dev-certs https --trust`.

</details>

<details>
<summary><b>❌ "Cannot open database BTC_DB requested by the login"</b></summary>

The database does not exist yet. Run `dotnet ef database update` from the `BTC` folder.

</details>

<details>
<summary><b>❌ The product list shows an empty category</b></summary>

The `Include(p => p.Category)` call is missing in the action that loads the products.

</details>

<details>
<summary><b>❌ The port is already in use</b></summary>

Change the port in `BTC/Properties/launchSettings.json`, or stop the other application that uses it.

</details>

---

## 👤 Author

**Youssef Lagmouch**

<div align="center">

<sub>Built with ASP.NET Core MVC and Entity Framework Core</sub>

</div>
