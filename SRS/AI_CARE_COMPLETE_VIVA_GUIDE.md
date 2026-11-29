# AI-CARE: Complete Project Viva Preparation Guide (160+ Q&As)

> **Project Name:** AI-CARE – AI-Driven Customer Assistance and Real-Time Escalation Framework  
> **Repository Root:** `AI-Smart-Customer-Support/` (`SPT/Frontend/login-app`, `SPT/dotnet-api/SupportAPI`, `SPT/ML_API`)

Every technical answer below follows the viva-ready structure: **Simple Meaning**, **How We Use It** (with exact files/functions/metrics from our repository), and **Possible Follow-up**.

---

## Section A: Basic Project Understanding (12 Q&As)

### 1. What is AI-CARE?
- **Simple Meaning:** An intelligent customer support web application where an AI chatbot answers queries, classifies problems, detects customer mood, and escalates unresolved issues to human support agents.
- **How We Use It:** Built as three connected services: a **React 19** frontend (`:3000`), an **ASP.NET Core 10** API gateway (`:5273`), and a **Python Flask** ML microservice (`:5001`), backed by **SQL Server LocalDB** and **MongoDB**.
- **Possible Follow-up:** *What does the acronym AI-CARE stand for?* AI-Driven Customer Assistance and Real-Time Escalation.

### 2. What problem does our project solve?
- **Simple Meaning:** Traditional support teams drown in repetitive questions ("Where is my order?") while urgent angry complaints (double billing charges, hacked accounts) wait in a first-come-first-served queue.
- **How We Use It:** AI-CARE auto-resolves common queries via `AIService.GetReply()` and cloud LLMs, while `ML_API/app.py` automatically tags every issue's category, sentiment, and priority before it reaches `AdminDashboard.jsx`.
- **Possible Follow-up:** *How does it help human agents specifically?* Agents see pre-diagnosed category, sentiment, priority, full chat transcript, and 1-click resolution templates.

### 3. Why did we select this project?
- **Simple Meaning:** Customer support is a high-impact industry domain that lets us integrate full-stack software engineering, databases, NLP/Machine Learning, and modern Generative AI in one working product.
- **How We Use It:** Instead of building a toy single-script chatbot, we engineered JWT auth, Google OAuth, multi-turn MongoDB sessions, Scikit-Learn classification pipelines, Groq/Gemini failover, and automated SMTP emails.
- **Possible Follow-up:** *What was the hardest engineering challenge?* Preventing ML data leakage and tuning hybrid regex guardrails so IT Helpdesk training bias didn't misclassify e-commerce billing/shipping queries.

### 4. What is the main objective of AI-CARE?
- **Simple Meaning:** Reduce support response time and agent workload without sacrificing empathy or escalation safety.
- **How We Use It:** Instant FAQ matching answers routine policy questions in milliseconds, Groq/Gemini handles open-ended multi-turn conversations, and unsatisfied customers escalate full chat transcripts to MongoDB tickets in one click.
- **Possible Follow-up:** *Does the bot automatically open a ticket for every message?* No—`ChatController.cs` sets `ticketCreated = false`; tickets are created on user request via the satisfaction feedback button in `Chatbot.jsx`.

### 5. What makes AI-CARE different from a traditional rule-based chatbot?
- **Simple Meaning:** Traditional bots break when users rephrase sentences or send follow-ups like `"OD-492019"` or `"What next?"`.
- **How We Use It:** AI-CARE uses TF-IDF n-grams + Logistic Regression for statistical classification, regex domain guardrails for precision, `ChatSessionController` + `ChatController` for multi-turn context inheritance, and Groq/Gemini for natural multilingual replies.
- **Possible Follow-up:** *What happens if the user switches language to Hindi or Hinglish?* `clean_text` preserves Unicode, regexes match Hinglish/Hindi patterns (`paise kat gaye`), and `AIService`'s system prompt tells the LLM to reply in the user's exact language.

### 6. What is the contribution of Artificial Intelligence (AI) in AI-CARE?
- **Simple Meaning:** AI powers both the understanding of customer text and the generation of human-like support responses.
- **How We Use It:** Predictive AI (`ML_API/app.py`) classifies category & sentiment; Heuristic AI (`AIService.GetReply` + `REFINED_CATEGORY_PATTERNS`) ensures deterministic accuracy; Generative AI (`TryGroqModels` / `TryGeminiModels`) drafts contextual replies.
- **Possible Follow-up:** *Which part is Generative AI vs Predictive AI?* Groq/Gemini are Generative AI; Scikit-Learn Logistic Regression models are Predictive AI.

### 7. What is the role of Machine Learning (ML) specifically?
- **Simple Meaning:** ML learns patterns from historical support datasets so the system can classify unseen messages into 8 categories and 3 sentiments with confidence scores.
- **How We Use It:** `category_model.pkl` (trained on 13,239 deduplicated rows) and `sentiment_model.pkl` (trained on 24,328 review/tweet/ticket rows) run in `app.py` via `/predict`.
- **Possible Follow-up:** *Why combine ML with regex rules?* Raw ML alone scored 43.75% on our independent e-commerce benchmark due to IT helpdesk bias; adding hybrid guardrails raised it to 61.25%.

### 8. What are the major modules of AI-CARE?
- **Simple Meaning:** Five core modules divide the responsibilities cleanly.
- **How We Use It:** (1) Authentication & RBAC (`AuthController`, `JwtService`, `Login.jsx`, `Register.jsx`), (2) AI Chat & Context Engine (`ChatController`, `AIService`, `Chatbot.jsx`), (3) ML Classification Service (`ML_API/app.py`, `MLService`), (4) Session History (`ChatSessionController`, `ChatSidebar.jsx`), (5) Ticket & Admin Management (`TicketController`, `MongoService`, `EmailService`, `AdminDashboard.jsx`).
- **Possible Follow-up:** *Which module handles duplicate ticket checks?* `TicketController.CreateTicket` calling `MongoService.FindRecentDuplicateTicket`.

### 9. Who are the intended users?
- **Simple Meaning:** Online shoppers/end-customers needing help, and customer support agents/administrators managing escalations.
- **How We Use It:** Customers get `/dashboard` (`ProtectedRoute`); Admins get `/admin` (`AdminRoute`) via `admin@support.com` or `"Admin"` role JWTs.
- **Possible Follow-up:** *Can a regular user access `/admin` in the browser?* `AdminRoute.jsx` redirects non-admin users back to `/dashboard`.

### 10. What are the limitations of our current implementation?
- **Simple Meaning:** Being honest about real gaps shows engineering maturity.
- **How We Use It:** (1) No live Order Management System (OMS) database lookup for Order IDs, (2) `AdminDashboard.jsx` doesn't yet render charts from `GET /api/ticket/analytics` or `/metrics`, (3) `PasswordHasher.cs` uses unsalted SHA-256 and `TicketController` lacks `[Authorize(Roles="Admin")]`, (4) `Single-word` complaints like `"Broken"` hit the 1-word greeting bypass in `/predict`.
- **Possible Follow-up:** *How would you fix the single-word complaint bug?* Check `NEGATIVE_SIGNAL_WORDS` before the `len(msg_low.split()) <= 1` bypass in `app.py`.

### 11. What happens when a user is satisfied vs. unsatisfied with a bot reply?
- **Simple Meaning:** Satisfied clicks close the feedback loop locally; unsatisfied clicks escalate the entire conversation to a human support ticket.
- **How We Use It:** In `Chatbot.jsx` (`handleSatisfaction`), clicking `Yes, satisfied` sets `feedbackGiven: "satisfied"` (`Resolved (Self-Service)`). Clicking `No, escalate to human agent` calls `ticketAPI.create` with `threadHistory` and displays a ticket confirmation message.
- **Possible Follow-up:** *Are greetings given satisfaction buttons?* No—`!msg.meta.isGreeting` hides feedback buttons on greetings.

### 12. How does AI-CARE handle offline or API-key-free demonstration?
- **Simple Meaning:** Every external service has a built-in fallback so the project still runs smoothly during demos without paid keys.
- **How We Use It:** If Groq/Gemini keys are `YOUR_*_HERE`, `AIService` uses `GetReply()` + `GetContextualDiagnosticFallback()`; if `Smtp:AppPassword` is unset, `EmailService` logs a warning and returns `false`; if Flask `:5001` is down, `MLService` runs `ExecuteControlledFallback()`.
- **Possible Follow-up:** *Which local services MUST be running for full functionality?* MongoDB (`27017`), SQL Server LocalDB, .NET API (`5273`), Flask ML API (`5001`), and React (`3000`).

---

## Section B: System Architecture (14 Q&As + Diagrams)

### Architecture & Execution-Flow Diagrams
*(Verified directly from `App.js`, `Program.cs`, `ChatController.cs`, `ML_API/app.py`, and `MongoService.cs`)*

```mermaid
flowchart LR
    UI["React 19 SPA (:3000)<br/>Login · Dashboard · Chatbot · AdminDashboard"]
    API["ASP.NET Core 10 Gateway (:5273)<br/>Auth · Chat · ChatSession · Ticket"]
    ML["Python Flask ML API (:5001)<br/>/predict · /health · /metrics · /retrain"]
    SQL[("SQL Server LocalDB<br/>Users Table")]
    MONGO[("MongoDB SupportDB<br/>Tickets · Chats · ChatSessions")]
    EXT["External Services<br/>Groq · Gemini · Google OAuth · Gmail SMTP"]

    UI <-->|"HTTP JSON + JWT"| API
    API <-->|"EF Core 10"| SQL
    API <-->|"MongoDB Driver"| MONGO
    API <-->|"POST /predict"| ML
    API <-->|"HTTPS / SMTP"| EXT
```

