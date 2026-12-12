# Deployment

The Angular frontend is hosted on Vercel, the ASP.NET Core API on Render, and
PostgreSQL remains on Supabase.

## Before deploying

- Ensure the Supabase schema and required initial data are set up.
- Rotate any database credentials that have ever been committed or shared.
- Generate a unique JWT signing key of at least 32 characters. Do not commit
  either secret to the repository.

## Deploy the API

1. In Render, create a **Blueprint** from this repository and select
   `render.yaml`. The blueprint builds the API from its Dockerfile.
2. Set the prompted environment variables:
   - `ConnectionStrings__Supabase`: the Supabase PostgreSQL connection string,
     including its password and SSL settings.
   - `Jwt__Key`: the newly generated JWT signing key.
   - `Cors__AllowedOrigin`: the exact Vercel production origin, for example
     `https://your-project.vercel.app` (no trailing slash).
3. Wait for the service health check at `/api/health` to pass. The configured
   API URL is `https://kinlong-smart360-api.onrender.com/api`.

## Deploy the frontend

1. Import the repository into Vercel.
2. Set the project **Root Directory** to `frontend`.
3. Use the `feat/tharaha` branch for a preview deployment, or the branch you
   intend to use for production. Vercel reads `frontend/vercel.json` for the
   Angular build and SPA routing configuration.

The production Angular build uses
`frontend/src/environments/environment.production.ts` for its API URL. If
Render assigns the service a different hostname, update that URL and redeploy
the frontend. After choosing the Vercel production domain, set the API's
`Cors__AllowedOrigin` to that exact origin in Render and redeploy the API.

Vercel preview URLs have different origins; they will not be allowed by the
production API's single-origin CORS setting.
