# AI-CARE: Student-Friendly Publish (GitHub) & Deploy Guide

This guide covers **two deployment paths**:
- **Option A (100% Free Cloud Hosting — Best for Portfolio Links):** Vercel (React) + Render (ASP.NET Core & Python ML) + MongoDB Atlas + Neon PostgreSQL (or built-in SQLite).
- **Option B (Docker Compose — Local or Single Cloud VM):** All 5 containers in one command.

---

## Option A: 100% Free Portfolio Deployment (Vercel + Render + MongoDB Atlas + Neon)

### 1. MongoDB Atlas (Free Forever `M0`)
1. Create a free cluster at `mongodb.com/atlas`, create a database user, and copy your `mongodb+srv://...` connection string (replace `<db_password>`).
2. Under **Security → Network Access**, add **`0.0.0.0/0`** (*Allow Access from Anywhere*) so Render can connect.

### 2. Free User Database (PostgreSQL on Neon — OR zero-setup SQLite)
- **Recommended (Persistent Free PostgreSQL):** Create a free project at `neon.tech` and copy your `postgresql://...` connection string.
- **Quickest Zero-Signup Alternative:** Set `ConnectionStrings__DefaultConnection` = `Data Source=aicare.db` (uses SQLite; note Render Free disks reset on redeploys).

### 3. Deploy Python ML API on Render (Free Docker Service)
1. Go to `render.com` → **New + → Web Service** → connect `Swarupanand05/AI-Smart-Customer-Support` (branch `swarup`).
2. Settings:
   - **Language:** `Docker`
   - **Root Directory:** `SPT/ML_API`
   - **Instance Type:** `Free`
3. Deploy and copy its URL (e.g., `https://aicare-ml.onrender.com`).

### 4. Deploy ASP.NET Core 10 API on Render (Free Docker Service)
1. **New + → Web Service** → connect the same GitHub repo (branch `swarup`).
2. Settings:
   - **Language:** `Docker`
   - **Root Directory:** `SPT/dotnet-api/SupportAPI`
   - **Instance Type:** `Free`
3. Add **Environment Variables**:
   - `ConnectionStrings__DefaultConnection` = *your Neon `postgresql://...` URI (or `Data Source=aicare.db`)*
   - `MongoDB__ConnectionString` = *your MongoDB Atlas `mongodb+srv://...` URI*
   - `MongoDB__DatabaseName` = `SupportDB`
   - `MLApi__BaseUrl` = `https://aicare-ml.onrender.com` *(your ML service URL from Step 3)*
   - `Jwt__Key` = *any 32+ character random secret string*
   - `Cors__AllowedOrigins` = `https://your-app.vercel.app` *(update right after Step 5)*
   - *(Optional)* `Groq__ApiKey`, `Gemini__ApiKey`, `Google__ClientId`, `Smtp__SenderEmail`, `Smtp__AppPassword`
4. Deploy and copy its URL (e.g., `https://aicare-api.onrender.com`).

### 5. Deploy React Frontend on Vercel (Free Forever)
1. Go to `vercel.com` → **Add New → Project** → import `AI-Smart-Customer-Support`.
2. Configure:
   - **Root Directory:** `SPT/Frontend/login-app`
   - **Framework Preset:** `Create React App`
   - **Build Command:** `npm run build`
   - **Output Directory:** `build`
   - *(In Project Settings → Git, set **Production Branch** to `swarup` if not merged to `main`.)*
3. Add **Environment Variables**:
   - `REACT_APP_API_URL` = `https://aicare-api.onrender.com/api` *(must end with `/api`)*
   - *(Optional)* `REACT_APP_GOOGLE_CLIENT_ID` = *your Google OAuth Client ID*
4. Click **Deploy**! Copy your live Vercel URL (`https://...vercel.app`), paste it into `Cors__AllowedOrigins` on Render (`support-api`), and save/redeploy `support-api`.

---

## Option B: One-Command Deploy with Docker Compose (Local or VPS)

```bash
cp .env.example .env
docker compose up --build -d
```
Open:
- **React App:** http://localhost:3000
- **ASP.NET Core API:** http://localhost:5273
- **Python ML Health:** http://localhost:5001/health

---

## Demo Credentials
- **Admin:** `admin@support.com` / `Admin@123`
- **Customer:** Register any new account on the Sign Up page.
