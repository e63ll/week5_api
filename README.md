# Week 5 — ASP.NET Core Web API (Identity + JWT + CRUD + Online Hosting)

A complete ASP.NET Core Web API built from scratch:

1. **ASP.NET Core Identity** — user management (Register & Login)
2. **JWT Authentication** — token generation + Swagger UI "Authorize" button
3. **Full CRUD** — Products endpoints (GET, GET/{id}, POST, PUT, DELETE) with
   Entity Framework Core + PostgreSQL (Npgsql), protected by `[Authorize]`
4. **Online hosting** — publish-ready for free hosts (MonsterASP.NET / Somee / RunASP.NET)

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
├── Migrations/                 # EF Core migrations (PostgreSQL)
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

**Prerequisites:** .NET 8 SDK + a PostgreSQL database.

```bash
# 1) Install EF Core CLI (once)
dotnet tool install --global dotnet-ef --version 8.0.8

# 2) Set your connection string in appsettings.json, then:
dotnet ef migrations add InitialCreate   # only once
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

## Host online (free) — MonsterASP.NET step by step

1. **Create a free account** at [monsterasp.net](https://www.monsterasp.net)
   and verify it.
2. **Create a PostgreSQL database** in the control panel → copy the
   **connection string** (host, port 5432, database, username, password).
3. **Create a website** (ASP.NET) and note its folder / FTP details.
4. **Publish the project**:
   ```bash
   dotnet publish -c Release -o publish
   ```
5. **Set the connection string**: open `publish/appsettings.json` and set
   `DefaultConnection` to the string from step 2 (Npgsql format:
   `Host=...;Port=5432;Database=...;Username=...;Password=...`).
   Tables are created automatically on startup via `db.Database.Migrate()`.
6. **Upload** all files inside the `publish` folder to the website folder
   using FTP (FileZilla) or the control-panel file manager.
7. **Open the live Swagger**: `https://yourname.monsterasp.net/swagger`
   → register → login → Authorize → test the CRUD.

> Alternatives: [Somee.com](https://somee.com) and
> [RunASP.NET](https://www.runasp.net) follow the same idea.

## Notes

- The JWT secret key lives in `appsettings.json` under `"Jwt"` — change it
  before any real deployment.
- Never commit real database passwords to GitHub — keep placeholders in the
  repo and set real values only in the published `appsettings.json`.
- Swagger is enabled in all environments so the hosted link works for grading.