### 13. What kind of architecture does AI-CARE follow?
- **Simple Meaning:** A decoupled **polyglot microservices-oriented three-tier architecture** where UI, business gateway, and ML inference run as independent processes.
- **How We Use It:** React (`:3000`) handles presentation, ASP.NET Core (`:5273`) handles orchestration/auth/DB, and Flask (`:5001`) handles Python ML.
- **Possible Follow-up:** *Why call it "polyglot"?* Because it uses three different languages/runtimes (JavaScript/React, C#/.NET, Python/Flask) communicating over HTTP/JSON.

### 14. Why use an API Gateway (ASP.NET Core) instead of having React call Flask and MongoDB directly?
- **Simple Meaning:** React runs in the user's browser, so it cannot safely hold database credentials, LLM API keys, or enforce server-side business rules.
- **How We Use It:** `SupportAPI` (`:5273`) acts as the single secure entry point—validating JWTs, hiding Groq/Gemini/SMTP keys, orchestrating ML + LLM + DB calls, and preventing duplicate tickets.
- **Possible Follow-up:** *What port does React talk to?* Only `http://localhost:5273/api` (configured in `api.js`), never `:5001` directly.

### 15. Why separate the Python ML service from the .NET backend?
- **Simple Meaning:** .NET excels at typed REST APIs, EF Core, and concurrency, while Python has Scikit-Learn, Pandas, and NumPy for ML.
- **How We Use It:** Separating `SPT/ML_API/app.py` onto port `5001` lets the ML model stay loaded in Python memory and be updated or retrained (`/retrain`) independently of .NET builds.
- **Possible Follow-up:** *How do .NET and Python exchange data?* `MLService.cs` sends `POST http://127.0.0.1:5001/predict` with JSON `{"message": "..."}` and parses JSON back into `MLResponse`.

### 16. Compare Microservices vs. Monolithic architecture in the context of AI-CARE.
- **Simple Meaning:** Monoliths bundle everything into one codebase/process; microservices split independent capabilities into separate services.
- **How We Use It:** AI-CARE splits ML inference (`ML_API`) from the core web backend (`SupportAPI`) and SPA (`login-app`). The core backend itself is a modular monolith (Auth, Chat, Sessions, Tickets in one API) to avoid unnecessary network hops between tightly coupled controllers.
- **Possible Follow-up:** *When would you split `TicketController` into its own microservice?* At large enterprise scale with separate engineering teams and independent scaling requirements.

### 17. What is Dependency Injection (DI) and how does `Program.cs` use it?
- **Simple Meaning:** Instead of classes creating their own dependencies with `new`, a central container provides them automatically via constructors.
- **How We Use It:** `Program.cs` registers `MongoService`, `EmailService`, `JwtService`, `AIService`, `AppDbContext`, and `MLService`, injecting them into `AuthController`, `ChatController`, `ChatSessionController`, and `TicketController`.
- **Possible Follow-up:** *Give the 3 DI lifetimes in ASP.NET Core.* `Transient` (per injection), `Scoped` (per HTTP request), and `Singleton` (once per app lifetime).

### 18. Explain the end-to-end flow of a single customer chat message across all layers.
- **Simple Meaning:** Click Send $\rightarrow$ save user turn $\rightarrow$ classify intent/sentiment $\rightarrow$ pick FAQ or LLM $\rightarrow$ save & display bot turn.
- **How We Use It:** `Chatbot.jsx` creates/uses a session via `chatSessionAPI`, calls `chatAPI.sendMessage` (`POST /api/chat`), `ChatController` loads session context from MongoDB, calls `MLService.Predict` (`:5001/predict`), checks `AIService.GetReply` or `GetGroqReply`, logs to `Chats`, and returns JSON to React, which saves the bot turn to `ChatSessions`.
- **Possible Follow-up:** *What happens if the user didn't start a session yet?* `Chatbot.jsx` automatically calls `POST /api/chatsession` before sending the message.

### 19. How does Client-Server communication work between React and ASP.NET Core?
- **Simple Meaning:** Stateless HTTP/1.1 REST requests exchanging JSON payloads with JWT `Authorization` headers.
- **How We Use It:** `apiFetch()` in `SPT/Frontend/login-app/src/services/api.js` serializes JS objects via `JSON.stringify`, sends `Content-Type: application/json`, and parses `response.json()`.
- **Possible Follow-up:** *Why did we enable CORS in `Program.cs`?* Because `:3000` (React) and `:5273` (.NET) are different origins (ports), so browsers block cross-origin requests without `Access-Control-Allow-Origin`.

### 20. Explain the Tri-Tier Resolution Pipeline in `ChatController` + `AIService`.
- **Simple Meaning:** Fast/free checks run first; slower/costlier cloud LLMs run only when needed.
- **How We Use It:** Tier 1: Local Flask ML (`:5001`) classifies Category/Sentiment/Priority; Tier 2: `AIService.GetReply` checks 30+ in-memory FAQs; Tier 3: `AIService.GetAIReply` calls Groq $\rightarrow$ Gemini $\rightarrow$ Local Diagnostic Fallback.
- **Possible Follow-up:** *Does Tier 2 run for `"OD-12345"`?* No—`ChatController` skips FAQ for Order IDs and short follow-ups (`if (!isOrderId && !isShortFollowUp)`).

### 21. How does `Program.cs` initialize both databases automatically on startup?
- **Simple Meaning:** On boot, before accepting HTTP traffic, `Program.cs` creates a temporary DI scope to verify SQL tables and MongoDB indexes exist.
- **How We Use It:** Lines 144–159 call `db.Database.EnsureCreated()` on `AppDbContext` and `await mongo.CreateIndexesAsync()` inside a non-fatal `try/catch`.
- **Possible Follow-up:** *Why wrap startup DB initialization in `try/catch`?* So if a database is temporarily stopped during startup, the API logs a warning instead of crashing immediately.

### 22. What is the role of `HttpClientFactory` in `Program.cs`?
- **Simple Meaning:** A factory that pools and reuses underlying HTTP connections safely instead of opening new sockets on every API call.
- **How We Use It:** `Program.cs` registers `"GroqClient"` (15s timeout), `"GeminiClient"` (20s timeout), and typed `AddHttpClient<MLService>()` (10s timeout).
- **Possible Follow-up:** *Why add `User-Agent: SupportAPI/1.0` on GroqClient?* Prevents Cloudflare error 1010 blocks on outgoing .NET requests to `api.groq.com`.

### 23. Explain the difference between `Chats` and `ChatSessions` in MongoDB.
- **Simple Meaning:** `Chats` is a flat audit log of individual Q&A pairs, while `ChatSessions` is a full multi-turn thread used by the sidebar and context inheritance.
- **How We Use It:** `ChatController` writes each turn to `Chats` via `SaveChat()`, while `Chatbot.jsx` + `ChatSessionController` maintain named `ChatSessions` documents containing `List<SessionMessage>` and `Title`.
- **Possible Follow-up:** *Which collection does `ChatController` read for multi-turn context?* `ChatSessions` (via `_mongoService.GetSession(req.SessionId)`).

### 24. How does `TicketController` fit into the overall architecture?
- **Simple Meaning:** It bridges customer chat escalations with the Admin resolution workflow and email notifications.
- **How We Use It:** Receives escalations (`POST /api/ticket`), serves tickets (`GET /api/ticket`), aggregates KPIs (`GET /api/ticket/analytics`), handles admin updates (`PUT`, `PATCH`), and appends user follow-ups (`POST /api/ticket/{id}/reply`).
- **Possible Follow-up:** *Where are tickets stored?* In the `Tickets` collection inside MongoDB `SupportDB`.

### 25. Why is `launchSettings.json` configured to listen on HTTP port `5273`?
- **Simple Meaning:** Avoids local HTTPS self-signed certificate trust errors between React (`http://localhost:3000`) and .NET during development.
- **How We Use It:** `launchSettings.json` sets `"applicationUrl": "http://localhost:5273"` for the default `"http"` profile, matching `BASE_URL` in `api.js` and `app.UseHttpsRedirection()` being commented out in `Program.cs`.
- **Possible Follow-up:** *Should HTTPS be re-enabled in production?* Yes—production traffic must use TLS/HTTPS to protect JWTs and passwords in transit.

### 26. How do the 3 services start together in your workspace?
- **Simple Meaning:** Launcher scripts automate building the .NET API and starting Flask, .NET, and React in order.
- **How We Use It:** `run_project.ps1` / `run_project.bat` run `dotnet build`, then launch Python `.venv\Scripts\python.exe app.py` (`:5001`), `dotnet run` (`:5273`), and `npm start` (`:3000`).
- **Possible Follow-up:** *Why does `run_project.ps1` kill any existing `SupportAPI` process first?* Because a running `SupportAPI.exe` locks `SupportAPI.dll` on Windows and blocks `dotnet build`.

---

## Section C: Important Coding Questions (20 Q&As — Connected to Exact Source Code)

> Each question below gives the exact file, symbol, code snippet, line explanation, I/O, flow, purpose, and follow-up.

### 27. Explain `Program.cs` line by line.
- **File & Symbol:** `SPT/dotnet-api/SupportAPI/Program.cs` (top-level statements)
- **Snippet:**
  ```csharp
  var builder = WebApplication.CreateBuilder(args);
  builder.Services.AddCors(o => o.AddPolicy("AllowReactApp", p => p.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod()));
  builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
  builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(...);
  builder.Services.AddSingleton<MongoService>();
  builder.Services.AddScoped<AIService>();
  builder.Services.AddHttpClient<MLService>();
  var app = builder.Build();
  app.UseCors("AllowReactApp"); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); app.Run();
  ```
- **Line Explanation:** Creates `WebApplicationBuilder`, registers CORS for React, EF Core SQL Server, JWT Bearer validation (`ValidateIssuerSigningKey = true`), DI services, ensures DB/Mongo indexes in a startup scope, then configures the middleware pipeline.
- **Input/Output:** Input: `appsettings.json` + HTTP requests; Output: Configured Kestrel server on `http://localhost:5273`.
- **Flow & Why:** Runs at startup so all controllers receive their dependencies and requests pass through CORS $\rightarrow$ AuthN $\rightarrow$ AuthZ $\rightarrow$ Controller.
- **Follow-up:** *What breaks if `UseAuthorization()` is placed before `UseAuthentication()`?* `User` claims wouldn't be populated yet, causing `[Authorize]` to fail with 401.

### 28. Explain how `ChatController` processes a customer message.
- **File & Symbol:** `SPT/dotnet-api/SupportAPI/Controllers/ChatController.cs` → `ChatController.Chat(ChatRequest req)`
- **Snippet:**
  ```csharp
  bool isGreeting = IsCasualGreeting(trimmedMsg);
  if (isGreeting) { category="General"; sentiment="Neutral"; mlPriority="Low"; catConf=1.0; sentConf=1.0; }
  else if ((isOrderId || isShortFollowUp) && !string.IsNullOrWhiteSpace(previousCategory)) { category=previousCategory; ... }
  else { (category, sentiment, mlPriority, catConf, sentConf) = await _mlService.Predict(queryToPredict, previousCategory, previousPriority); }
  string? faqReply = (!isOrderId && !isShortFollowUp) ? _aiService.GetReply(req.Message) : null;
  string finalReply = faqReply ?? await _aiService.GetGroqReply(req.Message, category, sentiment, conversationHistory);
  ```
- **Line Explanation:** Checks empty input $\rightarrow$ detects greeting $\rightarrow$ loads `ChatSession` context $\rightarrow$ runs ML (or inherits context) $\rightarrow$ checks FAQ (unless Order ID/follow-up) or falls back to LLM $\rightarrow$ saves `ChatMessage` $\rightarrow$ returns response JSON.
- **Input/Output:** Input: `{ message, email, sessionId }`; Output: `{ reply, category, sentiment, categoryConf, sentimentConf, priority, ticketCreated: false, isFaq, isGreeting }`.
- **Flow & Why:** Coordinates session memory, ML, and FAQ/LLM in one atomic API call while isolating DB failures.
- **Follow-up:** *Why append `lastUserQuery` when `wordCount <= 3`?* Short queries like `"still waiting"` gain rich context (`"refund not received still waiting"`) before hitting TF-IDF.

### 29. What happens when a customer clicks the Send button in the UI?
- **File & Symbol:** `SPT/Frontend/login-app/src/components/Chatbot.jsx` → `sendCustomMessage()`
- **Snippet:**
  ```jsx
  setMessages(prev => [...prev, userMsg]);
  if (!customText) setInput("");
  setLoading(true);
  if (!sid) { const s = await chatSessionAPI.create(); sid = s.id; setSessionId(sid); }
  chatSessionAPI.appendMessage(sid, { from: "user", text }).catch(() => {});
  const data = await chatAPI.sendMessage(text, user?.email || "guest@portal.com", sid);
  ```
- **Line Explanation:** Optimistically adds the user bubble, clears input, shows typing dots (`loading = true`), creates a session if needed, persists user turn, posts to `/api/chat`, appends bot bubble with badges, and persists bot turn.
- **Input/Output:** Input: `input` state string (or quick-chip string); Output: Updated `messages` array + persisted `ChatSession` in MongoDB.
- **Flow & Why:** Immediate UI update makes chat feel snappy while backend calls run asynchronously.
- **Follow-up:** *Why check `if (!text || loading) return;`?* Prevents empty submissions and double-sends while a request is in flight.

### 30. Explain the complete login process from React to SQL Server.
- **File & Symbol:** `Login.jsx` (`handleSubmit`) $\rightarrow$ `api.js` (`authAPI.login`) $\rightarrow$ `AuthController.cs` (`Login`) $\rightarrow$ `AppDbContext.cs`
- **Snippet:**
  ```csharp
  var hashed = PasswordHasher.Hash(cleanPassword);
  var user = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(
      _context.Users.AsNoTracking(),
      u => u.Email.ToLower() == cleanEmail.ToLower() && u.Password == hashed);
  if (user == null) return Unauthorized(new { message = "Invalid email or password." });
  return Ok(new { message = "Login successful", token = _jwtService.GenerateToken(user), role = user.Role, ... });
  ```
- **Line Explanation:** Form submits email/password $\rightarrow$ `apiFetch` posts JSON to `/api/auth/login` $\rightarrow$ `AuthController` checks Admin shortcut or hashes password and queries `Users` via EF Core $\rightarrow$ returns JWT $\rightarrow$ `Login.jsx` saves token/user in `localStorage` and navigates to `/admin` or `/dashboard`.
- **Input/Output:** Input: `{ email, password }`; Output: `{ token, role, fullName, email, picture }`.
- **Flow & Why:** Keeps passwords hashed on server and returns a stateless JWT for all future API calls.
- **Follow-up:** *What does `Register.jsx` return when creating a new account?* It also returns a JWT immediately (`auto-login`) so the user goes straight to `/dashboard`.

### 31. How does `JwtService` generate and validate tokens?
- **File & Symbol:** `Services/JwtService.cs` (`GenerateToken`) & `Program.cs` (`AddJwtBearer`)
- **Snippet:**
  ```csharp
  var claims = new[] { new Claim(ClaimTypes.Name, user.Email), new Claim(ClaimTypes.Role, user.Role) };
  var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
  var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
  var token = new JwtSecurityToken(claims: claims, expires: DateTime.Now.AddDays(7), signingCredentials: creds);
  ```
- **Line Explanation:** Generation embeds `Name` and `Role` claims, signs with `Jwt:Key` using HMAC-SHA256, and sets 7-day expiry. Validation in `Program.cs` checks `ValidateLifetime` and `ValidateIssuerSigningKey` using the exact same symmetric key.
- **Input/Output:** Input: `User` object; Output: Compact JWT string (`header.payload.signature`).
- **Flow & Why:** Allows stateless authentication across API requests without querying SQL Server on every call.
- **Follow-up:** *What happens if someone modifies `"User"` to `"Admin"` in the payload?* The HMAC-SHA256 signature verification fails in `JwtBearer` middleware and returns `401 Unauthorized`.

### 32. How does `AIService` decide between FAQ and LLM responses?
- **File & Symbol:** `SPT/dotnet-api/SupportAPI/Services/AIService.cs` → `GetReply()` & `GetAIReply()`
- **Snippet:**
  ```csharp
  if (Contains(m, "debited", "deducted", "paise kat gaye", ...)) return "💳 **Diagnosis: Payment Gateway Reconciliation Pending**...";
  // ... 30+ FAQ blocks ...
  return null; // No FAQ match → Groq/Gemini handles it
  ```
- **Line Explanation:** `ChatController` calls `_aiService.GetReply(req.Message)` first (unless it's an Order ID or short follow-up). If a keyword block matches, it returns instantly; if `null`, `GetGroqReply` $\rightarrow$ `GetAIReply` invokes Groq $\rightarrow$ Gemini $\rightarrow$ `GetContextualDiagnosticFallback`.
- **Input/Output:** Input: customer message (+ category, sentiment, history for LLM); Output: formatted response string.
- **Flow & Why:** Cuts cloud API latency and cost on common queries while preserving LLM flexibility for complex inquiries.
- **Follow-up:** *Why does `Contains()` use regex `\b...\b` for keywords $\le 3$ chars?* Prevents short words like `"hi"` or `"otp"` from matching inside longer words like `"shipping"`.

### 33. How does `MLService` communicate with Flask?
- **File & Symbol:** `SPT/dotnet-api/SupportAPI/Services/MLService.cs` → `Predict()`
- **Snippet:**
  ```csharp
  var body = JsonSerializer.Serialize(new { message });
  var response = await _httpClient.PostAsync("http://127.0.0.1:5001/predict", new StringContent(body, Encoding.UTF8, "application/json"));
  var result = JsonSerializer.Deserialize<MLResponse>(await response.Content.ReadAsStringAsync());
  return (result?.Category ?? "General", result?.Sentiment ?? "Neutral", result?.Priority ?? "Medium", result?.CategoryConf ?? 0.5, result?.SentimentConf ?? 0.5);
  ```
- **Line Explanation:** Sends HTTP POST with JSON payload, reads response within 10s timeout, maps `snake_case` JSON properties to `MLResponse`, and falls back to `ExecuteControlledFallback` on any timeout/error.
- **Input/Output:** Input: `message` string (+ optional context); Output: 5-tuple `(category, sentiment, priority, categoryConf, sentimentConf)`.
- **Flow & Why:** Bridges C# backend with Python Scikit-Learn cleanly without crashing if Flask restarts.
- **Follow-up:** *How are `category_confidence` and `sentiment_confidence` mapped in C#?* Using `[JsonPropertyName("category_confidence")]` on `MLResponse`.

### 34. Explain the `/predict` endpoint in `ML_API/app.py`.
- **File & Symbol:** `SPT/ML_API/app.py` → `@app.route("/predict", methods=["POST"])` `predict()`
- **Snippet:**
  ```python
  if msg_low in GREETING_PHRASES or len(msg_low.split()) <= 1:
      return jsonify({"category": "General", "sentiment": "Neutral", "priority": "Low", "category_confidence": 1.0, "sentiment_confidence": 1.0})
  category, cat_conf = predict_with_confidence(category_pipeline, message)
  sentiment, sent_conf = predict_with_confidence(sentiment_pipeline, message)
  category, cat_conf = get_operational_category(message, category, cat_conf)
  # sentiment threshold + urgency + negative signal + positive + short-message guards
  priority = derive_priority(category, sentiment)
  ```
- **Line Explanation:** Checks greeting/1-word bypass $\rightarrow$ runs both TF-IDF+LogReg models $\rightarrow$ applies regex domain guardrails (`get_operational_category`) $\rightarrow$ applies sentiment safety rules $\rightarrow$ derives priority.
- **Input/Output:** Input: `{"message": "..."}`; Output: JSON with `category`, `sentiment`, `priority`, `category_confidence`, `sentiment_confidence`.
- **Flow & Why:** Ensures both ML generalization and deterministic domain safety before returning predictions to `.NET`.
- **Follow-up:** *What status code does `/predict` return if `"message"` is missing?* `400 Bad Request`.

### 35. How does the application identify a customer's sentiment?
- **File & Symbol:** `SPT/ML_API/app.py` (`sentiment_pipeline` + Steps 4–8 of `predict()`)
- **Snippet:**
  ```python
  if sent_conf < SENTIMENT_CONFIDENCE_THRESHOLD: sentiment = "Neutral"
  if any(phrase in msg_low for phrase in URGENCY_PHRASES): sentiment = "Negative"; sent_conf = 0.90
  if any(neg in msg_low for neg in NEGATIVE_SIGNAL_WORDS) and len(msg_low.split()) > 4: sentiment = "Negative"; sent_conf = 0.80
  if sentiment == "Negative" and word_count <= 4 and not has_negative_signal and not has_urgency: sentiment = "Neutral"; sent_conf = 1.0
  ```
- **Line Explanation:** TF-IDF + Balanced Logistic Regression outputs probabilities for `Negative`/`Neutral`/`Positive`; low-confidence (`< 0.50`) becomes `Neutral`; urgency or negative signals escalate to `Negative`; short neutral queries ($\le 4$ words) are protected from false `Negative`.
- **Input/Output:** Input: customer message; Output: `Positive | Neutral | Negative` + confidence.
- **Flow & Why:** Prevents polite or short informational queries (`"track order"`) from falsely triggering `High` priority alerts.
- **Follow-up:** *Which datasets trained `sentiment_model.pkl`?* Amazon reviews, Twitter train/val, priority-mapped tickets, and synthetic Hinglish/English examples (`24,328` rows).

### 36. How is ticket priority calculated?
- **File & Symbol:** `ML_API/app.py` (`PRIORITY_MAP` / `derive_priority`) & `ChatController.cs` (`GetSmartPriority`)
- **Snippet:**
  ```python
  PRIORITY_MAP = {
      ("Billing", "Negative"): "High", ("Account", "Negative"): "High",
      ("Shipping", "Negative"): "High", ("Returns", "Negative"): "High", ("Technical", "Negative"): "High",
      ("Billing", "Neutral"): "Medium", ("Promo", "Negative"): "Medium", ("Product", "Negative"): "Low", ...
  }
  ```
- **Line Explanation:** Combines `(category, sentiment)` into `High`/`Medium`/`Low` (or `Critical` in `ChatController.GetSmartPriority` / `MLService` fallback when Flask is unavailable).
- **Input/Output:** Input: `(category, sentiment)`; Output: Priority string.
- **Flow & Why:** Ensures financial/security distress escalates faster than positive/product enquiries.
- **Follow-up:** *Can an admin override priority later?* Yes, via `PATCH /api/ticket/{id}/priority`.

### 37. How does `MongoService` save chat messages?
- **File & Symbol:** `Services/MongoService.cs` → `SaveChat()` & `AppendMessage()`
- **Snippet:**
  ```csharp
  public async Task SaveChat(ChatMessage chat) => await _chats.InsertOneAsync(chat);
  public async Task AppendMessage(string sessionId, SessionMessage message, string? newTitle = null)
  {
      var updateDef = Builders<ChatSession>.Update.Push(s => s.Messages, message).Set(s => s.UpdatedAt, DateTime.UtcNow);
      if (!string.IsNullOrWhiteSpace(newTitle)) updateDef = updateDef.Set(s => s.Title, newTitle);
      await _sessions.UpdateOneAsync(Builders<ChatSession>.Filter.Eq(s => s.Id, sessionId), updateDef);
  }
  ```
- **Line Explanation:** `SaveChat` inserts an audit document into `Chats`; `AppendMessage` atomically `$push`es a `SessionMessage` into `ChatSessions.Messages` and updates `UpdatedAt` (and `Title` on first user message).
- **Input/Output:** Input: `ChatMessage` or `(sessionId, SessionMessage, newTitle)`; Output: Persisted MongoDB document.
- **Flow & Why:** Keeps multi-turn threads in one fast-to-load document while preserving flat logs in `Chats`.
- **Follow-up:** *Which indexes speed up reading `ChatSessions` and `Chats`?* `idx_sessions_email_updated` and `idx_chats_email_created`.

### 38. How is duplicate ticket creation prevented?
- **File & Symbol:** `TicketController.cs` (`CreateTicket`) & `MongoService.cs` (`FindRecentDuplicateTicket`)
- **Snippet:**
  ```csharp
  var threshold = DateTime.UtcNow.AddSeconds(-15);
  return await _tickets.Find(t => t.UserEmail == email && t.Message == message && t.CreatedAt >= threshold && t.Status == "Open").FirstOrDefaultAsync();
  ```
- **Line Explanation:** Before inserting a new ticket, queries MongoDB for an existing `"Open"` ticket with the exact same `UserEmail` and `Message` created within the last 15 seconds; if found, returns the existing `ticketId` with `isDuplicate = true`.
- **Input/Output:** Input: `(UserEmail, Message)`; Output: Existing `Ticket?` or `null`.
- **Flow & Why:** Stops double-click / retry spamming without blocking separate customers reporting the same bug.
- **Follow-up:** *What discrepancy exists between `README.md` and code here?* `README.md` claims 30 minutes, whereas the code uses `15` seconds.

### 39. How does `ChatSessionController` maintain conversation history?
- **File & Symbol:** `Controllers/ChatSessionController.cs` → `GetSessions()`, `CreateSession()`, `GetSession()`, `AppendMessage()`, `DeleteSession()`
- **Snippet:**
  ```csharp
  var result = sessions.Select(s => new { id = s.Id, title = s.Title, createdAt = s.CreatedAt, updatedAt = s.UpdatedAt,
      lastCategory = s.Messages.LastOrDefault(m => m.From == "bot")?.Category, messageCount = s.Messages.Count });
  ```
- **Line Explanation:** Lists lightweight session metadata for `ChatSidebar.jsx`, retrieves full `Messages` on click (`GetSession`), verifies ownership (`CanAccess`), and deletes sessions.
- **Input/Output:** Input: JWT user claims + session ID; Output: Session list or full `ChatSession` object.
- **Flow & Why:** Enables ChatGPT-like sidebar navigation and feeds `ChatController` with prior turns.
- **Follow-up:** *What happens if a user deletes the currently open session?* `ChatSidebar.jsx` removes it from state and triggers `onNewChat()`.

### 40. How does `AdminDashboard` retrieve analytics?
- **File & Symbol:** `AdminDashboard.jsx` (`stats`) & `TicketController.cs` (`GetAnalytics`)
- **Snippet:**
  ```jsx
  const stats = {
    total:    tickets.length,
    open:     tickets.filter(t => t.status === "Open").length,
    resolved: tickets.filter(t => t.status === "Resolved").length,
    high:     tickets.filter(t => t.priority === "High").length,
  };
  ```
- **Line Explanation:** Currently, `AdminDashboard.jsx` fetches `GET /api/ticket` and computes those 4 KPI counts client-side. Meanwhile, `TicketController.GetAnalytics` (`GET /api/ticket/analytics`) computes full server-side `byCategory`, 7-day `trend`, and `avgResolutionHours` (ready for future chart UI).
- **Input/Output:** Input: Tickets list from MongoDB; Output: KPI stats object.
- **Flow & Why:** Honest reporting—don't claim `AdminDashboard` renders charts from `/analytics` or `/metrics` since it only uses `GET /api/ticket` right now.
- **Follow-up:** *How does `TicketController.GetAnalytics` compute `avgResolutionHours`?* Averages `(ResolvedAt - CreatedAt).TotalHours` on Resolved/Closed tickets.

### 41. How does `EmailService` send ticket notifications?
- **File & Symbol:** `Services/EmailService.cs` → `SendEmailAsync()`, `SendTicketCreatedEmailAsync()`, `SendTicketStatusUpdateEmailAsync()`
- **Snippet:**
  ```csharp
  using var client = new SmtpClient(host, port) { Credentials = new NetworkCredential(senderEmail, cleanPassword), EnableSsl = enableSsl, Timeout = 15000 };
  using var message = new MailMessage { From = new MailAddress(senderEmail, senderName), Subject = subject, Body = htmlBody, IsBodyHtml = true };
  message.To.Add(toEmail);
  await client.SendMailAsync(message);
  ```
- **Line Explanation:** Validates that `Smtp:AppPassword` is set (not `"YOUR_..."`), strips spaces from the 16-char Gmail App Password, opens an SSL SMTP connection on `smtp.gmail.com:587`, and sends branded HTML emails.
- **Input/Output:** Input: recipient email, ticket ID, subject/status/reply; Output: `bool` success flag.
- **Flow & Why:** Keeps customers informed on escalation and resolution via `Task.Run` in `TicketController`.
- **Follow-up:** *Does a missing SMTP password crash ticket creation?* No—it logs a warning and returns `false`.

### 42. How are API exceptions handled across backend and frontend?
- **File & Symbol:** `AuthController.cs`, `ChatController.cs`, `MLService.cs`, `api.js`
- **Snippet:**
  ```javascript
  if (!response.ok) {
    if (response.status === 401) { localStorage.removeItem("token"); localStorage.removeItem("user"); window.location.href = "/"; }
    throw new Error(errMsg);
  }
  ```
- **Line Explanation:** Controllers validate inputs (`400 BadRequest`), return `401`/`403`/`404`, and wrap DB calls in `try/catch` (`500`). `ChatController` swallows `SaveChat` exceptions so chat replies survive DB hiccups. `api.js` catches network errors and auto-redirects on `401`.
- **Input/Output:** Input: HTTP error or exception; Output: User-friendly error message or graceful fallback.
- **Flow & Why:** Prevents stack-trace crashes and keeps UI responsive.
- **Follow-up:** *What happens if Flask returns HTTP 500 during chat?* `MLService` executes `ExecuteControlledFallback` instead of throwing 500 to React.

### 43. How does the React application protect administrator routes?
- **File & Symbol:** `App.js` & `components/AdminRoute.jsx`
- **Snippet:**
  ```jsx
  function AdminRoute({ children }) {
    if (!isAuthenticated()) return <Navigate to="/" replace />;
    const user = getUser();
    if (user?.role !== "Admin") return <Navigate to="/dashboard" replace />;
    return children;
  }
  ```
- **Line Explanation:** Checks if a JWT exists in `localStorage` and whether `user.role === "Admin"`; redirects unauthenticated users to `/` and regular users to `/dashboard`.
- **Input/Output:** Input: `localStorage` token + user JSON; Output: `<AdminDashboard />` or `<Navigate />`.
- **Flow & Why:** Prevents accidental UI navigation to admin panels, though backend `[Authorize(Roles="Admin")]` is still needed for API-level enforcement.
- **Follow-up:** *How are customer routes protected?* Via `ProtectedRoute.jsx`, which checks `isAuthenticated()`.

### 44. What happens if the Python service becomes unavailable?
- **File & Symbol:** `Services/MLService.cs` → `ExecuteControlledFallback()`
- **Snippet:**
  ```csharp
  if (!string.IsNullOrWhiteSpace(contextCategory) && !contextCategory.Equals("General", StringComparison.OrdinalIgnoreCase))
      return (contextCategory, "Neutral", !string.IsNullOrWhiteSpace(contextPriority) ? contextPriority : "Medium", 0.70, 0.65);
  ```
- **Line Explanation:** On timeout (10s) or socket error, `MLService` preserves active session category or uses negative/domain keywords (`payment`, `refund`, `return`, `order`, `login`, `crash`, `promo`, `spec`) to return valid predictions.
- **Input/Output:** Input: `message` + session context; Output: Heuristic 5-tuple.
- **Flow & Why:** Ensures high availability of `/api/chat` even if Python crashes.
- **Follow-up:** *What happens to `AIService` if Python is down?* `AIService` lives inside `.NET`, so FAQs and Groq/Gemini continue working normally.

### 45. What happens if Gemini and Groq both fail?
- **File & Symbol:** `Services/AIService.cs` → `GetContextualDiagnosticFallback()`
- **Snippet:**
  ```csharp
  return category switch {
      "Shipping" => isNegative ? "📦 **Diagnosis: Shipment Delay / Delivery Escalation**..." : "🚚 **Diagnosis: Shipment Tracking...**",
      "Billing"  => isNegative ? "💳 **Diagnosis: Payment Failure / Deducted Funds Reversal**..." : "🧾 **Diagnosis: Billing & Invoice...**",
      ...
  };
  ```
- **Line Explanation:** After Groq models and Gemini models fail or lack API keys, `GetAIReply()` returns tailored SLA/checklist guidance matching the predicted `category` and `sentiment`.
- **Input/Output:** Input: `(message, category, sentiment)`; Output: Helpful Markdown reply string.
- **Flow & Why:** Zero downtime—never shows a blank error bubble when external LLM quotas run out.
- **Follow-up:** *Can this fallback answer open-ended non-support questions?* It falls back to a polite general customer-support prompt asking for an Order ID or details.

### 46. How does the system maintain multi-turn conversation context?
- **File & Symbol:** `ChatController.cs` (lines 71–165) & `AIService.cs` (`conversationHistory`)
- **Snippet:**
  ```csharp
  var priorMessages = session.Messages.Where(...).TakeLast(6);
  foreach (var m in priorMessages) conversationHistory.Add((m.From, m.Text));
  ```
- **Line Explanation:** Loads `ChatSession` from MongoDB, extracts the last non-`General` bot classification (`previousCategory`, `previousPriority`), extracts the last 6 messages as `(role, content)` tuples, inherits category/priority on Order IDs or short follow-ups, and passes `conversationHistory` to Groq/Gemini.
- **Input/Output:** Input: `SessionId` + new message; Output: Context-aware category/priority + history-aware LLM reply.
- **Flow & Why:** Mirrors real support chats where customers state their problem in turn 1 and send an Order ID in turn 2.
- **Follow-up:** *Why `.TakeLast(6)` instead of the entire session?* Bounds token usage and keeps the LLM focused on recent turns.

---

## Section D: Machine Learning and NLP (18 Q&As with Formulas & Worked Examples)

### 47. Differentiate AI, Machine Learning, and Deep Learning in AI-CARE.
- **Simple Meaning:** AI is the umbrella (rule + ML + LLM); ML learns from data (`LogisticRegression`); Deep Learning uses multi-layer neural nets (cloud Transformers like Groq/Gemini).
- **How We Use It:** Local ML handles fast classification (`app.py`), rules enforce guardrails/FAQs, and cloud DL (LLMs) generates conversational prose.
- **Follow-up:** *Why not run Deep Learning locally?* CPU-only deployment would be too slow without GPU.

### 48. Why is our ML task Supervised Learning?
- **Simple Meaning:** Every training example has a ground-truth label (`Category` or `Sentiment`) for the algorithm to learn from.
- **How We Use It:** `category_pipeline` learns from `(text, category)` pairs across 8 classes; `sentiment_pipeline` learns from `(text, sentiment)` pairs across 3 classes.
- **Follow-up:** *What would Unsupervised Learning look like here?* Clustering unlabeled tickets (e.g., K-Means or LDA topic modeling).

### 49. Explain Text Preprocessing (`clean_text`) in `ML_API/app.py`.
- **Simple Meaning:** Standardizes messy user typing before extracting features.
- **How We Use It:** `clean_text()` lowercases text, strips `http/www` URLs and `@mentions`, removes punctuation via `re.sub(r"[^\w\s]", " ", text, flags=re.UNICODE)` (preserving Unicode scripts like Hindi), and collapses whitespace.
- **Follow-up:** *Why didn't we remove all digits?* Digits can appear in `"500 error"`, `"404"`, `"2fa"`, or `"5g"`.

### 50. What is Tokenization and N-grams (`ngram_range=(1, 3)`)?
- **Simple Meaning:** Tokenization splits text into words; n-grams group 1, 2, or 3 consecutive words into features.
- **How We Use It:** `TfidfVectorizer(analyzer="word", ngram_range=(1, 3))` turns `"payment not working"` into unigrams (`payment`, `not`, `working`), bigrams (`payment not`, `not working`), and trigram (`payment not working`).
- **Follow-up:** *Why does `not working` help more than `working`?* Alone, `"working"` is ambiguous; the bigram captures failure.

### 51. Explain TF-IDF with formula, symbols, and a numerical example.
- **Formula:**
  $$\text{TF}_{\text{sub}}(t,d) = 1 + \ln(f_{t,d})\ (f_{t,d}>0), \quad \text{IDF}(t,D) = \ln\left(\frac{1+|D|}{1+\text{df}(t)}\right)+1, \quad w_{t,d} = \text{TF}_{\text{sub}} \times \text{IDF}$$
- **Symbols:** $f_{t,d}$ = count of term $t$ in message $d$; $|D|$ = corpus size; $\text{df}(t)$ = docs containing $t$.
- **Numerical Example:** If $|D|=100$, `"upi"` appears in $\text{df}=4$ docs and twice in $d$: $\text{TF}_{\text{sub}} = 1+\ln(2)=1.693$; $\text{IDF}=\ln(101/5)+1=4.006$; weight $=6.78$.
- **How We Use It:** `TfidfVectorizer(max_features=40000, ngram_range=(1, 3), sublinear_tf=True, min_df=1)`.
- **Follow-up:** *Why does Scikit-Learn L2-normalize TF-IDF vectors?* So long paragraphs don't automatically have larger vector magnitudes than short messages.

### 52. Explain Logistic Regression and Softmax with formula & numerical example.
- **Formula:**
  $$P(Y=k \mid \mathbf{x}) = \frac{e^{\mathbf{w}_k^T \mathbf{x} + b_k}}{\sum_{j=1}^K e^{\mathbf{w}_j^T \mathbf{x} + b_j}}$$
- **Symbols:** $\mathbf{x} \in \mathbb{R}^{40000}$ = TF-IDF vector; $\mathbf{w}_k, b_k$ = weights/bias for class $k$; $K=8$ (Category) or $3$ (Sentiment).
- **Numerical Example:** Logits $[2.0, 0.5, -0.5] \rightarrow e^z = [7.389, 1.649, 0.607]$, sum $=9.645 \rightarrow$ probabilities $[0.766, 0.171, 0.063]$.
- **How We Use It:** `LogisticRegression(max_iter=2000, C=5.0, solver="lbfgs", class_weight="balanced")`.
- **Follow-up:** *What is Cross-Entropy Loss?* $\mathcal{L} = -\frac{1}{N}\sum_{i,k} y_{i,k}\log P(Y_i=k|\mathbf{x}_i)$, which heavily penalizes confident wrong predictions.

### 53. How do `predict_proba`, `argmax`, and confidence scores work?
- **Simple Meaning:** `predict_proba` returns probabilities for all classes; `argmax` picks the highest probability class.
- **How We Use It:** In `predict_with_confidence()` (`app.py` line 774), `proba = pipeline.predict_proba([cleaned])[0]`, `best_idx = int(np.argmax(proba))`, returning `(classes_[best_idx], round(proba[best_idx], 4))`.
- **Follow-up:** *Where are confidence scores used operationally?* In `get_operational_category` (`>= 0.60`, `0.50–0.60`, `< 0.50`) and `SENTIMENT_CONFIDENCE_THRESHOLD` (`0.50`), plus shown as badges in `Chatbot.jsx`.

### 54. Explain L2 Regularization and why `C=5.0` is used.
- **Formula:** $\min \mathcal{L}_{\text{CE}} + \frac{1}{2C}\sum_k \|\mathbf{w}_k\|_2^2$.
- **Simple Meaning:** Penalizes huge weights to prevent overfitting; `C = 1/\lambda` controls how tightly the model fits training words.
- **How We Use It:** `C=5.0` ($\lambda = 0.2$) gave stronger discrimination on sparse n-grams than default `C=1.0`.
- **Follow-up:** *What happens as `C` approaches `0`?* Severe underfitting (weights shrink toward zero).

### 55. What is Class Imbalance and how does AI-CARE handle it?
- **Simple Meaning:** Some categories (like `Technical`, 5,000+ rows) appear far more often than others (`Promo`, `Shipping`), biasing standard models toward majority classes.
- **How We Use It:** Two mechanisms in `app.py`: (1) `class_weight="balanced"` ($w_k = \frac{N}{K \cdot N_k}$) in `LogisticRegression`, and (2) train-only oversampling of `["Shipping", "Promo", "General"]` inside `train_model()`.
- **Follow-up:** *How did you balance Twitter data in `load_sentiment_data()`?* Downsampled each sentiment class to `min(4000, min_class_count)`.

### 56. What is Data Leakage and how did Phase 2.3.3 eliminate it?
- **Simple Meaning:** Leakage happens when test examples (or duplicates of them) accidentally appear in the training set, inflating test scores falsely.
- **How We Use It:** `load_category_data()` normalizes text (`norm_key`), removes `745` duplicates (`13,984` $\rightarrow$ `13,239`), resolves `5` label conflicts, and performs stratified 85/15 splitting **before** any oversampling (`0.00%` cross-split leakage).
- **Follow-up:** *What was the leakage rate before the fix?* `6.67%` (`140` synthetic duplicates in the `2,098` test split).

### 57. Why use Stratified Train-Test Split?
- **Simple Meaning:** Ensures the 85% train and 15% test sets preserve the exact same percentage of every class.
- **How We Use It:** `train_test_split(..., test_size=0.15, random_state=42, stratify=labels)`.
- **Follow-up:** *What could happen on `General` or `Promo` without `stratify`?* A random split could leave almost zero minority samples in test.

### 58. Explain Confusion Matrix with a real snippet from AI-CARE.
- **Simple Meaning:** A table where rows are true labels, columns are predicted labels, and the diagonal holds correct predictions (`Trace`).
- **How We Use It:** On Sentiment ($N=3,650$), `[[1167, 178, 165], [139, 570, 82], [208, 137, 1004]]`: diagonal sum $= 1167 + 570 + 1004 = 2741$, so Accuracy $= 2741/3650 = 75.10\%$.
- **Follow-up:** *What do off-diagonal cells tell us?* Specific confusion pairs—e.g., on the Independent Benchmark, 10 `Billing` queries fell back into `General`.

### 59. Explain Precision, Recall, and F1-Score with formula & example.
- **Formulas:** $P = \frac{TP}{TP+FP}$, $R = \frac{TP}{TP+FN}$, $F1 = \frac{2PR}{P+R}$.
- **Numerical Example (Independent Benchmark `Billing`):** $TP=9, FP=1, FN=11 \rightarrow P = 9/10 = 0.9000$, $R = 9/20 = 0.4500$, $F1 = \frac{2(0.90)(0.45)}{1.35} = 0.6000$.
- **How We Use It:** Computed per class in `canonical_evaluator.py`.
- **Follow-up:** *Why is Billing Precision 90% while Recall is 45%?* Our regex rules rarely mislabel another class as Billing (high precision), while unusual billing phrasings fell back to `General` (lower recall).

### 60. Explain Macro-F1, Weighted-F1, and Micro-F1 with formulas.
- **Formulas:** $\text{Macro-F1} = \frac{1}{K}\sum F1_i$; $\text{Weighted-F1} = \sum \frac{S_i}{N} F1_i$; $\text{Micro-F1} = \frac{\sum TP_i}{N} = \text{Accuracy}$.
- **Example (`Independent Benchmark`):** Macro-F1 = unweighted mean of all 8 class F1s $= 0.6322$. Since all 8 classes have equal support ($20$ each), Weighted-F1 also equals $0.6322$, while Micro-F1 = Accuracy = $98/160 = 0.6125$.
- **Follow-up:** *Why did Clean Held-Out Raw ML have Weighted-F1 `0.5624` but Macro-F1 `0.4469`?* Because large classes (`Technical`, `Account`) scored high while tiny classes (`General` support 2) pulled down the unweighted Macro mean.

### 61. Why is Accuracy alone misleading for imbalanced datasets?
- **Simple Meaning:** Predicting the majority class always gives decent overall accuracy while completely failing on rare classes.
- **How We Use It:** In `Clean Held-Out`, `Technical` has `769` samples and `Promo` has `4`, so we report Macro-F1 alongside Accuracy and Per-Class F1s.
- **Follow-up:** *Which benchmark is balanced?* Both `independent_benchmark.json` (20/class) and `provisional_benchmark.json` (10/class).

### 62. How does `category_model.pkl` enrich `customer_support_tickets.csv`?
- **Simple Meaning:** Raw ticket descriptions contain placeholders like `{product_purchased}`.
- **How We Use It:** Lines 623–628 in `app.py` replace `{product_purchased}` with the actual `Product Purchased` column and prepend `Ticket Subject` before cleaning.
- **Follow-up:** *How is `CATEGORY_MAP` used?* Unifies 20+ raw CSV labels (like `Hardware`, `Network`, `Refund request`, `Finance`) into our 8 canonical classes.

### 63. What happens in `build_pipeline()` when `min_df=1` is set?
- **Simple Meaning:** Even a phrase appearing in just 1 training document enters the vocabulary (up to 40,000 features).
- **How We Use It:** Ensures our 246 unique synthetic domain phrases aren't discarded before Logistic Regression can weight them.
- **Follow-up:** *What happens if `min_df=5` were used instead?* Many rare synthetic e-commerce phrases would be dropped.

### 64. Why use `joblib.dump` / `joblib.load` instead of Python's `pickle`?
- **Simple Meaning:** `joblib` serializes large NumPy arrays inside Scikit-Learn models much faster and more efficiently than standard `pickle`.
- **How We Use It:** Saves `category_model.pkl` (~4.28 MB) and `sentiment_model.pkl` (~2.55 MB) for instant startup loading.
- **Follow-up:** *Are `.pkl` files tied to Python/Scikit-Learn versions?* Yes, upgrading `scikit-learn` major versions requires calling `POST /retrain`.

---

## Section E: Hybrid Classification & Ticket Escalation (25 Scenarios & Q&As)

### Core Hybrid Rules (Quick Reference)
1. **Greeting / 1-Word Bypass (`app.py` / `ChatController.cs`)**: `General`, `Neutral`, `Low` (`1.0`).
2. **Context Inheritance (`ChatController.cs`)**: Order IDs (`OD-...` or 5–14 digits) or short follow-ups ($\le 4$ words / `"what next"`) inherit `previousCategory` & `previousPriority`.
3. **`get_operational_category(msg, raw_cat, conf)`**:
   - `conf >= 0.60`: Keep `raw_cat`, unless `raw_cat == "Technical"` and a non-Technical regex matches $\rightarrow$ override (`0.88`).
   - `0.50 <= conf < 0.60`: Keep if `raw_cat` matched regex; override `Technical`/`General` with domain regex (`0.87`); else first regex (`0.85`) or `raw_cat`.
   - `conf < 0.50`: First regex match (`0.85`), else safe `"General"`.
4. **Sentiment Guards**: `< 0.50` $\rightarrow$ `Neutral`; `URGENCY_PHRASES` $\rightarrow$ `Negative (0.90)`; `NEGATIVE_SIGNAL_WORDS` (>4 words) $\rightarrow$ `Negative (0.80)`; `POSITIVE_PHRASES` $\rightarrow$ `Positive (0.88)`; $\le 4$ words without negative/urgency $\rightarrow$ `Neutral (1.0)`.
5. **Priority**: `(Category, Sentiment)` via `PRIORITY_MAP` (`High`/`Medium`/`Low`); `GetSmartPriority` in .NET fallback adds `Critical`.

### Core 5 Scenarios

**65. Scenario 1: `"My payment was deducted twice."`**
- **Flow:** Not a greeting $\rightarrow$ `/predict` runs TF-IDF + LogReg $\rightarrow$ `REFINED_CATEGORY_PATTERNS["Billing"]` matches `\b(?:charged?|deducted?|debited?)\s+(?:twice|double)\b` $\rightarrow$ Category = **`Billing`**. `"deducted"` is in `NEGATIVE_SIGNAL_WORDS` (5 words > 4) $\rightarrow$ Sentiment = **`Negative`**. `derive_priority("Billing", "Negative")` = **`High`** (`Critical` in fallback). `AIService.GetReply()` matches `"deducted"` $\rightarrow$ returns instant **Payment Gateway Reconciliation Pending** SLA (2h settle / 24–48h auto-reversal) without calling Groq!

**66. Scenario 2: `"Where is my order?"`**
- **Flow:** Not a greeting $\rightarrow$ `/predict` matches `Shipping` regex `\bwhere\s+is\s+my\s+(?:order|package|parcel|shipment)\b` $\rightarrow$ Category = **`Shipping`**. Word count = 4, no negative/urgency word $\rightarrow$ Step 8 short-message anti-Negative guard ensures Sentiment = **`Neutral`**. Priority = **`Medium`**. `AIService.GetReply()` matches `"where is my order"` $\rightarrow$ returns instant **Live Logistics & Milestone Status** FAQ reply.

**67. Scenario 3: `"I am very frustrated. My account is blocked."`**
- **Flow:** Not a greeting $\rightarrow$ `/predict` matches `Account` / negative signals (`"frustrated"`, `"blocked"`, >4 words) $\rightarrow$ Category = **`Account`**, Sentiment = **`Negative`**, Priority = **`High`**. No exact FAQ keyword block matches `"account is blocked"` (unless `"human"`/`"escalate"` is said) $\rightarrow$ `AIService.GetGroqReply()` sends context (`Category=Account, Sentiment=Negative`) to Groq/Gemini (or `GetContextualDiagnosticFallback` `Account` message). User can click **"No, escalate to human agent"** $\rightarrow$ `POST /api/ticket` saves an Open High-priority ticket in MongoDB and emails confirmation.

**68. Scenario 4: `"What next?"` (after a Returns inquiry in the same session)**
- **Flow:** `ChatController` fetches `ChatSession` from MongoDB, finds `previousCategory = "Returns"`, `previousPriority = "Medium"` (or `"High"`), and sees `isFollowUpPhrase == true` (`wordCount <= 4`). It **skips** Flask `/predict`, inherits **`Returns`** and `previousPriority`, skips FAQ (`!isShortFollowUp`), and passes the last 6 messages (`conversationHistory`) to Groq/Gemini so the LLM explains the exact next steps for the return.

**69. Scenario 5: Customer clicks escalate twice quickly on the same message.**
- **Flow:** First `POST /api/ticket` inserts the `Ticket` into MongoDB (`Status = "Open"`) and fires `EmailService`. Second `POST /api/ticket` within 15 seconds hits `MongoService.FindRecentDuplicateTicket`, finds the matching open ticket for that `UserEmail` + `Message`, and returns `{ isDuplicate: true, ticketId }` without creating a second ticket or sending a second email.

### 20 Additional Real-World Scenarios

70. **Scenario 6: `"Hi"` or `"Hello"`** $\rightarrow$ Caught by `IsCasualGreeting` in `ChatController` (`General` / `Neutral` / `Low`, `isGreeting: true`). `AIService.GetReply` returns welcome message; satisfaction feedback buttons are hidden.
71. **Scenario 7: `"OD-492019"` (following a Billing refund question)** $\rightarrow$ `isOrderId == true` in `ChatController`. Inherits `Billing`, skips FAQ, sends `conversationHistory` to Groq/Gemini with instructions to acknowledge `OD-492019` and state refund timelines.
72. **Scenario 8: `"9823412098"` (10 digits alone after a Shipping question)** $\rightarrow$ Matches `^\d{5,14}$` in `ChatController`. Inherits `Shipping`, skips FAQ, LLM acknowledges tracking/order ID.
73. **Scenario 9: `"Paise kat gaye lekin order confirm nahi hua"` (Hinglish)** $\rightarrow$ Flask matches Billing Hinglish regex `\bpaise\s+(?:kat|cut)\s+gaye\b` $\rightarrow$ **`Billing`**, **`Negative`**, **`High`**. `AIService.GetReply` explicitly checks `"paise kat gaye"` and returns the UPI/Bank Debit FAQ!
74. **Scenario 10: `"Tracking shows delivered but I never received it"`** $\rightarrow$ Matches `Shipping` regex (`shows delivered`, `never received`), `"never"`/`"didnt receive"` (>4 words) $\rightarrow$ **`Negative`**, **`High`**. `AIService.GetReply` returns the **Delivered but Not Received (DNR)** 24h/48h investigation checklist.
75. **Scenario 11: `"Can you email me the GST tax invoice?"`** $\rightarrow$ Matches `Billing` regex (`(?:tax|gst)\s+invoices?`), no negative signal $\rightarrow$ **`Neutral`**, **`Medium`**. `AIService.GetReply` matches `"gst"`/`"invoice"` and explains `Dashboard → My Orders → Download Invoice`.
76. **Scenario 12: `"Coupon code SAVE20 is not applying at checkout"`** $\rightarrow$ Matches `Promo` regex (`coupons?`), `"not"`/negative context or neutral $\rightarrow$ **`Promo`**, Priority **`Medium`** (if Negative) or **`Low`** (if Neutral). No static FAQ match $\rightarrow$ Groq/Gemini (or fallback) responds.
77. **Scenario 13: `"I want to return this defective Bluetooth speaker"`** $\rightarrow$ Matches `Returns` regex (`returns?`, `defective`), `"defective"` (>4 words or ML negative) $\rightarrow$ **`Returns`**, **`Negative`**, **`High`**. Handled by FAQ/LLM depending on keyword match.
78. **Scenario 14: `"My app keeps crashing with 500 internal server error"`** $\rightarrow$ Matches `Technical` regex (`crashed`, `500 internal server`), `"error"` (>4 words) $\rightarrow$ **`Technical`**, **`Negative`**, **`High`**. LLM or `GetContextualDiagnosticFallback("Technical")` provides cache/VPN/session troubleshooting.
79. **Scenario 15: `"Is this laptop compatible with Windows 11?"`** $\rightarrow$ Matches `Product` regex (`compatible with`), no negative signal $\rightarrow$ **`Product`**, **`Neutral`**, **`Low`**. Handled by LLM.
80. **Scenario 16: `"Thank you so much for the fast refund!"`** $\rightarrow$ `POSITIVE_PHRASES` (`"thank you"`) overrides sentiment to **`Positive` (`0.88`)**. Priority = **`Low`**.
81. **Scenario 17: `"I need my refund urgently ASAP!"`** $\rightarrow$ `URGENCY_PHRASES` (`"urgently"`, `"asap"`) forces Sentiment = **`Negative` (`0.90`)**, `Billing` $\rightarrow$ **`High`** priority.
82. **Scenario 18: `"What are your business hours?"`** $\rightarrow$ Matches `General` regex (`\bbusiness\s+hours\b`), no negative signal $\rightarrow$ **`General`**, **`Neutral`**, **`Low`**.
83. **Scenario 19: `"qwerty asdf zxcv random words"` (gibberish/ambiguous)** $\rightarrow$ ML confidence $< 0.50$, no regex match $\rightarrow$ `get_operational_category` safely routes to **`General`**, Sentiment $\rightarrow$ **`Neutral`**, Priority = **`Low`**.
84. **Scenario 20: `"I want to speak to a human supervisor right now"`** $\rightarrow$ `URGENCY_PHRASES` (`"right now"`) $\rightarrow$ **`Negative`**; `AIService.GetReply` matches `"human"`/`"supervisor"` and immediately outputs human agent wait-time & availability info.
85. **Scenario 21: `"Why was I charged twice for order OD-11223?"` (contains both Billing and Order ID)** $\rightarrow$ `ChatController` sees length $\ge 30$ chars and non-short query, so it runs `MLService.Predict` (`Billing` / `Negative` / `High`) and `AIService.GetReply` (`"charged twice"` / `"debited"` check or LLM).
86. **Scenario 22: `"Two-factor OTP not received on login"`** $\rightarrow$ Matches `Account` regex (`\blogin\b`, `\botp\b`, `\btwo[\s-]factor\b`), `"not received"` $\rightarrow$ **`Account`**, **`Negative`**, **`High`**.
87. **Scenario 23: `"Please cancel my order before dispatch"`** $\rightarrow$ Matches `Returns` regex (`\bcancel(?:\s+my)?\s+orders?\b`), neutral request $\rightarrow$ **`Returns`**, **`Neutral`**, **`Medium`**.
88. **Scenario 24: `"The product crashed while I was trying to pay via UPI"` (mixed Technical + Billing)** $\rightarrow$ If ML says `Technical` ($\ge 0.60$), `get_operational_category` sees `Billing` (`\bupi\b`) in `non_tech` and overrides `Technical` $\rightarrow$ **`Billing` (`0.88`)**, prioritizing financial safety.
89. **Scenario 25: Flask ML API (`:5001`) is turned off when user sends `"My parcel is delayed"`** $\rightarrow$ `MLService` times out/catches error, runs `ExecuteControlledFallback`: matches `"parcel"` $\rightarrow$ **`Shipping`**, `"delayed"` not in .NET fallback `isNegative` list (or if `"broken"`/`"stuck"` used $\rightarrow$ `Negative`), returns **`Shipping / Neutral / Medium`** smoothly.

---

## Section F: Backend and C#/.NET Questions (16 Q&As)

90. **What is ASP.NET Core 10 and why use Web API?**  
    *Simple Meaning:* Microsoft's cross-platform, high-performance framework for building RESTful JSON APIs. *How We Use It:* Powers `SupportAPI` (`net10.0` in `SupportAPI.csproj`) on port `5273` with built-in DI, EF Core, JWT Bearer auth, and OpenAPI. *Follow-up:* Where is OpenAPI mapped? `if (app.Environment.IsDevelopment()) app.MapOpenApi();` in `Program.cs`.

91. **Difference between `Controller` and `ControllerBase`?**  
    *Simple Meaning:* `Controller` adds Razor HTML view support; `ControllerBase` is lightweight for JSON APIs. *How We Use It:* All 4 controllers (`AuthController`, `ChatController`, `ChatSessionController`, `TicketController`) inherit `ControllerBase` with `[ApiController]`. *Follow-up:* What does `[ApiController]` automatically do? Automatic model binding, `[FromBody]` inference, and HTTP 400 validation responses.

92. **Explain Interfaces vs. Concrete Classes in C# and our project.**  
    *Simple Meaning:** An interface defines a contract (methods without implementation); a class implements it. *How We Use It:* We inject `IConfiguration`, `ILogger<EmailService>`, and `IHttpClientFactory` (built-in .NET interfaces) into our services (`AIService`, `EmailService`, `JwtService`). *Follow-up:* Would extracting `IMongoService` help? Yes, it would make unit testing `ChatController` with mocks much easier.

93. **What are DTOs (Data Transfer Objects) and where do we use them?**  
    *Simple Meaning:* Simple classes defining the exact JSON shape accepted or returned by an endpoint, separate from database entities. *How We Use It:* `LoginRequest`, `RegisterRequest`, `GoogleAuthRequest` in `AuthController.cs`; `ChatRequest` in `ChatController.cs`; `AppendMessageRequest` in `ChatSessionController.cs`; `UpdateStatusRequest`, `UpdatePriorityRequest`, `UserReplyRequest` in `TicketController.cs`; `MLResponse` in `MLService.cs`. *Follow-up:* Why not reuse `User` directly in `Register`? Prevents over-posting attacks (e.g., user sending `"Role": "Admin"` in registration JSON!).

94. **Explain `async` and `await` with `Task<IActionResult>`.**  
    *Simple Meaning:** Allows a thread to be freed back to the thread pool while waiting on slow network or DB I/O, scaling concurrency. *How We Use It:** All DB calls (`FirstOrDefaultAsync`, `InsertOneAsync`) and HTTP calls (`PostAsync`) use `await`. *Follow-up:* Why avoid `.Result` or `.Wait()` on async methods? Causes thread-pool starvation and deadlocks.

95. **What HTTP methods and status codes does AI-CARE use?**  
    *Simple Meaning:** Standard REST verbs mapped to CRUD actions and semantic status codes. *How We Use It:* `GET` (fetch), `POST` (create/login/chat), `PUT` (full status/reply update), `PATCH` (priority-only update), `DELETE` (remove session). Returns `200 OK`, `400 BadRequest`, `401 Unauthorized`, `403 Forbid`, `404 NotFound`, `500 InternalServerError`. *Follow-up:* Difference between `401` and `403`? `401` = not authenticated (invalid/missing JWT); `403` = authenticated, but forbidden to access that resource (`CanAccess` failure).

96. **How is LINQ used in `SupportAPI`?**  
    *Simple Meaning:** Language-Integrated Query lets C# filter, project, and aggregate collections cleanly. *How We Use It:* `TicketController.GetAnalytics()` uses `.Count(...)`, `.GroupBy(t => t.Category)`, `.OrderByDescending(...)`, `.Average(...)`; `ChatSessionController` uses `.Select(...)` and `.LastOrDefault(...)`. *Follow-up:* Difference between `FirstOrDefault` and `LastOrDefault`? Returns first vs last matching item (or `null` if none).

97. **Explain `IConfiguration` in `.NET`.**  
    *Simple Meaning:** Key-value configuration provider reading `appsettings.json` and environment variables. *How We Use It:* `_config["Jwt:Key"]`, `_config["MongoDB:ConnectionString"]`, `_config["Groq:ApiKey"]`, `_config["Smtp:AppPassword"]`. *Follow-up:* How do nested JSON keys map to `IConfiguration`? Separated by colons (`:` in `"MongoDB:DatabaseName"`).

98. **What is Middleware in ASP.NET Core?**  
    *Simple Meaning:** Software components chained into a pipeline that inspect or modify every HTTP request and response in order. *How We Use It:* `UseCors` $\rightarrow$ `UseAuthentication` $\rightarrow$ `UseAuthorization` $\rightarrow$ `MapControllers` in `Program.cs`. *Follow-up:* What does `app.MapControllers()` do? Acts as the terminal routing middleware dispatching to matching controller actions.

99. **How does `EntityFrameworkQueryableExtensions.AsNoTracking()` optimize login?**  
    *Simple Meaning:** Tells EF Core not to allocate change-tracking snapshots for read-only entities. *How We Use It:* `AuthController.Login` queries `_context.Users.AsNoTracking()`. *Follow-up:* When should you NOT use `AsNoTracking()`? When you plan to modify the entity and call `SaveChangesAsync()`, as in `AuthController.GoogleLogin`.

100. **How does `MongoDB.Driver` serialize C# classes to BSON?**  
     *Simple Meaning:** Maps C# properties to MongoDB binary JSON documents using attributes. *How We Use It:* `[BsonId]`, `[BsonRepresentation(BsonType.ObjectId)]`, `[BsonIgnoreIfNull]`, `[BsonIgnoreIfDefault]` on `Ticket.Id` and `ChatSession.Id`. *Follow-up:* Why `[BsonIgnoreIfNull]` on `Id`? So MongoDB generates a fresh `ObjectId` on insert instead of storing `null`.

101. **How does `ChatController` extract user identity from a JWT?**  
     *Simple Meaning:** Reads standard claim types populated by `JwtBearer` middleware. *How We Use It:* `User.FindFirst(ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value ?? User.Identity?.Name`. *Follow-up:* Which claim did `JwtService` actually write? `ClaimTypes.Name` (`user.Email`) and `ClaimTypes.Role`.

102. **Explain `Google.Apis.Auth` usage in `AuthController.cs`.**  
     *Simple Meaning:** Official Google library verifying Google Sign-In ID tokens cryptographically. *How We Use It:* `GoogleJsonWebSignature.ValidateAsync(req.Credential, settings)` verifies `Audience` matches `Google:ClientId` and extracts `Email`, `Name`, and `Picture`. *Follow-up:* What exception does an invalid/tampered token throw? `InvalidJwtException`, caught to return `401 Unauthorized`.

103. **How does `ILogger<EmailService>` differ from `Console.WriteLine`?**  
     *Simple Meaning:** Structured logging integrated with ASP.NET Core's logging levels (`Information`, `Warning`, `Error`) configured in `appsettings.json`. *How We Use It:* `EmailService` injects `ILogger<EmailService>`, while other services currently use `Console.WriteLine`. *Follow-up:* What default log level is set for `Microsoft.AspNetCore` in `appsettings.json`? `Warning`.

104. **Explain `StringComparison.OrdinalIgnoreCase` usage.**  
     *Simple Meaning:** Fast, culture-independent case-insensitive string comparison. *How We Use It:* `AuthController` admin email check and `ChatSessionController.CanAccess` email comparison. *Follow-up:* Why prefer `OrdinalIgnoreCase` over `.ToLower() ==`? Avoids allocating two new strings in memory.

105. **Why does `TicketController.CreateTicket` use range slicing `ticket.Message[..50]`?**  
     *Simple Meaning:** C# 8+ range operator takes the first 50 characters cleanly for the email subject preview. *How We Use It:* `ticket.Message.Length > 50 ? ticket.Message[..50] + "…" : ticket.Message`. *Follow-up:* What happens if `Message.Length <= 50`? The ternary avoids an `ArgumentOutOfRangeException`.

---

## Section G: React and Frontend Questions (15 Q&As)

106. **What are React Components and JSX?**  
     *Simple Meaning:* Reusable UI building blocks written in JavaScript + HTML-like syntax (JSX) that compiles to `React.createElement`. *How We Use It:* Functional components `Login`, `Register`, `Dashboard`, `Chatbot`, `ChatSidebar`, `AdminDashboard`, `ProtectedRoute`, `AdminRoute`. *Follow-up:* Why use `.jsx` and `.js`? Both work identically in Create React App (`react-scripts 5.0.1`).

107. **Difference between Props and State in AI-CARE?**  
     *Simple Meaning:* `Props` are read-only inputs passed from parent to child; `State` is mutable data managed inside a component. *How We Use It:* `Dashboard.js` holds `activeSessionId` in `useState` and passes it as a prop to `<ChatSidebar activeSessionId={...} onSelectSession={...} />` and `<Chatbot activeSessionId={...} onSessionCreated={...} />`. *Follow-up:* How does a child update parent state? Via callback props (`onSelectSession`, `onSessionCreated`, `onNewChat`).

108. **How are `useState`, `useEffect`, `useRef`, and `useCallback` used in `Chatbot.jsx`?**  
     *Simple Meaning:* Hooks manage reactive UI state, side effects, DOM refs, and memoized functions. *How We Use It:* `useState` for `messages`, `input`, `loading`, `sessionId`; `useEffect` for auto-scrolling and loading sessions when `activeSessionId` changes; `useRef(null)` for `bottomRef.current?.scrollIntoView()`; `useCallback` to stabilize `loadSession` for `useEffect`. *Follow-up:* Why wrap `loadSession` in `useCallback`? Prevents infinite re-render loops when listed in `useEffect`'s dependency array.

109. **How does React Router v7 work in `App.js`?**  
     *Simple Meaning:** Maps URL paths to components inside the browser without full page reloads (Single Page Application). *How We Use It:* `<BrowserRouter>`, `<Routes>`, `<Route>`, `<Navigate>`, and `useNavigate()` in `Login`, `Register`, `Dashboard`, `AdminDashboard`. *Follow-up:* What happens on `/` if already logged in? `RootRedirect` checks `getUser()?.role` and navigates to `/admin` or `/dashboard`.

110. **How do `ProtectedRoute.jsx` and `AdminRoute.jsx` work?**  
     *Simple Meaning:** Wrapper components that check auth/role before rendering children. *How We Use It:* `ProtectedRoute` checks `isAuthenticated()`; `AdminRoute` checks `isAuthenticated()` AND `user?.role === "Admin"`. *Follow-up:* Are route guards secure against a malicious user? No—they are UX guards; backend JWT + role authorization enforces real security.

111. **Explain how `api.js` integrates with backend APIs using `fetch`.**  
     *Simple Meaning:** Wraps native `fetch` with base URL, JSON headers, JWT injection, and centralized error handling. *How We Use It:* Exports `authAPI`, `chatAPI`, `chatSessionAPI`, `ticketAPI`, plus `saveToken`/`getToken`/`removeToken` helpers. *Follow-up:* What does `apiFetch` do on HTTP `401`? Clears `token` and `user` from `localStorage` and redirects to `/`.

112. **How are JWT tokens stored and sent by the frontend?**  
     *Simple Meaning:** Saved in browser `localStorage` under `"token"` and sent in `Authorization: Bearer <token>`. *How We Use It:* `saveToken(data.token)` in `Login.jsx` / `Register.jsx`; read by `getToken()` in `api.js` on every request. *Follow-up:* What is the XSS risk of `localStorage`? Any injected JS could read it; `HttpOnly` cookies mitigate this in production.

113. **Explain Conditional Rendering in `Chatbot.jsx` and `AdminDashboard.jsx`.**  
     *Simple Meaning:** Showing or hiding UI elements based on state/props using `&&` or ternaries. *How We Use It:* `Chatbot.jsx` shows typing dots `{loading && (...)}`, confidence badges `{msg.meta.categoryConf != null && ...}`, and satisfaction buttons only when `!msg.meta.isGreeting && !msg.meta.ticketCreated && !msg.feedbackGiven`. `AdminDashboard.jsx` switches between `"overview"` and filtered lists and renders the modal `{inspectTicket && (...)}`. *Follow-up:* Why use `&&` carefully with numbers in JSX? `{0 && <div/>}` renders `"0"` in React, whereas `{stats.open > 0 && ...}` renders cleanly.

114. **How do Forms and Event Handling work in `Login.jsx` and `Register.jsx`?**  
     *Simple Meaning:** Controlled inputs bind `value={state}` and `onChange` updates state; `onSubmit` calls `e.preventDefault()`. *How We Use It:* `Register.jsx` validates matching passwords and `length >= 6` before calling `authAPI.register`. `Chatbot.jsx` handles `Enter` key (`!e.shiftKey`) in `handleKeyDown`. *Follow-up:* Why `e.preventDefault()` on form submit? Prevents the browser from reloading the entire page.

115. **How does `Chatbot.jsx` render formatted Markdown safely?**  
     *Simple Meaning:** Parses `**bold**`, `` `code` ``, and `-` / `1.` lists into React elements via `renderFormattedMessage()`. *How We Use It:* Splits lines and runs inline regex, avoiding `dangerouslySetInnerHTML`. *Follow-up:* What happens if an LLM outputs `<script>alert(1)</script>`? React escapes it as plain text!

116. **How does `ChatSidebar.jsx` refresh when a new chat begins?**  
     *Simple Meaning:** `useEffect` listens to `activeSessionId` prop changes and re-fetches `chatSessionAPI.list()`. *How We Use It:* Also supports client-side title search, collapsible view (`collapsed` state), and session deletion (`chatSessionAPI.delete`). *Follow-up:* Notice `handleDelete` catches errors silently—why? Sidebar is treated as non-critical so errors don't block chatting.

117. **How does `Dashboard.js` filter the user's tickets?**  
     *Simple Meaning:** Calls `ticketAPI.getAll()` when the `"history"` tab is selected and filters `t.userEmail === user.email`. *How We Use It:* Also renders legacy `ticket.adminReply` or threaded `ticket.messages`, plus inline follow-up reply via `ticketAPI.addUserReply`. *Follow-up:* Why is client-side filtering of `GET /api/ticket` a privacy concern? All tickets are sent over the network before React filters them—server-side filtering by JWT email is needed for production.

118. **How does `AdminDashboard.jsx` implement 1-click resolution templates?**  
     *Simple Meaning:** `RESOLUTION_TEMPLATES` array populates clickable chip buttons inside the inspection modal that set `modalReplyText`. *How We Use It:* Clicking `"💳 Full Refund (3-5 Days)"` fills the textarea, which the admin can edit before clicking `Submit Resolution` (`ticketAPI.updateStatus` + optional `updatePriority`). *Follow-up:* What happens if `modalReplyText.trim()` is empty? Shows `"Resolution reply cannot be empty."` alert.

119. **How is Google Sign-In integrated on the frontend?**  
     *Simple Meaning:** Uses `@react-oauth/google`'s `<GoogleLogin onSuccess={handleGoogleSuccess} />`. *How We Use It:* Sends `credentialResponse.credential` (Google ID token) to `POST /api/auth/google` via `authAPI.googleLogin`. *Follow-up:* What happens if `Google:ClientId` isn't configured? Google OAuth sign-in won't validate on backend (`InvalidJwtException`).

120. **How does `Chatbot.jsx` handle clipboard copy?**  
     *Simple Meaning:** Uses browser `navigator.clipboard.writeText(text)` and sets `copiedIdx` for 2 seconds to show `"✓ Copied"`. *How We Use It:* Attached to every bot message bubble action button. *Follow-up:* What if clipboard permission is denied? `.catch(() => {})` prevents unhandled promise rejections.

---

## Section H: Database and Security Questions (16 Q&As)

121. **Compare SQL Server vs. MongoDB in AI-CARE.**  
     *Simple Meaning:* SQL Server is relational (fixed schema, tables, joins); MongoDB is document-oriented (JSON/BSON, embedded arrays, flexible schema). *How We Use It:* SQL Server LocalDB holds `Users` (`AppDbContext`); MongoDB holds `Tickets`, `Chats`, and `ChatSessions` (`MongoService`). *Follow-up:* Could everything live in one database? Yes, e.g., PostgreSQL with relational tables + `JSONB`, or MongoDB alone, though dual-DB showcases both paradigms.

122. **Explain Collections vs. Tables and Documents vs. Rows.**  
     *Simple Meaning:** MongoDB Collection $\approx$ SQL Table; MongoDB Document $\approx$ SQL Row (except documents can embed nested lists!). *How We Use It:* One `ChatSession` document embeds all its `SessionMessage` objects; one `Ticket` embeds all its `TicketMessage` replies. *Follow-up:* What is MongoDB's 16 MB document limit risk? Extremely long chat sessions could grow large; capping or paginating messages prevents hitting 16 MB.

123. **What MongoDB indexes exist and why?**  
     *Simple Meaning:** Sorted lookup structures avoiding full collection scans. *How We Use It:* 5 indexes in `MongoService.CreateIndexesAsync()`: `idx_sessions_email_updated`, `idx_chats_email_created`, `idx_tickets_created`, `idx_tickets_user_email`, `idx_tickets_status_created`. *Follow-up:* Explain compound index order `{ UserEmail: 1, UpdatedAt: -1 }`. Equality filter (`UserEmail`) first, sort (`UpdatedAt DESC`) second.

124. **How does Entity Framework Core work in `AppDbContext.cs`?**  
     *Simple Meaning:** ORM mapping C# `User` objects to SQL Server `Users` table rows. *How We Use It:* `DbSet<User> Users`, unique index on `Email`, plus `Migrations/` (`InitialCreate`, `AddGoogleOAuthFields`). *Follow-up:* Why `EnsureCreated()` in `Program.cs` alongside `Migrations/`? `EnsureCreated` quickly creates LocalDB on first run on a fresh machine without running `dotnet ef database update`.

125. **Explain ACID properties and where they apply in AI-CARE.**  
     *Simple Meaning:** Atomicity, Consistency, Isolation, Durability for reliable database transactions. *How We Use It:* SQL Server enforces ACID on user registration (unique email constraint prevents duplicate accounts); MongoDB enforces single-document atomicity on `$push` updates to `Tickets` and `ChatSessions`. *Follow-up:* Does MongoDB support multi-document transactions? Yes (in replica sets), though our single-document `$push` design doesn't need them.

126. **How are passwords hashed in AI-CARE, and what is the security flaw?**  
     *Simple Meaning:** `PasswordHasher.cs` computes `SHA256` + Base64. *How We Use It:* Prevents plaintext storage in LocalDB, **but** unsalted SHA-256 is too fast and vulnerable to rainbow tables. *Production Fix:* Replace with `BCrypt`, `Argon2id`, or ASP.NET Core Identity's `PasswordHasher<User>` (PBKDF2 with random per-user salt).

127. **Explain CORS and its current configuration.**  
     *Simple Meaning:** Browser policy restricting which frontend origins can call an API. *How We Use It:* `Program.cs` permits `http://localhost:3000` with `AllowAnyHeader()` and `AllowAnyMethod()`. *Production Fix:* Restrict to exact deployed HTTPS origin and explicit headers/methods.

128. **Difference between Authentication and Authorization in AI-CARE?**  
     *Simple Meaning:** Authentication = proving who you are (login/JWT); Authorization = checking what you're allowed to do (`Admin` vs `User`, session owner). *How We Use It:* `UseAuthentication()` validates JWT; `[Authorize]` + `CanAccess` + `AdminRoute` enforce access. *Follow-up:* Where is backend authorization incomplete? `TicketController` lacks `[Authorize(Roles="Admin")]` and server-side email filtering on `GET /api/ticket`.

129. **How is Input Validation implemented?**  
     *Simple Meaning:** Rejecting malformed/empty requests before hitting ML or DBs. *How We Use It:* Empty checks returning `400 BadRequest` in `AuthController`, `ChatController`, `TicketController`, Flask `/predict`, plus `Register.jsx` password length $\ge 6$ and `TicketController.UpdatePriority` whitelist (`High`/`Medium`/`Low`). *Follow-up:* Does EF Core protect against SQL Injection? Yes, LINQ queries are parameterized automatically.

130. **What data privacy concerns exist with sending customer messages to Groq/Gemini?**  
     *Simple Meaning:** External cloud LLMs receive message text and the last 6 session turns. *How We Use It:** Notice `AIService` sends `message`, `category`, `sentiment`, and `conversationHistory`—it does **not** send the customer's password or email to Groq/Gemini. *Production Fix:* Add PII redaction (masking phone/card numbers) before calling external LLMs.

131. **List ALL security limitations found in our audit and how to fix them for production.**  
     1. Hardcoded `Admin@123` in `AuthController.cs` $\rightarrow$ Seed DB admin with strong password & env config.
     2. Unsalted SHA-256 in `PasswordHasher.cs` $\rightarrow$ Switch to BCrypt / Argon2 / PBKDF2.
     3. Missing `[Authorize(Roles="Admin")]` & user email filtering in `TicketController.cs` $\rightarrow$ Enforce role & ownership server-side.
     4. `ValidateIssuer=false`, `ValidateAudience=false`, and `Jwt:Key` in `appsettings.json` $\rightarrow$ Enable full validation & store secrets in Secret Manager / Key Vault.
     5. `localStorage` JWT storage $\rightarrow$ Use `HttpOnly; Secure; SameSite` cookies + HTTPS (`UseHttpsRedirection`).
     6. No rate limiting on `/api/auth/login` or `/api/chat` $\rightarrow$ Add `AddRateLimiter()` to block brute-force and LLM quota abuse.

132–136. *(Quick-fire DB/Security checks)*:
- **Q132 (What if `Ticket.Id` is sent as `""` from frontend?):** `TicketController` sets `if (string.IsNullOrWhiteSpace(ticket.Id)) ticket.Id = null;` so MongoDB generates a valid `ObjectId`.
- **Q133 (How are `ObjectId`s validated?):** MongoDB driver throws `FormatException` if an invalid 24-hex ID is passed—adding `ObjectId.TryParse(id, out _)` in controllers would return clean `400` instead of `500`.
- **Q134 (Why does `User.cs` have `IsGoogleUser`?):** Distinguishes OAuth accounts (which have `Password = null`) from standard registered accounts.
- **Q135 (Why `DateTime.UtcNow` in `Ticket` & `ChatSession` vs `DateTime.Now` in `User` & `ChatMessage`?):** Minor inconsistency in models; standardizing all to `DateTime.UtcNow` is recommended.
- **Q136 (How does `Duplicate Prevention` work?):** 15-second sliding window (`windowSeconds = 15`) matching `UserEmail`, `Message`, and `Status == "Open"`.

---

## Section I: Project Testing and Evaluation (16 Q&As — Exact JSON Numbers)

137. **Why was Phase 2.3.3 (Canonical Reconciliation Audit) required?**  
     *Exact Fact:* Earlier documentation contained mismatched tables (`0.7693` draft vs `0.7067` array mean) and synthetic duplicates (`4x` before split) creating fake `1.0000` F1 scores. Phase 2.3.3 (`run_phase233_audit.py` + `canonical_evaluator.py`) eliminated leakage and reconciled every metric from `evaluation_audit_results.json`.
138. **What was the exact data leakage discovered?**  
     `140` duplicate synthetic rows out of `2,098` test rows (`6.67%` leakage), causing `General` (support 9), `Promo` (support 16), and `Shipping` (support 27) to show fake `1.0000` F1s in the old reference (`accuracy = 0.5701`, `macro_f1 = 0.7067`).
139. **How were duplicate records handled?**  
     `load_category_data()` normalized text (`norm_key`), removed `745` duplicates from `13,984` raw rows $\rightarrow$ **`13,239` clean unique rows**, and resolved `5` conflicting labels deterministically via `resolve_category()`.
140. **Why was deduplication done BEFORE `train_test_split`?**  
     Because if duplicates remain, one copy can land in `X_train` and an identical copy in `X_test`, violating test independence. Deduplicating first guarantees **0.00% cross-split leakage**.
141. **Why was stratified splitting selected?**  
     `stratify=labels` ensures the 15% test split (`1,986` category rows; `3,650` sentiment rows) mirrors the exact class distribution of the training split.
142. **Differentiate Raw ML vs. Operational Pipeline.**  
     `Raw ML` calls `category_pipeline.predict(X)` directly. `Operational Pipeline` runs the production `/predict` flow: greeting bypass + `get_operational_category(msg, raw_cat, conf)` regex guardrails and confidence gates.
143. **Why does the Clean Held-Out Operational Pipeline (`43.00%`) score lower than Raw ML (`53.47%`)?**  
     On `N=1,986` (`Clean Held-Out`), Kaggle/IT stack traces lack e-commerce keywords. Raw ML guesses (`1,062/1,986 = 53.47%`), whereas the Operational Pipeline abstains on low-confidence (`< 0.50`) unknown logs into `General` (`598` predictions when true `General` support is `2`), resulting in `854/1,986 = 43.00%` (`Macro-F1 = 0.4327`).
144. **Compare `provisional_benchmark.json` ($N=80$) vs `independent_benchmark.json` ($N=160$).**  
     - `Development/Provisional` ($N=80$, 10/class, inspected while writing rules): Raw ML = **65.00%** (Macro-F1 `0.6595`), Operational = **81.25%** (Macro-F1 `0.8182`).
     - `Independent` ($N=160$, 20/class, untouched during rule tuning): Raw ML = **43.75%** (`70/160`, Macro-F1 `0.4414`), Operational = **61.25%** (`98/160`, Macro-F1 `0.6322`).
145. **What does "0% cross-split leakage" mean?**  
     Zero overlap of normalized text strings between `X_train` and `X_test` (`11,253` train vs `1,986` test).
146. **Why are minority-class scores less reliable on the Clean Held-Out split?**  
     In `Clean Held-Out` ($N=1,986$), `General` has support `2` and `Promo` has support `4`—one single prediction flips recall by 25%–50%! That's why the balanced `independent_benchmark.json` (`20/class`) is essential.
147. **What does the Independent Benchmark Operational Confusion Matrix show?**  
     Diagonal trace $= 11+9+12+7+18+11+14+16 = 98/160 = 61.25\%$. Main error sinks are `General` (`42` predicted vs `20` true—safe fallback) and `Technical` (`38` predicted vs `20` true—IT dataset bias).
148. **Why report both Macro-F1 and Weighted-F1?**  
     Macro-F1 weights all 8 classes equally (`0.4469` clean raw), exposing weak minority classes; Weighted-F1 weights by class size (`0.5624` clean raw), reflecting aggregate sample performance.
149. **What are the exact Sentiment Held-Out metrics ($N=3,650$)?**  
     Train `20,678`, Test `3,650`: Accuracy = **`75.10%`**, Macro-F1 = **`0.7414`**, Weighted-F1 = **`0.7521`** (Negative F1 `0.7718`, Neutral F1 `0.6802`, Positive F1 `0.7723`).
150. **What does "14/14 integration testing" in `README.md` mean?**  
     End-to-end functional verification across 14 scenarios (greeting, billing triage, account reset, shipping, promo, negative escalation, context inheritance, Order ID follow-up, ticket creation, `General` fallback, ML `/metrics`, MongoDB speed, HTTP `400` validation, duplicate prevention).
151. **Difference between functional integration testing and ML accuracy?**  
     Integration testing proves APIs, DBs, routing, context inheritance, and error handling work (`14/14 pass`); ML accuracy measures statistical correctness on labeled test corpora (`61.25%` / `75.10%`).
152. **How do we ensure reported metrics are reproducible?**  
     Fixed `random_state=42`, deterministic `resolve_category`, single `canonical_evaluator.py` with 9 mathematical assertions (`assertions_passed: true`), and saved `evaluation_audit_results.json` matching live `GET /metrics`.

---

## Section J: Deployment and Industry Applications (14 Q&As)

153. **Development vs. Production environment in AI-CARE?**  
     *Implemented:* Development uses Flask `app.run()`, `react-scripts start`, HTTP `:5273`, LocalDB, local MongoDB, and `appsettings.json`. *Proposed for Production:* Gunicorn/Waitress WSGI, `npm run build` static bundle behind Nginx/CDN, HTTPS TLS, Azure SQL/PostgreSQL, MongoDB Atlas, and environment variables.
154. **How would you containerize AI-CARE with Docker?**  
     *Proposed:* 3 Dockerfiles (`login-app` Nginx build, `SupportAPI` `.NET 10` runtime, `ML_API` Python + Gunicorn) orchestrated via `docker-compose.yml` alongside MongoDB & SQL Server containers (note: Dockerfiles are not yet in the repo).
155. **How should Environment Variables and API Secrets be managed?**  
     Remove `Jwt:Key` and keys from `appsettings.json`; inject via OS env vars (`Groq__ApiKey`, `Jwt__Key`), `dotnet user-secrets` locally, or Azure Key Vault / AWS Secrets Manager in cloud.
156. **How would you add Load Balancing and Horizontal Scalability?**  
     Because JWT auth and ML `.pkl` inference are stateless, multiple `SupportAPI` and `ML_API` containers can sit behind an Nginx/ALB load balancer.
157. **How could Redis improve AI-CARE?**  
     *Proposed:* Cache frequent FAQ/LLM answers, store rate-limit counters, and hold active `ChatSession` context for sub-millisecond reads instead of hitting MongoDB on every turn.
158. **How would you handle Backups and Disaster Recovery?**  
     Automated daily SQL backups + MongoDB Atlas continuous snapshots/oplog point-in-time recovery, plus versioned `.pkl` model artifacts in object storage (S3/Blob).
159. **What Monitoring and Observability should be added?**  
     *Proposed:* Structured Serilog/OpenTelemetry logs, `/health` probes on both `:5273` and `:5001`, latency alerts, and tracking ML `General` fallback rates for model drift.
160. **How would you set up CI/CD?**  
     *Proposed:* GitHub Actions running `dotnet build`/`test`, `npm run build`/`test`, and `python run_phase233_audit.py` on every PR (`.github/` folder exists, though currently no active production deploy pipeline).
161. **How does AI-CARE control Cloud LLM costs?**  
     *Implemented:* `AIService.GetReply` resolves routine queries locally for \$0, `ChatController` skips ML on greetings, and `TryGroqModels` caps `max_tokens = 300` and history to 6 turns.
162. **How do you add Rate Limiting?**  
     *Proposed:* ASP.NET Core `AddRateLimiter` middleware per IP/user on `/api/auth/*` and `/api/chat` to prevent brute-force and LLM token exhaustion.
163–166. **Industry Extensions (Implemented Core vs. Domain Adaptation):**
- **E-Commerce (Current Implementation):** Tracks orders, UPI debits, DNR, returns, promo codes.
- **Banking / FinTech (Proposed):** Adapt `REFINED_CATEGORY_PATTERNS` to `Card Block`, `UPI Dispute`, `Loan EMI`, `KYC`; add strict PII masking & mandatory 2FA.
- **IT Helpdesk (Partially Trained Already):** Already trained on 5,000 IT Helpdesk rows (`Hardware`, `Network`, `Access`, `Storage`)—can extend with Jira/ServiceNow webhook creation.
- **Telecom & Healthcare Admin (Proposed):** Classify billing/SIM/network outages (Telecom) or appointment scheduling/insurance claims (Healthcare Admin—requires HIPAA-compliant DB/no external non-BAA LLMs).
