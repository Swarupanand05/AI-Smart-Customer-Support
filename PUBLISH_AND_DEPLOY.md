# AI-CARE: Student-Friendly Publish (GitHub) & Deploy (Docker Compose) Guide

This guide explains how to cleanly push your project to **GitHub** and deploy all 5 containers (**React + Nginx**, **ASP.NET Core 10 API**, **Python Flask ML API**, **MongoDB**, and **SQL Server**) with **Docker Compose**.

---

## 1. Before You Publish to GitHub

1. **Check that no real secrets are committed:**
   - Never commit `.env`, API keys, or Gmail App Passwords.
   - `.gitignore` already ignores `.env`, `node_modules/`, `bin/`, `obj/`, `venv/`, `*.tgz`, `train.csv`, and `test.csv`, while keeping `.env.example` tracked.
2. **Stage and commit your clean project:**
   ```bash
   cd "D:\Mega Project\AI-Smart-Customer-Support"
   git status
   git add -A
   git commit -m "Clean repo and add student-friendly Docker Compose deployment"
   git push origin swarup
   ```
   *(If pushing to `main`, run `git push origin swarup:main` or merge in GitHub.)*

---

## 2. One-Command Deploy with Docker Compose (Local or Cloud VM / VPS)

### Prerequisites
- Install **Docker Desktop** (Windows/macOS) or **Docker Engine + Compose** (Ubuntu/VPS).
- Ensure at least **4 GB RAM** is available to Docker (SQL Server 2022 uses ~1.5–2 GB).

### Step 1: Create your `.env` file
```bash
cp .env.example .env
```
Edit `.env` if you want to add your **Groq**, **Gemini**, **Google OAuth**, or **Gmail App Password** keys.  
*(Optional: leave placeholders as-is to run offline with built-in FAQs + diagnostic fallback!)*

### Step 2: Build and Start All Services
```bash
docker compose up --build -d
```

### Step 3: Verify Everything Is Running
```bash
docker compose ps
```
Open in your browser:
- **React App:** http://localhost:3000
- **ASP.NET Core API:** http://localhost:5273
- **Python ML Health:** http://localhost:5001/health

### Step 4: View Logs or Stop
```bash
# View live logs
docker compose logs -f

# Stop containers (keeps database data)
docker compose down

# Stop and wipe database volumes
docker compose down -v
```

---

## 3. Deploying to a Server / VPS (DigitalOcean, AWS EC2, Azure VM)

1. SSH into your Ubuntu server with Docker installed and clone your GitHub repo:
   ```bash
   git clone https://github.com/Swarupanand05/AI-Smart-Customer-Support.git
   cd AI-Smart-Customer-Support
   cp .env.example .env
   ```
2. Update `.env` with your server's public IP or domain:
   ```env
   REACT_APP_API_URL=http://<YOUR_SERVER_IP>:5273/api
   CORS_ALLOWED_ORIGINS=http://<YOUR_SERVER_IP>:3000
   JWT_SECRET_KEY=REPLACE_WITH_LONG_RANDOM_SECRET
   MSSQL_SA_PASSWORD=YourStrongDbPassword@2026
   ```
3. Open firewall ports `3000` and `5273` (keep `5001`, `1433`, and `27017` closed to public internet) and run:
   ```bash
   docker compose up --build -d
   ```

---

## 4. Demo Login Credentials
- **Admin:** `admin@support.com` / `Admin@123`
- **Customer:** Register any new account on the Sign Up page.
