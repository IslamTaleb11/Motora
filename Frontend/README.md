# motora-frontend — Vue 3 SPA + Axios → ASP.NET Core

Vue 3 + Vite + vue-router + Axios starter.

## Setup

```bash
npm install
npm run dev
```

- Frontend: http://localhost:5173
- Routes: `/`, `/about`, `/api-test`

## Backend connection

1. Set backend URL in `.env`:
   ```
   VITE_API_URL=http://localhost:5000
   # or https://localhost:7001 — must match your ASP.NET Core launchSettings.json
   ```
2. Axios client: `src/api/http.js` (baseURL = `VITE_API_URL + /api`, JWT via `localStorage.auth_token`).
3. In dev, `/api/*` is proxied by Vite (`vite.config.js`) to `VITE_API_URL` to avoid CORS.
4. Test at http://localhost:5173/api-test (defaults to `GET /api/weatherforecast`).

### ASP.NET Core CORS (if you call backend directly, not via proxy)

```csharp
builder.Services.AddCors(o => o.AddPolicy("spa", p =>
  p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));

app.UseCors("spa");
```

For production, either set `VITE_API_URL=https://your-api...` and rebuild, or serve `dist/` from ASP.NET Core wwwroot with fallback to `index.html` for SPA routing.
