# FashionHub

A fashion e-commerce web application for browsing a product catalogue, viewing product details, and adding products to a shopping cart. The project uses ASP.NET Core MVC with Entity Framework Core and SQL Server/Azure SQL, and includes Stripe checkout configuration.

**Live demo:** [Open FashionHub](https://fashionhub-demo-2026-hzgthmh6dsd8dpc6.swedencentral-01.azurewebsites.net/)

> This repository is a demo project. Do not use it for real customer payments or production commerce without reviewing its security, payment, privacy, and operational setup.

## Features

- Browse products, categories, and new arrivals
- Search the product catalogue
- View product details, including available colors and sizes when configured for a product
- Add products to the shopping cart and select quantity
- Store product, cart, and order data in SQL Server
- Stripe checkout integration (requires valid Stripe configuration)
- Application Insights monitoring when configured

## Technology

- C# and ASP.NET Core MVC
- Entity Framework Core migrations
- SQL Server / Azure SQL Database
- Stripe integration
- Azure App Service deployment
- Application Insights (optional monitoring)

## Getting started

### Prerequisites

- .NET SDK compatible with the target framework declared in `FashionHub.csproj`
- SQL Server, Azure SQL Database, or a local SQL Server instance
- Visual Studio, VS Code, or another .NET-compatible editor
- Stripe test credentials if you want to exercise checkout locally

## Screenshots

### Home page
![FashionHub home page](screenshot_home.png)

### Product catalogue
![FashionHub product catalogue](screenshot_product.png)

### Product details
![FashionHub product details](screenshots/product-details.png)

### Shopping cart
![FashionHub shopping cart](screenshots/cart.png)

### 1. Get the source

```bash
git clone <your-repository-url>
cd <repository-folder>
```

Open the solution in Visual Studio, or locate the directory containing `FashionHub.csproj` and run the following commands there.

### 2. Configure local settings

Use .NET User Secrets or environment variables for credentials. Do not commit real connection strings, Stripe keys, or webhook secrets.

Configure the database connection using the connection-string key referenced by the application (check `appsettings.json` / `Program.cs`). If the application uses the conventional `DefaultConnection` key, an environment variable can be set like this:

```text
ConnectionStrings__DefaultConnection=<your-local-or-development-sql-connection-string>
```

Configure Stripe only when using checkout:

```text
Stripe__SecretKey=<your-stripe-test-secret-key>
Stripe__WebhookSecret=<your-stripe-test-webhook-secret>
```

For local development, set `ASPNETCORE_ENVIRONMENT` to `Development`. For Azure or any deployed environment, keep it set to `Production`; never expose detailed developer exception pages to visitors.

### 3. Restore and build

```bash
dotnet restore
dotnet build
```

### 4. Apply database migrations

For a **local or disposable development database**, from the project directory run:

```bash
dotnet ef database update
```

If `dotnet ef` is unavailable, install the EF Core CLI tool and ensure its version is compatible with the EF Core packages used by the project. In Visual Studio Package Manager Console, the equivalent is:

```powershell
Update-Database
```

For a shared or production database, do not run migrations blindly. Generate and review a SQL migration script, verify its target database, and apply it through an approved deployment and backup/recovery process. Keep the code's migration history and database schema in sync.

### 5. Run the application

```bash
dotnet run
```

Use the local URL printed in the terminal to open the site.

## Product colors and sizes

Product details can display a color and size options when the corresponding product record has values. Sizes are stored as comma-separated text (for example, `S,M,L` or `35,36,37,38,39,40`) by the current details view. A database schema migration creates the relevant columns, but existing product rows must also be populated with accurate inventory data. Do not advertise sizes or colors that are not actually available.

## Configuration and deployment notes

- Store secrets in User Secrets for local development and in a secure configuration store such as Azure App Service application settings or Key Vault for deployment.
- Set `ASPNETCORE_ENVIRONMENT=Production` in deployed environments.
- Confirm the deployed app points to the intended database before applying schema changes.
- Review generated EF Core migration SQL before production use; take a backup or establish a recovery plan.
- Configure Stripe webhooks with the deployed endpoint and the matching webhook secret before relying on webhook-driven order updates.
- Enable and review Application Insights / application logs to diagnose runtime errors. Never expose secret values in screenshots, logs, issues, or commits.

## Repository structure

The exact structure may vary; the project follows the standard ASP.NET Core MVC pattern:

```text
FashionHub/
├── Controllers/       # MVC controllers and request handling
├── Models/            # Product, cart, order, and related models
├── Data/              # EF Core DbContext and migrations
├── Views/             # Razor views
├── wwwroot/           # CSS, JavaScript, and static assets
├── appsettings.json   # Non-secret application configuration
└── FashionHub.csproj
```

## Troubleshooting

- **`Invalid column name` from SQL Server:** verify the app uses the intended database, review pending migrations, and apply the appropriate reviewed migration script to that database.
- **Color or size does not appear:** confirm the product row has non-empty `Color` / `Sizes` values and that the deployed app contains the corresponding model and view changes.
- **Checkout fails:** verify Stripe test/live mode, configured keys, webhook endpoint, and application logs. Never paste secret keys into an issue or chat.
- **Database connection fails:** check database availability, network access rules, connection configuration, and logs. Avoid broadly opening database access as a quick fix.

## Contributing

1. Create a feature branch.
2. Make a focused change and include or update tests where appropriate.
3. Build and test locally.
4. For data-model changes, add and review an EF Core migration; do not commit production credentials or apply unreviewed schema changes.
5. Open a pull request describing the change and any database/configuration steps.

## License

No license has been specified. Add a `LICENSE` file before permitting reuse or redistribution.
