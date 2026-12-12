# KIN LONG SMART360

Client meeting and follow-up workspace. Built from `KIN_LONG_SMART360_Offline_Demo.html`.

| Part | Tech | Folder |
|------|------|--------|
| Front end | Angular 18 (standalone components) | `frontend/` |
| Back end  | C# / ASP.NET Core 8 Web API | `backend/Smart360.Api/` |
| Database  | Supabase (Postgres) | `database/` |

## 1. Set up the database (Supabase)
1. Open your project's **SQL Editor** in the Supabase dashboard.
2. Run `database/01_schema.sql` (creates tables).
3. Run `database/02_seed.sql` (adds sample users, clients, meetings, tasks, products).
   It can be re-run any time to reset the sample data.

## 2. Run the API
1. In Supabase go to **Project Settings > Database** and copy the connection string.
   (If your network has no IPv6, use the **Session pooler** string instead of the direct one.)
2. Keep the password out of the code:
   ```bash
   cd backend/Smart360.Api
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:Supabase" "Host=;Port=5432;Database=postgres;Username=postgres;Password=YOUR_PASSWORD;SSL Mode=Require;Trust Server Certificate=true"
   dotnet user-secrets set "ConnectionStrings:Supabase" "Host=aws-1-ap-northeast-1.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.ejiayjxkijxvsavsozgw;Password=YOUR_PASSWORD;SSL Mode=Require;Trust Server Certificate=true"
   dotnet user-secrets set "Jwt:Key" "GENERATE_A_RANDOM_SECRET_OF_AT_LEAST_32_CHARACTERS"
   dotnet run
   ```
3. Swagger opens at http://localhost:5080/swagger

## 3. Run the web app
```bash
cd frontend
npm install
npm start
```
Open http://localhost:4200

## Sample logins
Password for every account: `Smart360@2026`

| Role | Email | What they see |
|------|-------|---------------|
| General Manager | gm@kinlong.demo | everything |
| Sales Manager | manager@kinlong.demo | all Western-zone records |
| Sales Engineer | sales@kinlong.demo | only their own records |
| Technical Manager | technical@kinlong.demo | all Western-zone records |
| Sales Engineer (South) | south@kinlong.demo | only their own (Southern zone) |
| System Administrator | admin@kinlong.demo | everything + Users page |

## How the code is organised
**Backend** - `Controllers` (thin, just receive requests) -> `Services` (the real logic) -> `Data` (database) .
`DataScope` is the one place that decides which records each role may see.

**Frontend** - one component per area, each in its own folder:
`features/login`, `features/dashboard` (+ one component per card), `features/clients`,
`features/meetings`, `features/tasks`, `features/products`, `features/users`,
`layout/sidebar`, `layout/topbar`, `layout/shell`. API calls live in `core/services`.

## Not built yet (from the sample)
AI Meeting Studio, Monthly Reports and export, notifications, and the "add / edit" forms
(the API already has create endpoints for clients, meetings and tasks).
