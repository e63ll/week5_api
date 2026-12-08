# Week 5 — ASP.NET Core Web API (Identity + JWT + CRUD + Online Hosting)

A complete ASP.NET Core Web API built from scratch:

1. **ASP.NET Core Identity** — user management (Register & Login)
2. **JWT Authentication** — token generation + Swagger UI "Authorize" button
3. **Full CRUD** — Products endpoints (GET, GET/{id}, POST, PUT, DELETE) with
   Entity Framework Core + SQL Server, protected by `[Authorize]`
4. **Online hosting** — publish-ready for free hosts (Somee / MonsterASP.NET / RunASP.NET)

## Project structure

```
Week5Api/
├── Program.cs                  # DI, Identity, JWT, Swagger, CORS, migrations on startup
├── appsettings.json            # Connection string + JWT settings
├── Controllers/
│   ├── AuthController.cs       # POST /api/auth/register , /login
│   └── ProductsController.cs   # Full CRUD, [Authorize]
├── Data/
│   └── ApplicationDbContext.cs # IdentityDbContext + Products DbSet
├── Models/
│   ├── ApplicationUser.cs      # IdentityUser + FullName
│   ├── Product.cs              # CRUD entity
│   └── DTOs/                   # Register/Login/AuthResponse/Product DTOs
└── Services/
    ├── ITokenService.cs
    └── TokenService.cs         # JWT generation
```

## API endpoints

| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/register` | No | Register a new user |
| POST | `/api/auth/login` | No | Login → returns JWT token |
| GET | `/api/products` | Yes | List all products |
| GET | `/api/products/{id}` | Yes | Get one product |
| POST | `/api/products` | Yes | Create a product |
| PUT | `/api/products/{id}` | Yes | Update a product |
| DELETE | `/api/products/{id}` | Yes | Delete a product |

## Run locally

**Prerequisites:** .NET 8 SDK + SQL Server (LocalDB comes with Visual Studio).

```bash
# 1) Install EF Core CLI (once)
dotnet tool install --global dotnet-ef

# 2) Create the migration and the database
dotnet ef migrations add InitialCreate
dotnet ef database update

# 3) Run the API (Swagger opens automatically)
dotnet run
```

Swagger UI: `https://localhost:7001/swagger`

### Test flow in Swagger

1. `POST /api/auth/register` → create a user, e.g. `student@test.com` / `123456`
2. `POST /api/auth/login` → copy the returned `token`
3. Click **Authorize** (top right) → paste the token → **Authorize**
4. Try the Products CRUD endpoints — they now return data instead of 401

## Host online (free) — Somee.com step by step

1. **Create a free account** at [somee.com](https://somee.com).
2. **Create a database**: control panel → *Databases* → *New Database*.
   Copy the **connection string** it gives you.
3. **Create a website**: *Websites* → *New Website* → choose **ASP.NET**,
   note the website folder name (e.g. `yourname.somee.com`).
4. **Publish the project** from your machine:
   ```bash
   dotnet publish -c Release -o publish
   ```
5. **Update the connection string**: open `publish/appsettings.json` and replace
   `DefaultConnection` with the connection string from step 2.
   (Tables are created automatically on startup via `db.Database.Migrate()`.)
6. **Upload** all files inside the `publish` folder to the website folder
   using Somee's file manager or FTP (FileZilla).
7. **Open the live Swagger**: `https://yourname.somee.com/swagger`
   → register → login → Authorize → test the CRUD.

> Alternatives: [MonsterASP.NET](https://www.monsterasp.net) and
> [RunASP.NET](https://www.runasp.net) follow the same idea
> (free ASP.NET hosting + free SQL Server database).

## Notes

- The JWT secret key lives in `appsettings.json` under `"Jwt"` — change it
  before any real deployment.
- Swagger is enabled in all environments so the hosted link works for grading.
