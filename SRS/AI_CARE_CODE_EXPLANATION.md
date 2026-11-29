# IMPORTANT CODE EXPLANATION FOR PROJECT VIVA

This document explains the **20 most important coding parts** of **AI-CARE** using actual source code from the repository.

---

## 1. `Program.cs`

**1. File Name and Location:** `SPT/dotnet-api/SupportAPI/Program.cs`

**2. Purpose:** Application entry point for the ASP.NET Core 10 Web API gateway. It wires up CORS, SQL Server LocalDB (EF Core), JWT Bearer authentication, Dependency Injection (DI) for services, startup DB/index creation, and the HTTP middleware pipeline.

**3. Important Code:**
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<MongoService>();
builder.Services.AddSingleton<EmailService>();
builder.Services.AddScoped<AIService>();
builder.Services.AddHttpClient<MLService>();
```
```csharp
app.UseCors("AllowReactApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

**4. Line-by-Line Explanation:**
- `AddCors`: Whitelists `http://localhost:3000` (React) so browser preflight/fetch requests succeed.
- `AddDbContext<AppDbContext>`: Registers EF Core with the LocalDB connection string from `appsettings.json`.
- `AddSingleton` vs `AddScoped` vs `AddHttpClient`: `MongoService` and `EmailService` are singletons (one shared `MongoClient` pool); `AIService` is scoped per HTTP request; `MLService` receives a managed `HttpClient`.
- Startup scope calls `db.Database.EnsureCreated()` and `mongo.CreateIndexesAsync()` so tables and indexes are guaranteed on boot.
- Middleware order matters: `UseCors` runs **before** `UseAuthentication` and `UseAuthorization`.

**5. Execution Flow:** Runs once when `dotnet run` starts the server on `http://localhost:5273`, configures the DI container, verifies SQL/Mongo schemas, then listens for incoming HTTP requests.

**6. Real-Life Example:** When a customer opens React on `:3000` and sends a chat request to `:5273/api/chat`, `UseCors` allows the browser request, `UseAuthentication` validates the JWT signature, and `MapControllers` routes it to `ChatController`.

**7. Viva Questions:**
1. *Why must `UseCors` be placed before `UseAuthentication`?* So browser `OPTIONS` preflight requests get CORS headers before `[Authorize]` rejects unauthenticated preflights.
2. *Why is `MongoService` registered as a `Singleton` while `AppDbContext` is `Scoped`?* `MongoClient` is thread-safe and manages its own connection pool, whereas EF Core `DbContext` is not thread-safe and must live per request.
3. *Why is `app.UseHttpsRedirection()` commented out?* Because the React dev server communicates over HTTP `localhost:5273` without an SSL cert issue in local dev.

**8. Possible Follow-up:** *What is the difference between `EnsureCreated()` and EF Core Migrations (`Migrate()`)?* `EnsureCreated()` creates the schema if missing but cannot apply incremental schema changes to an existing database—whereas `Migrations/` (`InitialCreate`, `AddGoogleOAuthFields`) track schema evolution.

---

## 2. `AuthController.cs`

**1. File Name and Location:** `SPT/dotnet-api/SupportAPI/Controllers/AuthController.cs`

**2. Purpose:** Handles user login, new user registration (with instant auto-login JWT), Google OAuth ID-token verification, and stateless logout.

**3. Important Code:**
```csharp
if (string.Equals(cleanEmail, AdminEmail, StringComparison.OrdinalIgnoreCase) && cleanPassword == AdminPassword)
{
    var adminUser = new User { UserId = 0, FullName = AdminName, Email = AdminEmail, Role = "Admin" };
    return Ok(new { message = "Admin login successful", token = _jwtService.GenerateToken(adminUser), role = "Admin", ... });
}

var hashed = PasswordHasher.Hash(cleanPassword);
var user = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(
    _context.Users.AsNoTracking(),
    u => u.Email.ToLower() == cleanEmail.ToLower() && u.Password == hashed);
```
```csharp
GoogleJsonWebSignature.Payload payload =
    await GoogleJsonWebSignature.ValidateAsync(req.Credential, settings);
```

**4. Line-by-Line Explanation:**
- First checks hardcoded Admin shortcut (`admin@support.com` / `Admin@123`).
- For regular users, hashes the password via `PasswordHasher.Hash` and queries `_context.Users.AsNoTracking()` asynchronously.
- In `Register`, checks duplicate email with `AnyAsync`, saves `Role = "User"`, and returns a JWT immediately.
- In `GoogleLogin`, validates Google's cryptographic ID token against `Google:ClientId` and auto-registers the user with `Password = null` and `IsGoogleUser = true` if new.

**5. Execution Flow:** React `Login.jsx` / `Register.jsx` posts credentials $\rightarrow$ `AuthController` verifies against LocalDB or Google $\rightarrow$ `JwtService.GenerateToken` creates a JWT $\rightarrow$ React saves token + user in `localStorage`.

**6. Real-Life Example:** A new customer clicks "Sign in with Google". Google returns a signed `credential` JWT; `AuthController.GoogleLogin` verifies it with Google's public keys, creates a LocalDB row on first login, and returns our app's JWT.

**7. Viva Questions:**
1. *Why use `AsNoTracking()` during login?* It tells EF Core not to cache entity snapshots in the change tracker since login only reads data, improving query speed and lowering memory use.
2. *How does Google OAuth login avoid storing a password?* `User.Password` is nullable (`string?`) and `IsGoogleUser` is set to `true`.
3. *Why does `POST /api/auth/logout` not modify the database?* JWTs are stateless; logout simply instructs the React client to delete the token from `localStorage`.

**8. Possible Follow-up:** *What happens if an attacker knows `AdminPassword` from reading the source code?* Having hardcoded admin credentials in `AuthController.cs` is a dev-only shortcut and a security vulnerability that must be replaced by a seeded DB admin account + salted password hash in production.

---

## 3. `JwtService.cs`

**1. File Name and Location:** `SPT/dotnet-api/SupportAPI/Services/JwtService.cs`

**2. Purpose:** Generates signed JSON Web Tokens (JWTs) carrying the user's email and role claims for stateless API authentication.

**3. Important Code:**
```csharp
public string GenerateToken(User user)
{
    var claims = new[]
    {
        new Claim(ClaimTypes.Name, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

    var key = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "SupportSecretKeyForJwtAuthenticationToken123456789"));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        claims: claims,
        expires: DateTime.Now.AddDays(7),
        signingCredentials: creds);

    return new JwtSecurityTokenHandler().WriteToken(token);
}
```

**4. Line-by-Line Explanation:**
- `claims`: Embeds identity (`ClaimTypes.Name = user.Email`) and authorization role (`ClaimTypes.Role = user.Role`) into the JWT payload.
- `SymmetricSecurityKey`: Uses the secret string from `appsettings.json` (`Jwt:Key`).
- `SigningCredentials`: Signs header + payload using HMAC-SHA256 (`HmacSha256`).
- `expires`: Token remains valid for 7 days.

**5. Execution Flow:** Called by `AuthController` after successful login/registration/Google sign-in. On subsequent requests, ASP.NET Core's `JwtBearer` middleware (configured in `Program.cs`) validates the signature and expiration using the same `Jwt:Key`.

**6. Real-Life Example:** When a customer calls `POST /api/chat`, `JwtBearer` reads `Authorization: Bearer <token>`, verifies the HMAC-SHA256 signature, and populates `User.Identity.Name` in `ChatController`.

**7. Viva Questions:**
1. *What are the 3 parts of a JWT?* Header (algorithm/type), Payload (claims like Name, Role, `exp`), and Signature (HMAC-SHA256 hash).
2. *Are JWT payloads encrypted?* No—Base64Url encoded! Anyone can decode the payload, which is why we never put passwords inside claims; the signature only guarantees tamper-proof integrity.
3. *Why does `Program.cs` set `ValidateIssuer = false` and `ValidateAudience = false`?* Because `JwtService` creates the token without `issuer` or `audience` parameters (`expires` and `signingCredentials` only).

**8. Possible Follow-up:** *If you revoke a user's access in SQL Server, why does their existing JWT still work for up to 7 days?* Because JWT validation is stateless; immediate revocation requires short-lived access tokens + refresh tokens or a Redis token blacklist.

---

## 4. `ChatController.cs`

**1. File Name and Location:** `SPT/dotnet-api/SupportAPI/Controllers/ChatController.cs`

**2. Purpose:** Central orchestrator for `POST /api/chat` and `GET /api/chat`. Handles greeting detection, multi-turn context inheritance, ML classification, FAQ/LLM response generation, and MongoDB logging.

**3. Important Code:**
```csharp
bool isOrderId = Regex.IsMatch(trimmedMsg, @"\b(OD|ORD|ORDER)[-_#]?\d+\b", RegexOptions.IgnoreCase)
              || Regex.IsMatch(trimmedMsg, @"^\d{5,14}$")
              || (trimmedMsg.Length < 30 && Regex.IsMatch(trimmedMsg, @"\b\d{5,14}\b"));
bool isShortFollowUp = (isOrderId || wordCount <= 4 || isFollowUpPhrase) && !isGreeting && !string.IsNullOrWhiteSpace(previousCategory);

if (isGreeting) {
    category = "General"; sentiment = "Neutral"; mlPriority = "Low"; catConf = 1.0; sentConf = 1.0;
} else if ((isOrderId || isShortFollowUp) && !string.IsNullOrWhiteSpace(previousCategory)) {
    category = previousCategory; sentiment = "Neutral";
    mlPriority = !string.IsNullOrWhiteSpace(previousPriority) ? previousPriority : "Medium";
} else {
    string queryToPredict = (wordCount <= 3 && !string.IsNullOrWhiteSpace(lastUserQuery)) ? $"{lastUserQuery} {req.Message}" : req.Message;
    (category, sentiment, mlPriority, catConf, sentConf) = await _mlService.Predict(queryToPredict, previousCategory, previousPriority);
}
```

**4. Line-by-Line Explanation:**
- Validates non-empty message (`400 BadRequest` if empty) and resolves `userEmail` from request or JWT claims.
- Fetches `ChatSession` from MongoDB to extract `previousCategory`, `previousPriority`, `lastUserQuery`, and the last 6 messages (`conversationHistory`).
- Skips ML API for greetings (`IsCasualGreeting`) and inherits session context for Order IDs or short follow-ups.
- Calls `AIService.GetReply` first (unless it's an Order ID or follow-up), otherwise calls `AIService.GetGroqReply`.
- Saves to MongoDB `Chats` inside a non-fatal `try/catch` and returns JSON with `ticketCreated = false`.

**5. Execution Flow:** `Chatbot.jsx` $\rightarrow$ `POST /api/chat` $\rightarrow$ `MongoService.GetSession` $\rightarrow$ `MLService.Predict` $\rightarrow$ `AIService` $\rightarrow$ `MongoService.SaveChat` $\rightarrow$ JSON response to React.

**6. Real-Life Example:** User asks *"I didn't get my refund"* (`Billing` / `Negative`), then types `"OD-492019"`. `ChatController` sees `isOrderId == true`, inherits `Billing`, skips FAQ, and asks Groq/Gemini to reply specifically acknowledging `OD-492019`.

**7. Viva Questions:**
1. *Why are Order IDs routed past `AIService.GetReply`?* Because an Order ID like `"OD-492019"` won't match static FAQ keywords and needs contextual LLM acknowledgment using `conversationHistory`.
2. *Why is `SaveChat` wrapped in a `try/catch` that logs rather than throws?* So a temporary MongoDB logging hiccup does not crash the user's live chat response.
3. *Why multiply `catConf * 100` before returning?* Python returns probabilities (`0.0–1.0`), while the React badge displays percentages (`0–100%`).

**8. Possible Follow-up:** *Does `ChatController` automatically create a ticket in MongoDB?* No—line 219 explicitly sets `ticketCreated = false`; tickets are only created when the customer clicks **"No, escalate to human agent"** in `Chatbot.jsx`.

---

## 5. `AIService.cs`

**1. File Name and Location:** `SPT/dotnet-api/SupportAPI/Services/AIService.cs`

**2. Purpose:** Implements a 4-layer response engine: (1) instant keyword FAQ matcher (`GetReply`), (2) Groq Cloud API (`TryGroqModels`), (3) Google Gemini failover (`TryGeminiModels`), and (4) offline domain diagnostic fallback (`GetContextualDiagnosticFallback`).

**3. Important Code:**
```csharp
var groqReply = await TryGroqModels(userMessage, systemPrompt, conversationHistory);
if (!string.IsNullOrWhiteSpace(groqReply)) return groqReply;

Console.WriteLine("[AIService] Groq unavailable. Failing over to Google Gemini API...");
var geminiReply = await TryGeminiModels(userMessage, systemPrompt, conversationHistory);
if (!string.IsNullOrWhiteSpace(geminiReply)) return geminiReply;

Console.WriteLine("[AIService] External LLMs unavailable. Using domain-expert resolution fallback.");
return GetContextualDiagnosticFallback(userMessage, category, sentiment);
```

**4. Line-by-Line Explanation:**
- `GetReply(message)` checks 30+ domain patterns (UPI debited, payment failed, refund SLA, DNR, tracking, returns, Hinglish phrases like `"paise kat gaye"`) using `Contains()` with `\b...\b` word-boundary regex for short keywords (`Length <= 3` like `"hi"`, `"otp"`).
- `GetAIReply()` builds a multilingual system prompt injecting `Category={category}, Sentiment={sentiment}`.
- `TryGroqModels` iterates through `qwen/qwen3.8-27b`, `openai/gpt-oss-120b`, `openai/gpt-oss-20b`, `groq/compound-mini` (`temperature: 0.4`, `max_tokens: 300`).
- `TryGeminiModels` iterates through 7 Gemini Flash variants.
- If API keys are missing/placeholder (`YOUR_*_HERE`) or all calls fail, `GetContextualDiagnosticFallback` returns structured category+sentiment guidance.

**5. Execution Flow:** Called by `ChatController` after ML classification. Returns instant FAQ text if matched, otherwise waterfalls through Groq $\rightarrow$ Gemini $\rightarrow$ Local Diagnostic Fallback.

**6. Real-Life Example:** Even if you run the project completely offline without Groq or Gemini API keys configured in `appsettings.json`, asking about a failed payment still gets an accurate, structured Billing reversal reply.

**7. Viva Questions:**
1. *Why do keywords of length $\le 3$ use `\b...\b` regex in `Contains()`?* Without word boundaries, `"hi"` would falsely match inside `"shipping"` or `"this"`!
2. *Why use `IHttpClientFactory` instead of `new HttpClient()`?* To avoid socket exhaustion and apply configured timeouts (`15s` Groq, `20s` Gemini) and `User-Agent` headers cleanly.
3. *How does `AIService` support Hindi or Marathi queries?* The system prompt instructs the LLM to reply in the user's exact language, and `GetReply` also matches Hinglish terms (`paise kat gaye`).

**8. Possible Follow-up:** *What are the legacy `GetCategory`/`GetSentiment` methods at the bottom of `AIService.cs`?* Older keyword helpers retained for backward compatibility; `ChatController` uses `MLService` instead.

---

## 6. `MLService.cs`

**1. File Name and Location:** `SPT/dotnet-api/SupportAPI/Services/MLService.cs`

**2. Purpose:** HTTP client bridge between ASP.NET Core and the Python Flask ML service (`http://127.0.0.1:5001/predict`), with a controlled rule-based fallback if Flask is down or times out.

**3. Important Code:**
```csharp
var body = JsonSerializer.Serialize(new { message });
var content = new StringContent(body, Encoding.UTF8, "application/json");
var response = await _httpClient.PostAsync(ML_ENDPOINT, content);
if (!response.IsSuccessStatusCode)
    return ExecuteControlledFallback(message, contextCategory, contextPriority);

var json = await response.Content.ReadAsStringAsync();
var result = JsonSerializer.Deserialize<MLResponse>(json);
```

**4. Line-by-Line Explanation:**
- Serializes `{ "message": ... }` to JSON and posts to `http://127.0.0.1:5001/predict` with a 10-second timeout.
- Deserializes snake_case Python keys (`category_confidence`, `sentiment_confidence`) via `[JsonPropertyName]` attributes on `MLResponse`.
- Catches `TaskCanceledException` (timeout) or general `Exception` (Flask stopped) and invokes `ExecuteControlledFallback`.
- Fallback preserves `contextCategory` if present, otherwise uses negative/domain keywords.

**5. Execution Flow:** `ChatController` $\rightarrow$ `MLService.Predict` $\rightarrow$ Flask `/predict` (or `ExecuteControlledFallback`) $\rightarrow$ returns 5-tuple `(category, sentiment, priority, categoryConf, sentimentConf)`.

**6. Real-Life Example:** If Flask is restarted while a user is chatting, `MLService` catches the connection refused error and falls back to keyword rules so the chat still replies without a 500 error.

**7. Viva Questions:**
1. *Why do you need `[JsonPropertyName("category_confidence")]` on `MLResponse`?* Python follows `snake_case` JSON conventions while C# uses `PascalCase` properties.
2. *What is the timeout configured on `MLService`?* 10 seconds (`TimeSpan.FromSeconds(10)`).
3. *Why does `MLService` hardcode `http://127.0.0.1:5001/predict` instead of reading `MLApi:BaseUrl` from `appsettings.json`?* Currently `ML_ENDPOINT` is a `const string`, which works locally—a good point to refactor to `IConfiguration` for Docker/cloud deployment.

**8. Possible Follow-up:** *What happens if Flask returns HTTP 500?* `response.IsSuccessStatusCode` is `false`, triggering `ExecuteControlledFallback`.

---

## 7. `MongoService.cs`

**1. File Name and Location:** `SPT/dotnet-api/SupportAPI/Services/MongoService.cs`

**2. Purpose:** Data access layer for MongoDB (`SupportDB`), managing `Tickets`, `Chats`, and `ChatSessions` collections plus startup index creation.

**3. Important Code:**
```csharp
public async Task<Ticket?> FindRecentDuplicateTicket(string email, string message, int windowSeconds = 15)
{
    var threshold = DateTime.UtcNow.AddSeconds(-windowSeconds);
    return await _tickets.Find(t => t.UserEmail == email && t.Message == message && t.CreatedAt >= threshold && t.Status == "Open")
                         .FirstOrDefaultAsync();
}
```
```csharp
var updateDef = Builders<ChatSession>.Update
    .Push(s => s.Messages, message)
    .Set(s => s.UpdatedAt, DateTime.UtcNow);
```

**4. Line-by-Line Explanation:**
- Connects via `MongoClient` to `SupportDB` and gets typed `IMongoCollection<T>` handles.
- `CreateIndexesAsync()` creates 5 indexes idempotently (`idx_sessions_email_updated`, `idx_chats_email_created`, `idx_tickets_created`, `idx_tickets_user_email`, `idx_tickets_status_created`).
- `FindRecentDuplicateTicket` prevents duplicate `"Open"` tickets from the same user/message within 15 seconds.
- `UpdateTicket` atomically updates `Status`, optional `Priority`, `AdminReply` (legacy), `ResolvedAt` (if Resolved/Closed), and `$push`es to `Messages`.

**5. Execution Flow:** Registered as a Singleton in `Program.cs`, called at startup for index creation and on every chat/session/ticket operation.

**6. Real-Life Example:** When an admin resolves a ticket and types a reply, `UpdateTicket` sets `Status = "Resolved"`, `ResolvedAt = DateTime.UtcNow`, and pushes the reply into `Messages` in one atomic MongoDB update.

**7. Viva Questions:**
1. *Why are indexes created with `CreateOneAsync` inside `try/catch` on startup?* It is idempotent (no-op if index exists) and non-blocking if MongoDB is temporarily offline at boot.
2. *Why store both `AdminReply` and `Messages` list in `Ticket`?* Backward compatibility with older UI code that read a single string while supporting full multi-turn threads.
3. *What does `Builders<ChatSession>.Update.Push` do?* Uses MongoDB's `$push` operator to append one message on the server without fetching and rewriting the whole document.

**8. Possible Follow-up:** *Why does `GetChatsByEmail` have `.Limit(50)`?* To bound memory and response size when a user has hundreds of historical chats.

---

## 8. `TicketController.cs`

**1. File Name and Location:** `SPT/dotnet-api/SupportAPI/Controllers/TicketController.cs`

**2. Purpose:** Exposes REST endpoints for ticket creation, listing, analytics aggregation, admin status/priority updates, and user follow-up replies.

**3. Important Code:**
```csharp
var duplicate = await _mongoService.FindRecentDuplicateTicket(ticket.UserEmail, ticket.Message);
if (duplicate != null)
    return Ok(new { message = "A ticket with identical details was recently submitted.", ticketId = duplicate.Id, isDuplicate = true });

await _mongoService.CreateTicket(ticket);
_ = Task.Run(() => _emailService.SendTicketCreatedEmailAsync(recipient, tId, subj, cat, prio));
```

**4. Line-by-Line Explanation:**
- `CreateTicket` (`POST api/ticket`): Sets defaults (`General`, `Medium`, `Open`), extracts email from JWT claims if missing, checks 15-second duplicate window, inserts into MongoDB, and fires off async email via `Task.Run`.
- `GetAnalytics` (`GET api/ticket/analytics`): Computes total/open/resolved/closed counts, priority counts, `byCategory` grouping, 7-day daily trend, and `avgResolutionHours`.
- `UpdateStatus` (`PUT api/ticket/{id}`): Updates ticket and triggers `SendTicketStatusUpdateEmailAsync`.
- `UpdatePriority` (`PATCH api/ticket/{id}/priority`): Validates `allowed = { "High", "Medium", "Low" }`.
- `UserReply` (`POST api/ticket/{id}/reply`): Appends user follow-up without changing ticket status.

**5. Execution Flow:** Triggered when a user escalates from `Chatbot.jsx` (`POST`), views history in `Dashboard.js`, or when an admin resolves/replies in `AdminDashboard.jsx` (`GET`, `PUT`, `PATCH`).

**6. Real-Life Example:** If a user double-clicks "No, escalate to human agent", the second request within 15 seconds returns `{ isDuplicate: true }` and avoids creating two identical tickets or sending two emails.

**7. Viva Questions:**
1. *Why use `_ = Task.Run(() => _emailService...)` for sending emails?* SMTP handshakes take 1–3 seconds; running it in the background lets the API return HTTP `200 OK` immediately without making the user wait.
2. *How is `avgResolutionHours` computed in `GetAnalytics`?* Average of `(t.ResolvedAt.Value - t.CreatedAt).TotalHours` across tickets with status `Resolved` or `Closed` and a non-null `ResolvedAt`.
3. *What authorization gap exists in `TicketController`?* It uses `[Authorize]` at class level, not `[Authorize(Roles = "Admin")]` on admin-only actions like `UpdateStatus` or `UpdatePriority`.

**8. Possible Follow-up:** *What happens if the server shuts down mid-`Task.Run`?* Background `Task.Run` emails can be lost; production systems use an outbox/message queue (like Hangfire or RabbitMQ).

---

## 9. `ChatSessionController.cs`

**1. File Name and Location:** `SPT/dotnet-api/SupportAPI/Controllers/ChatSessionController.cs`

**2. Purpose:** Manages multi-turn conversation sessions (`ChatSessions` collection) for the ChatGPT-style history sidebar (`ChatSidebar.jsx`).

**3. Important Code:**
```csharp
private bool CanAccess(ChatSession session)
{
    if (User.IsInRole("Admin")) return true;
    return string.Equals(session.UserEmail, CurrentEmail, StringComparison.OrdinalIgnoreCase);
}
```
```csharp
string? newTitle = null;
if (req.From == "user" && session.Messages.Count == 0)
    newTitle = req.Text.Length > 60 ? req.Text[..60] + "…" : req.Text;
```

**4. Line-by-Line Explanation:**
- `GetSessions` (`GET api/chatsession`): Returns lightweight session metadata (`id`, `title`, `createdAt`, `updatedAt`, `lastCategory`, `lastSentiment`, `lastPriority`, `messageCount`) without sending the entire message history array.
- `CanAccess`: Enforces ownership—only the session owner or an Admin can read, append to, or delete a session (returns `403 Forbid` otherwise).
- `AppendMessage`: Automatically names the session from the user's first message (truncated at 60 characters).

**5. Execution Flow:** When `Chatbot.jsx` sends its first message in a new chat, it calls `POST /api/chatsession`, then `POST /api/chatsession/{id}/message` for both user and bot turns.

**6. Real-Life Example:** A customer opens the sidebar, sees `"My payment failed and money was deducted…"` tagged with `Billing` / `😠 Negative` / `● High`, and clicks it to reload the full conversation.

**7. Viva Questions:**
1. *Why does `GET /api/chatsession` strip out the full `Messages` array?* To keep the sidebar list payload tiny and fast when a user has dozens of long conversations.
2. *What HTTP status code does `GetSession` return if user A requests user B's session ID?* `403 Forbidden` via `return Forbid();`.
3. *Where does `CurrentEmail` come from?* Extracted from the authenticated JWT's `ClaimTypes.Email`, `"email"`, or `User.Identity.Name` claim.

**8. Possible Follow-up:** *Why are messages persisted via `/api/chatsession/{id}/message` separately from `POST /api/chat`?* It decouples ML/LLM inference latency from sidebar persistence, though a unified endpoint could reduce HTTP round-trips.

---

## 10. `EmailService.cs`

**1. File Name and Location:** `SPT/dotnet-api/SupportAPI/Services/EmailService.cs`

**2. Purpose:** Sends branded HTML confirmation and status-update emails to customers via Gmail SMTP (`smtp.gmail.com:587`).

**3. Important Code:**
```csharp
if (string.IsNullOrWhiteSpace(appPassword) || appPassword.Contains("YOUR_") || appPassword.Length < 8)
{
    _logger.LogWarning("[EmailService] Gmail 16-character App Password not set in appsettings.json. Skipping email to {Email}", toEmail);
    return false;
}
using var client = new SmtpClient(host, port)
{
    Credentials = new NetworkCredential(senderEmail, cleanPassword),
    EnableSsl = enableSsl,
    Timeout = 15000
};
await client.SendMailAsync(message);
```

**4. Line-by-Line Explanation:**
- Reads SMTP settings (`Host`, `Port`, `EnableSsl`, `SenderEmail`, `AppPassword`) from `IConfiguration`.
- Safely aborts with a warning log (`return false`) if `AppPassword` is still a placeholder (`YOUR_SMTP_APP_PASSWORD_HERE`), preventing crashes in local development.
- Uses SSL/STARTTLS on port `587` with a 15-second timeout and sends HTML templates (`SendTicketCreatedEmailAsync`, `SendTicketStatusUpdateEmailAsync`).

**5. Execution Flow:** Invoked asynchronously via `Task.Run` from `TicketController` whenever a ticket is created or updated by an admin.

**6. Real-Life Example:** When an admin resolves a ticket and writes *"Full refund initiated"*, `EmailService` sends an HTML email containing the ticket ID, status badge, priority, and agent reply.

**7. Viva Questions:**
1. *Why does Gmail require a 16-character App Password instead of your normal Gmail password?* Google disabled less-secure password access; App Passwords bypass 2FA securely per application.
2. *What happens if SMTP fails or `AppPassword` isn't configured?* `EmailService` catches the exception or detects the placeholder, logs it, and returns `false` without breaking ticket creation.
3. *Why use `using var client` and `using var message`?* To dispose unmanaged network sockets and mail resources deterministically.

**8. Possible Follow-up:** *Why is `System.Net.Mail.SmtpClient` considered legacy in modern .NET?* Microsoft recommends `MailKit` for newer production apps, though `SmtpClient` works fine for academic/demo SMTP integration.

---

## 11. Python `app.py` (Startup, Data Loading & Flask Endpoints)

**1. File Name and Location:** `SPT/ML_API/app.py`

**2. Purpose:** Flask microservice on port `5001` that loads/trains the Category and Sentiment pipelines on startup and exposes `/health`, `/predict`, `/metrics`, and `/retrain`.

**3. Important Code:**
```python
app = Flask(__name__)
CORS(app)

sent_texts, sent_labels = load_sentiment_data()
sentiment_pipeline = load_or_train(sent_texts, sent_labels, SENTIMENT_MODEL_PATH, "Sentiment")

cat_texts, cat_labels = load_category_data()
category_pipeline = load_or_train(cat_texts, cat_labels, CATEGORY_MODEL_PATH, "Category")
```

**4. Line-by-Line Explanation:**
- Enables `CORS(app)` and loads/trains both models **once** at module startup (not per request!).
- `load_sentiment_data()` merges Amazon reviews, Twitter train/val, priority-mapped tickets, and Hinglish/English synthetic samples (`24,328` rows).
- `load_category_data()` merges synthetic examples (`246`), customer tickets (`8,000` enriched with product names), and IT Helpdesk (`5,000`), then deduplicates down to `13,239` unique rows.
- `load_or_train()` loads `.pkl` via `joblib.load()` if cached on disk, otherwise trains and saves.

**5. Execution Flow:** On `python app.py`, models load in ~2 seconds into RAM, then Werkzeug serves HTTP endpoints on `0.0.0.0:5001`.

**6. Real-Life Example:** Calling `GET http://127.0.0.1:5001/health` returns `{"status": "ok", "categories": [...], "sentiments": [...]}`.

**7. Viva Questions:**
1. *Why load `.pkl` files at startup instead of inside `/predict`?* Loading megabyte pickle files from disk on every request would add huge latency; keeping them in global RAM enables < 5 ms inference.
2. *What does `POST /retrain` do?* Deletes `category_model.pkl` and `sentiment_model.pkl` and retrains both pipelines from the CSV datasets.
3. *Why does `compute_heldout_metrics()` cache `_cached_metrics` in memory?* Computing 15% split evaluations across 4 benchmarks on the first `/metrics` call takes ~10–20 seconds; caching makes subsequent `/metrics` calls respond in < 5 ms.

**8. Possible Follow-up:** *Is Flask's built-in `app.run()` safe for high-traffic production?* No—the startup banner warns it is a development server; in production we would run `app` behind Gunicorn or Waitress.

---

## 12. TF-IDF Implementation (`build_pipeline` in `app.py`)

**1. File Name and Location:** `SPT/ML_API/app.py` (`build_pipeline()`, lines 687–695)

**2. Purpose:** Converts variable-length cleaned customer text into fixed-dimension numerical sparse vectors capturing unigrams, bigrams, and trigrams.

**3. Important Code:**
```python
("tfidf", TfidfVectorizer(
    max_features=40000,
    ngram_range=(1, 3),      # unigrams + bigrams + trigrams for multi-word signals
    sublinear_tf=True,
    min_df=1,                # min_df=1 so synthetic single-instance phrases are captured
    analyzer="word",
))
```

**4. Line-by-Line Explanation:**
- `max_features=40000`: Caps vocabulary at the top 40,000 terms by corpus frequency to control memory.
- `ngram_range=(1, 3)`: Extracts 1-word, 2-word, and 3-word phrases (e.g., `"not"`, `"not received"`, `"order not received"`).
- `sublinear_tf=True`: Applies $1 + \ln(\text{tf})$ so repeated words don't dominate.
- `min_df=1`: Keeps even single-occurrence synthetic phrases in the vocabulary.

**5. Execution Flow:** Inside the Scikit-Learn `Pipeline`, `tfidf.fit_transform(fit_X)` learns the vocabulary during training, and `tfidf.transform([cleaned])` converts live messages during `/predict`.

**6. Real-Life Example:** In `"payment not working"`, `"working"` alone looks neutral/positive, but the bigram `"not working"` gets a strong weight toward `Negative` / `Technical` or `Billing`.

**7. Viva Questions:**
1. *Why use a Scikit-Learn `Pipeline` instead of separate vectorizer and classifier variables?* `Pipeline` bundles preprocessing (`tfidf`) and estimator (`clf`) into one `.pkl` file, preventing train-test vocabulary mismatch.
2. *Why `ngram_range=(1, 3)` instead of `(1, 1)`?* Phrases like `"charged twice"` or `"where is my"` carry intent that individual words lose.
3. *Why `sublinear_tf=True`?* Dampens repeated words in angry complaints.

**8. Possible Follow-up:** *What happens to words during `/predict` that were never seen in training?* `TfidfVectorizer` ignores out-of-vocabulary (OOV) tokens, which is why our regex guardrails in `get_operational_category` are essential as a backup.

---

## 13. Logistic Regression Training (`train_model` in `app.py`)

**1. File Name and Location:** `SPT/ML_API/app.py` (lines 697–737)

**2. Purpose:** Splits cleaned data without leakage, augments minority training classes safely, fits balanced multi-class Logistic Regression, evaluates on the held-out 15% test split, and serializes `.pkl`.

**3. Important Code:**
```python
X_train, X_test, y_train, y_test = train_test_split(
    texts, labels, test_size=0.15, random_state=42, stratify=labels
)
if name == "Category":
    train_df = pd.DataFrame({"text": X_train, "category": y_train})
    train_frames = [train_df]
    for cat in ["Shipping", "Promo", "General"]:
        sub = train_df[train_df["category"] == cat]
        if len(sub) > 0:
            reps = min(5, int(200 / len(sub)))
            train_frames.append(pd.concat([sub] * reps, ignore_index=True))
    aug_train_df = pd.concat(train_frames, ignore_index=True)
    fit_X, fit_y = aug_train_df["text"], aug_train_df["category"]
```

**4. Line-by-Line Explanation:**
- `stratify=labels`: Ensures 85% train / 15% test keeps the exact same percentage of all classes.
- Train-only oversampling: Duplicates minority training examples (`Shipping`, `Promo`, `General`) *only* inside `X_train` so zero leakage touches `X_test`.
- `LogisticRegression(max_iter=2000, C=5.0, solver="lbfgs", class_weight="balanced")`: Trains with L2 regularization (`C=5.0`), balanced class weights, and L-BFGS optimization.
- `joblib.dump(pipeline, model_path)`: Saves trained pipeline to `.pkl`.

**5. Execution Flow:** Runs only if `.pkl` is missing or when `POST /retrain` is called.

**6. Real-Life Example:** Because `Customer Support Tickets` has thousands of `Technical`/`Returns` rows and very few `Promo` rows, `class_weight="balanced"` + train-only oversampling keeps `Promo` recall high (`0.90` on the independent benchmark).

**7. Viva Questions:**
1. *Why do oversampling after `train_test_split` instead of before?* Oversampling before splitting leaks duplicate rows into the test set, causing fake 100% F1 scores (which happened in Phase 2.2!).
2. *What does `random_state=42` guarantee?* Reproducibility—every run produces the exact same 85/15 split and weight initialization.
3. *Why `solver="lbfgs"`?* L-BFGS converges reliably and quickly for multinomial (Softmax) Logistic Regression with L2 penalties.

**8. Possible Follow-up:** *What happens if `max_iter` is too small (e.g., 100)?* `lbfgs` may fail to converge on 40,000 features; setting `max_iter=2000` prevents premature stopping.

---

## 14. Hybrid Prediction Logic (`get_operational_category` & `/predict` in `app.py`)

**1. File Name and Location:** `SPT/ML_API/app.py` (lines 892–933 and 1247–1318)

**2. Purpose:** Combines raw ML probability predictions with regex domain anchors, confidence thresholds, urgency overrides, and short-message guards to produce production-safe predictions.

**3. Important Code:**
```python
if conf >= 0.60:
    if raw_cat == "Technical" and matches:
        non_tech = [c for c in matches if c != "Technical"]
        if non_tech:
            return non_tech[0], 0.88
    return raw_cat, conf
if conf >= 0.50:
    if raw_cat in matches:
        return raw_cat, conf
    if raw_cat in ("Technical", "General") and matches:
        domain_matches = [c for c in matches if c in ("Billing", "Returns", "Shipping", "Promo", "Account", "Product")]
        if domain_matches:
            return domain_matches[0], 0.87
    if matches:
        return list(matches.keys())[0], 0.85
    return raw_cat, conf
if matches:
    return list(matches.keys())[0], 0.85
return "General", conf
```

**4. Line-by-Line Explanation:**
- First checks `GREETING_PHRASES` or single-word messages $\rightarrow$ returns `General / Neutral / Low`.
- Runs `predict_with_confidence` on both ML models.
- `get_operational_category`: If ML `conf >= 0.60`, trusts ML unless IT Helpdesk bias mislabeled a clear e-commerce query as `Technical`. If `< 0.50` and no regex matches, falls back safely to `"General"`.
- Sentiment rules: Threshold `< 0.50` $\rightarrow$ `Neutral`; `URGENCY_PHRASES` $\rightarrow$ `Negative (0.90)`; `NEGATIVE_SIGNAL_WORDS` (>4 words) $\rightarrow$ `Negative (0.80)`; `POSITIVE_PHRASES` $\rightarrow$ `Positive (0.88)`; short messages ($\le 4$ words) without negative/urgency signals $\rightarrow$ `Neutral` (prevents `"track order"` from being marked `Negative`).

**5. Execution Flow:** Executed on every `POST /predict` call from `MLService`.

**6. Real-Life Example:** Input `"paise kat gaye"` triggers the Hindi/Hinglish regex `\bpaise\s+(?:kat|cut)\s+gaye\b` $\rightarrow$ `Billing` even if the English CSV-trained TF-IDF model had low confidence!

**7. Viva Questions:**
1. *Why do we override `Technical` when `conf >= 0.60` if a non-Technical regex matches?* Because 5,000 rows in training came from an IT Helpdesk dataset, biasing the ML model toward `Technical`.
2. *What is the "short-message anti-Negative guard"?* Step 8 in `/predict`: messages $\le 4$ words with no negative or urgency words cannot stay `Negative`, preventing neutral queries like `"order status"` from triggering urgent escalations.
3. *Why use word-boundary regex (`\b...\b`) in `REFINED_CATEGORY_PATTERNS`?* To prevent false substring matches (e.g., `"in order to"` matching `"order"`).

**8. Possible Follow-up:** *Why does this drop accuracy on the Kaggle held-out test set while improving the Independent Benchmark?* Kaggle IT logs lack e-commerce regexes and get routed to `General` as safe abstentions, whereas real e-commerce queries in the Independent Benchmark gain +17.50 percentage points.

---

## 15. Priority Calculation (`PRIORITY_MAP` & `GetSmartPriority`)

**1. File Name and Location:**  
- `SPT/ML_API/app.py` (`PRIORITY_MAP` / `derive_priority`, lines 938–971)  
- `SPT/dotnet-api/SupportAPI/Controllers/ChatController.cs` (`GetSmartPriority`, lines 233–256)

**2. Purpose:** Computes operational urgency (`Low`, `Medium`, `High`, or `Critical` in .NET fallback) using **both** Category and Sentiment.

**3. Important Code:**
```python
PRIORITY_MAP = {
    ("Billing",   "Negative"): "High",
    ("Account",   "Negative"): "High",
    ("Shipping",  "Negative"): "High",
    ("Returns",   "Negative"): "High",
    ("Technical", "Negative"): "High",
    ("Billing",   "Neutral"):  "Medium",
    ("Promo",     "Negative"): "Medium",
    ("Product",   "Negative"): "Low",
    ("General",   "Negative"): "Medium",
    ...
}
def derive_priority(category: str, sentiment: str) -> str:
    return PRIORITY_MAP.get((category, sentiment), "Medium")
```

**4. Line-by-Line Explanation:**
- Looks up the `(category, sentiment)` tuple in `PRIORITY_MAP` (defaults to `"Medium"`).
- `ChatController.Chat()` prefers `mlPriority` returned by Flask (`!string.IsNullOrWhiteSpace(mlPriority) ? mlPriority : GetSmartPriority(sentiment, category)`).

**5. Execution Flow:** Runs at Step 9 of `/predict` in Python (and as backup in `ChatController` / `MLService` fallback).

**6. Real-Life Example:** `"Where is my order?"` (`Shipping`, `Neutral`) $\rightarrow$ `Medium` priority; `"My order hasn't arrived for 2 weeks!"` (`Shipping`, `Negative` via urgency phrase) $\rightarrow$ `High` priority.

**7. Viva Questions:**
1. *Why isn't priority based on Sentiment alone?* A customer angry about product color specifications (`Product + Negative`) is less urgent than a customer with unauthorized billing charges (`Billing + Negative`).
2. *What is the difference between `app.py` `PRIORITY_MAP` and `ChatController.GetSmartPriority`?* `app.py` uses `High/Medium/Low`, whereas `GetSmartPriority` and `MLService` fallback assign `"Critical"` to Negative Billing/Account.
3. *Can an admin change the priority later?* Yes, via `PATCH /api/ticket/{id}/priority` (`High`, `Medium`, `Low`).

**8. Possible Follow-up:** *If an admin changes priority in `AdminDashboard`, does it affect `PRIORITY_MAP`?* No, it updates only that ticket document in MongoDB.

---

## 16. `canonical_evaluator.py`

**1. File Name and Location:** `SPT/ML_API/canonical_evaluator.py`

**2. Purpose:** Single source-of-truth evaluation engine used across all splits and benchmarks (`app.py /metrics` and `run_phase233_audit.py`), enforcing 9 mathematical assertions so no metric can be miscalculated or fabricated.

**3. Important Code:**
```python
cm = confusion_matrix(y_true, y_pred, labels=labels)
row_sums = cm.sum(axis=1)
col_sums = cm.sum(axis=0)
cm_trace = int(np.trace(cm))
accuracy = cm_trace / float(N)
...
assert sum(support_list) == N
assert int(col_sums.sum()) == N
assert abs(accuracy - (cm_trace / float(N))) < 1e-9
assert abs(macro_f1 - (sum(f1_list) / float(K))) < 1e-9
assert abs(weighted_f1 - manual_wf1) < 1e-9
assert abs(micro_f1 - accuracy) < 1e-9
```

**4. Line-by-Line Explanation:**
- Builds the $K \times K$ confusion matrix with explicit canonical label order.
- Computes Accuracy from `np.trace(cm) / N` and per-class Precision, Recall, F1, Support, TP, FP, FN.
- Computes Macro-F1 (unweighted mean of all $K$ F1s) and Weighted-F1 (support-weighted mean).
- Runs 9 `assert` checks verifying row sums, column sums, trace equality, and unrounded float agreement within $10^{-9}$.

**5. Execution Flow:** Imported by `app.py` (for `GET /metrics`) and `run_phase233_audit.py` (which outputs `evaluation_audit_results.json`).

**6. Real-Life Example:** During Phase 2.3.3, this script exposed that an older report draft had pasted mismatched support counts whose F1s didn't match the stored arrays, ensuring every published table now sums exactly.

**7. Viva Questions:**
1. *Why assert `abs(macro_f1 - (sum(f1_list) / K)) < 1e-9` on unrounded values?* Rounding intermediate per-class F1s to 4 decimals before averaging introduces small rounding drift; checking full precision guarantees exact math.
2. *Why does `micro_f1 == accuracy`?* Because in single-label multi-class classification, total $TP = \text{Trace}(C)$ and total $TP + FP = TP + FN = N$.
3. *What does `assertions_passed: True` in `evaluation_audit_results.json` prove?* All 9 mathematical consistency invariants held on that evaluation run.

**8. Possible Follow-up:** *Does `canonical_evaluator.py` prevent data leakage by itself?* No—it verifies metric math; leakage prevention happens in `load_category_data()` before splitting.

---

## 17. React `App.js` (and Route Guards)

**1. File Name and Location:** `SPT/Frontend/login-app/src/App.js`, `ProtectedRoute.jsx`, `AdminRoute.jsx`

**2. Purpose:** Configures React Router v7 routes and enforces client-side authentication and role-based route protection.

**3. Important Code:**
```jsx
function RootRedirect() {
  if (!isAuthenticated()) return <Login />;
  const user = getUser();
  return user?.role === "Admin"
    ? <Navigate to="/admin" replace />
    : <Navigate to="/dashboard" replace />;
}
```
```jsx
<Route path="/dashboard" element={<ProtectedRoute><Dashboard /></ProtectedRoute>} />
<Route path="/admin" element={<AdminRoute><AdminDashboard /></AdminRoute>} />
```

**4. Line-by-Line Explanation:**
- `RootRedirect`: Shows `<Login />` if no token exists in `localStorage`; otherwise redirects `Admin` to `/admin` and `User` to `/dashboard`.
- `ProtectedRoute`: Checks `isAuthenticated()` (`!!localStorage.getItem("token")`).
- `AdminRoute`: Checks both `isAuthenticated()` and `user?.role === "Admin"`, redirecting non-admins to `/dashboard`.

**5. Execution Flow:** Runs whenever the user visits `/` or changes routes in the SPA.

**6. Real-Life Example:** If a logged-in customer manually types `http://localhost:3000/admin` in the URL bar, `AdminRoute` immediately redirects them back to `/dashboard`.

**7. Viva Questions:**
1. *Why use `<Navigate to="/dashboard" replace />`?* `replace` replaces the browser history entry so clicking the Back button doesn't loop back to the blocked route.
2. *Is `AdminRoute` alone enough to secure admin data?* No! Anyone can edit `localStorage` in DevTools; real security requires backend `[Authorize(Roles = "Admin")]` enforcement.
3. *Which package provides `<Router>`, `<Routes>`, and `<Route>`?* `react-router-dom` (`^7.14.1` in `package.json`).

**8. Possible Follow-up:** *Where is `<GoogleOAuthProvider>` mounted?* In `index.js` wrapping `<App />` so `<GoogleLogin />` works inside `Login.jsx` and `Register.jsx`.

---

## 18. `Chatbot.jsx`

**1. File Name and Location:** `SPT/Frontend/login-app/src/components/Chatbot.jsx`

**2. Purpose:** Renders the interactive chat UI, quick-action chips, safe markdown formatting, ML badge pills (Category, Sentiment, Priority + confidence %), and manual ticket escalation.

**3. Important Code:**
```jsx
let sid = sessionId;
if (!sid) {
  const s = await chatSessionAPI.create();
  sid = s.id;
  setSessionId(sid);
  if (onSessionCreated) onSessionCreated(sid);
}
if (sid) chatSessionAPI.appendMessage(sid, { from: "user", text }).catch(() => {});
const data = await chatAPI.sendMessage(text, user?.email || "guest@portal.com", sid);
```
```jsx
const threadHistory = messages.slice(0, msgIndex + 1).map(m => ({
  sender: m.from === "bot" ? "admin" : "user",
  text: m.text,
  sentAt: m.timestamp ? new Date(m.timestamp) : new Date(),
}));
await ticketAPI.create(ticketData);
```

**4. Line-by-Line Explanation:**
- `renderFormattedMessage`: Parses bold (`**...**`), inline code (`` `...` ``), and bullet/numbered lists into safe React elements **without** `dangerouslySetInnerHTML` (prevents XSS!).
- `sendCustomMessage`: Appends user bubble optimistically, creates a MongoDB session if none is active, persists user turn, calls `POST /api/chat`, appends bot bubble with ML metadata, and persists bot turn.
- `handleSatisfaction`: When user clicks *"No, escalate to human agent"*, packages the full conversation transcript up to that point (`threadHistory`) and calls `ticketAPI.create()`.

**5. Execution Flow:** Mounted inside `Dashboard.js` alongside `ChatSidebar.jsx`.

**6. Real-Life Example:** A customer clicks the `"💳 Payment / Refund"` quick chip, receives an AI reply tagged `Billing 95% · Negative · High Priority`, isn't satisfied, clicks `👎 No, escalate to human agent`, and gets an instant ticket confirmation with the full chat transcript attached.

**7. Viva Questions:**
1. *Why did you write `renderFormattedMessage` instead of using `dangerouslySetInnerHTML`?* To prevent Cross-Site Scripting (XSS) if an LLM response contains raw HTML/script tags.
2. *When is the satisfaction feedback box hidden?* When `msg.meta.isGreeting` is true, `msg.meta.ticketCreated` is true, or the user already clicked feedback (`msg.feedbackGiven`).
3. *Why does `handleSatisfaction` search backwards for `customerQuery`?* To populate `ticket.message` with the user's real problem statement, not the bot's reply.

**8. Possible Follow-up:** *Notice line 296 maps `m.from === "bot"` to `sender: "admin"` in `threadHistory`. Why?* Because `TicketMessage.Sender` in `Ticket.cs` only styles `"admin"` vs `"user"` bubbles, and `AdminDashboard.jsx` displays `"🛠️ Support Agent / AI Resolution"` for `"admin"` messages.

---

## 19. `AdminDashboard.jsx`

**1. File Name and Location:** `SPT/Frontend/login-app/src/components/AdminDashboard.jsx`

**2. Purpose:** Admin control center for viewing all tickets, filtering/sorting by category/priority/sentiment/search, inspecting full conversation transcripts in a modal, applying 1-click resolution templates, and updating ticket status/priority.

**3. Important Code:**
```jsx
const stats = {
  total:    tickets.length,
  open:     tickets.filter(t => t.status === "Open").length,
  resolved: tickets.filter(t => t.status === "Resolved").length,
  high:     tickets.filter(t => t.priority === "High").length,
};

await ticketAPI.updateStatus(ticketId, modalStatus, text);
if (modalPriority && modalPriority !== inspectTicket.priority) {
  await ticketAPI.updatePriority(ticketId, modalPriority);
}
```

**4. Line-by-Line Explanation:**
- `useEffect` fetches all tickets once on mount via `ticketAPI.getAll()`.
- Computes 4 KPI cards (`total`, `open`, `resolved`, `high`) directly from the `tickets` array.
- Multi-criteria client-side filter pipeline filters by tab (`overview`, `all`, `open`, `resolved`), `filterCat`, `filterPri`, `filterSent`, search text, and sorts by date or priority.
- Provides both inline `Quick Reply` panels and a full **Inspection Modal** with 5 `RESOLUTION_TEMPLATES` (e.g., Full Refund, Replacement Dispatched, Logistics Escalated).

**5. Execution Flow:** Admin logs in $\rightarrow$ redirected to `/admin` $\rightarrow$ clicks a ticket $\rightarrow$ reads full customer problem + AI diagnosis + transcript $\rightarrow$ selects template + sets status `"Resolved"` $\rightarrow$ calls `PUT /api/ticket/{id}` (which also emails the customer).

**6. Real-Life Example:** An admin filters `Priority = High` + `Sentiment = Negative`, opens a damaged-product ticket, clicks `"📦 Replacement Dispatched"`, and submits resolution in two clicks.

**7. Viva Questions:**
1. *Why do quick-action buttons inside a ticket card call `onClick={e => e.stopPropagation()}`?* Because the outer ticket card has `onClick={() => onInspect(ticket)}`; without `stopPropagation()`, clicking "Resolve" or "Quick Reply" would also open the inspection modal.
2. *Does `AdminDashboard.jsx` call `GET /api/ticket/analytics` or ML `/metrics`?* Currently no—it computes KPI stats client-side from `ticketAPI.getAll()`, though the backend analytics endpoints are ready to be wired up.
3. *How are `id` vs `_id` handled?* `ticket.id?.toString() || ticket._id?.toString()` safely handles .NET camelCase serialization (`id`) as well as raw Mongo `_id`.

**8. Possible Follow-up:** *What happens if a ticket has `priority = "Critical"` from `MLService` fallback?* Look closely at line 185 (`t.priority === "High"`) and line 444 (`["All", "High", "Medium", "Low"]`): `"Critical"` isn't in the Admin filter dropdown yet—an honest UI consistency detail to improve!

---

## 20. `api.js`

**1. File Name and Location:** `SPT/Frontend/login-app/src/services/api.js`

**2. Purpose:** Centralized HTTP client for the React frontend that wraps `fetch`, manages JWT/user storage in `localStorage`, handles 401 session expiry, and groups endpoints into `authAPI`, `chatAPI`, `chatSessionAPI`, and `ticketAPI`.

**3. Important Code:**
```javascript
const BASE_URL = "http://localhost:5273/api";

const apiFetch = async (endpoint, options = {}) => {
  const token = getToken();
  const headers = {
    "Content-Type": "application/json",
    ...(token && { Authorization: `Bearer ${token}` }),
    ...options.headers,
  };
  let response = await fetch(`${BASE_URL}${endpoint}`, { ...options, headers });
  const data = await response.json().catch(() => ({}));
  if (!response.ok) {
    if (response.status === 401) {
      localStorage.removeItem("token");
      localStorage.removeItem("user");
      window.location.href = "/";
      throw new Error("Session expired. Redirecting to login…");
    }
    throw new Error(errMsg);
  }
  return data;
};
```

**4. Line-by-Line Explanation:**
- Sets `BASE_URL` to `http://localhost:5273/api`.
- Automatically injects `Authorization: Bearer <token>` if `localStorage.getItem("token")` exists.
- Wraps `fetch` in `try/catch` to give a clear message if the .NET server on port 5273 is offline.
- Automatically logs out and redirects to `/` if the backend returns `401 Unauthorized` (expired/invalid JWT).

**5. Execution Flow:** Every React component imports `authAPI`, `chatAPI`, `chatSessionAPI`, or `ticketAPI` instead of calling raw `fetch`, ensuring uniform auth headers and error handling.

**6. Real-Life Example:** If a user's 7-day JWT expires and they try sending a chat message, `apiFetch` intercepts the `401`, clears `localStorage`, and sends them back to the login screen cleanly.

**7. Viva Questions:**
1. *Why centralize API calls in `apiFetch`?* Avoids repeating `BASE_URL`, `Content-Type`, JWT header injection, and `401` handling across 8+ components.
2. *Why use `response.json().catch(() => ({}))`?* Prevents JSON parse crashes if the server returns an empty body (e.g., `401` or `403` with no JSON body).
3. *What is the security trade-off of storing JWT in `localStorage`?* Convenient for SPAs, but accessible to JavaScript if an XSS vulnerability exists; `HttpOnly` cookies are safer in production.

**8. Possible Follow-up:** *Why didn't you use Axios?* Native `fetch` wrapped in `apiFetch` achieves the exact same token injection and 401 interception with zero extra npm dependency.
