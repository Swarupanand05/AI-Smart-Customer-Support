# AI-CARE: Five Complete Mock Viva Rounds & Interactive Practice Format

This guide provides **5 complete mock viva rounds (25 Q&As each = 125 questions)** plus an interactive practice protocol for self-testing or peer mock interviews.

---

## Interactive Practice Format (How to Practice with a Partner or AI)

### Rules for Interactive Mock Viva
1. **Examiner asks ONE question at a time** from the chosen round (without showing the answer).
2. **Candidate answers out loud in 30–60 seconds** using plain English, connecting theory to actual AI-CARE files/functions.
3. **Examiner evaluates on a 10-point rubric**:
   - **Core Concept Accuracy (4 pts):** Is the technical explanation factually right?
   - **AI-CARE Code Grounding (3 pts):** Did the candidate name the real file, class, endpoint, or metric?
   - **Honesty & Trade-off Awareness (2 pts):** Did they avoid fake claims (e.g., 91.99% accuracy) and explain limitations/fallbacks?
   - **Clarity & Confidence (1 pt):** Concise, structured, 30–60s delivery.
4. **Examiner gives feedback:** Lists missing points, assigns marks out of 10, then moves to the next question.

---

## Round 1 – Basic Viva (Project Introduction, Objectives, Features & Architecture)

1. **Q1. What is the full name and meaning of AI-CARE?**  
   **A:** AI-CARE stands for *AI-Driven Customer Assistance and Real-Time Escalation Framework for Smart Customer Support*. It automates routine queries via FAQ/LLM chat while classifying category, sentiment, and priority for human ticket escalation.
2. **Q2. What real-world problem does AI-CARE solve?**  
   **A:** Traditional helpdesks force human agents to read every message, answer repetitive order/refund questions, and manually triage angry complaints. AI-CARE resolves common queries automatically and pre-triages escalated tickets.
3. **Q3. Why did you choose this project for your final-year capstone?**  
   **A:** Customer support combines full-stack web engineering, real-time REST microservices, dual database design, NLP/Machine Learning, and LLM integration into one practical enterprise problem.
4. **Q4. What are the main objectives of AI-CARE?**  
   **A:** (1) Instant self-service resolution via FAQs and LLMs, (2) automated 8-category and 3-sentiment classification, (3) sentiment+category priority scoring, (4) multi-turn context tracking, and (5) threaded ticket management with email alerts.
5. **Q5. How is AI-CARE different from a normal rule-based chatbot?**  
   **A:** A normal chatbot only matches fixed `if-else` rules and forgets context. AI-CARE combines Scikit-Learn ML classification, regex guardrails, multi-turn session memory in MongoDB, Groq/Gemini LLM fallback, and structured ticket escalation.
6. **Q6. Who are the intended users of the system?**  
   **A:** Two primary roles: **Customers** (`Role = "User"` on `/dashboard`) who chat, track sessions, and escalate/reply to tickets; and **Support Admins** (`Role = "Admin"` on `/admin`) who filter, inspect, reply to, and resolve tickets.
7. **Q7. What are the major modules of AI-CARE?**  
   **A:** (1) Auth & Role Management (`AuthController`, `JwtService`), (2) Multi-turn Chatbot (`Chatbot.jsx`, `ChatController`, `AIService`), (3) ML Classification Service (`ML_API/app.py`, `MLService`), (4) Session History (`ChatSessionController`, `ChatSidebar`), and (5) Ticketing & Notifications (`TicketController`, `AdminDashboard`, `EmailService`).
8. **Q8. What technologies are used in the frontend, backend, and ML layer?**  
   **A:** Frontend: React 19 (`react-router-dom` v7) on port `3000`; Backend: ASP.NET Core 10 Web API on port `5273`; ML Microservice: Python Flask + Scikit-Learn on port `5001`.
9. **Q9. Which databases are used and why?**  
   **A:** SQL Server LocalDB (via EF Core) for structured user accounts/auth, and MongoDB (`SupportDB`) for flexible document storage of `ChatSessions`, `Chats`, and `Tickets`.
10. **Q10. What are the 8 support categories predicted by AI-CARE?**  
    **A:** `Account`, `Billing`, `General`, `Product`, `Promo`, `Returns`, `Shipping`, and `Technical`.
11. **Q11. What are the 3 sentiment classes predicted by AI-CARE?**  
    **A:** `Positive`, `Neutral`, and `Negative`.
12. **Q12. How does a customer escalate a chat to a human agent?**  
    **A:** Under every non-greeting bot reply in `Chatbot.jsx`, clicking **"👎 No, escalate to human agent"** packages the conversation thread and calls `POST /api/ticket`.
13. **Q13. Does the chatbot remember previous turns in the same conversation?**  
    **A:** Yes. `ChatController` loads the `ChatSession` from MongoDB, passes up to 6 prior turns to the LLM, and inherits `previousCategory`/`previousPriority` for short follow-ups or Order IDs.
14. **Q14. What external cloud services does AI-CARE integrate with?**  
    **A:** Groq API (primary LLM), Google Gemini API (secondary LLM), Google OAuth 2.0 (sign-in), and Gmail SMTP (ticket emails).
15. **Q15. What happens if Groq and Gemini API keys are not configured?**  
    **A:** `AIService.GetReply` still answers 30+ FAQs, and `GetContextualDiagnosticFallback` provides structured category- and sentiment-aware offline responses.
16. **Q16. What is the role of Artificial Intelligence vs. Machine Learning in your project?**  
    **A:** ML specifically handles supervised Category and Sentiment classification (`category_model.pkl`, `sentiment_model.pkl`), while AI encompasses the broader system—ML + regex guardrails + FAQ matching + generative LLMs.
17. **Q17. Explain the architecture diagram in 30 seconds.**  
    **A:** React (`:3000`) sends JWT-authenticated REST calls to ASP.NET Core (`:5273`), which talks to LocalDB for auth, MongoDB for sessions/tickets, Python Flask (`:5001`) for ML predictions, and Groq/Gemini/Gmail externally.
18. **Q18. How does the Admin Dashboard help support agents?**  
    **A:** It shows ticket stats, filters by category/priority/sentiment/search, sorts by newest/oldest/priority, opens an inspection modal with AI diagnosis + full transcript, and provides 5 one-click resolution templates.
19. **Q19. What quick-action chips exist in the Chatbot UI?**  
    **A:** Track Order, Payment / Refund, Return / Replace, Damaged Item, and Offers & Deals (`QUICK_ACTIONS` in `Chatbot.jsx`).
20. **Q20. Can users communicate in languages other than English?**  
    **A:** Yes. `clean_text` preserves Unicode, `app.py` includes Hinglish/Hindi patterns (`paise kat gaye`, `रिफंड`), `ChatController` recognizes Hindi/Spanish/French greetings, and `AIService`'s system prompt instructs the LLM to reply in the user's exact language.
21. **Q21. What is the default Admin login in the code?**  
    **A:** `admin@support.com` / `Admin@123` (hardcoded in `AuthController.cs` for demo convenience).
22. **Q22. What happens when a user registers a new account?**  
    **A:** `AuthController.Register` saves the user in LocalDB with `Role = "User"` and immediately returns a JWT for zero-latency auto-login.
23. **Q23. How are tickets updated once resolved?**  
    **A:** Admin submits a status/reply via `PUT /api/ticket/{id}`; `MongoService` sets `Status`, `ResolvedAt`, `AdminReply`, pushes to `Messages`, and `EmailService` notifies the user.
24. **Q24. Can a customer reply back on an existing ticket?**  
    **A:** Yes, from the Ticket History tab in `Dashboard.js`, which calls `POST /api/ticket/{id}/reply`.
25. **Q25. What are the main limitations of AI-CARE?**  
    **A:** No live Order/Payment OMS database integration, unused backend analytics/metrics UI charts in `AdminDashboard.jsx`, unsalted SHA-256 password hashing, and dev-mode hardcoded admin/config secrets.

---

## Round 2 – Coding Viva (React, C#, ASP.NET Core & Python Code)

1. **Q1. Where is CORS configured in the backend, and why is it needed?**  
   **A:** In `Program.cs`, `AddCors("AllowReactApp")` allows `http://localhost:3000`, and `app.UseCors("AllowReactApp")` runs before `UseAuthentication` so browser requests from port `3000` to `5273` are permitted.
2. **Q2. Explain the Dependency Injection lifetimes in `Program.cs`.**  
   **A:** `MongoService` and `EmailService` are `Singleton`, `AIService` and `JwtService` are `Scoped`, and `MLService` is registered with `AddHttpClient<MLService>()` (typed HttpClient).
3. **Q3. Walk through `AuthController.Login` when a normal user logs in.**  
   **A:** Checks non-empty input $\rightarrow$ skips Admin shortcut $\rightarrow$ hashes password via `PasswordHasher.Hash` $\rightarrow$ queries `_context.Users.AsNoTracking()` asynchronously $\rightarrow$ returns `401` if null or `200 OK` with JWT from `_jwtService.GenerateToken(user)`.
4. **Q4. How does `JwtService.GenerateToken` construct the token?**  
   **A:** Creates `ClaimTypes.Name` (`user.Email`) and `ClaimTypes.Role` (`user.Role`), signs with `SymmetricSecurityKey` from `Jwt:Key` using `SecurityAlgorithms.HmacSha256`, sets 7-day expiry, and writes the compact JWT string.
5. **Q5. Explain what happens in `ChatController.Chat` before calling `MLService`.**  
   **A:** Validates non-empty message, resolves email from request or JWT claims, checks `IsCasualGreeting`, fetches `ChatSession` from MongoDB to extract `previousCategory`, `previousPriority`, `lastUserQuery`, and up to 6 prior turns, and detects Order IDs or short follow-ups.
6. **Q6. Show how `ChatController` detects an Order ID.**  
   **A:** Uses regex `\b(OD|ORD|ORDER)[-_#]?\d+\b`, `^\d{5,14}$`, or short strings (`< 30` chars) containing 5–14 digits.
7. **Q7. How does `AIService.Contains` avoid matching `"hi"` inside `"shipping"`?**  
   **A:** For keywords with `k.Length <= 3`, it uses `Regex.IsMatch(message, $@"\b{Regex.Escape(k)}\b", IgnoreCase)` instead of plain substring `.Contains()`.
8. **Q8. Explain the exact provider chain inside `AIService.GetAIReply`.**  
   **A:** Calls `TryGroqModels` (4 models) $\rightarrow$ if null/empty, calls `TryGeminiModels` (7 models) $\rightarrow$ if null/empty, calls `GetContextualDiagnosticFallback(userMessage, category, sentiment)`.
9. **Q9. What does `MLService.Predict` do if Flask on port `5001` is stopped?**  
   **A:** Catches the `HttpRequestException` or 10-second `TaskCanceledException` and calls `ExecuteControlledFallback(message, contextCategory, contextPriority)`.
10. **Q10. How does `MongoService.UpdateTicket` handle both old and new UI formats?**  
    **A:** It updates `AdminReply` (legacy single string) AND uses `Builders<Ticket>.Update.Push(t => t.Messages, msg)` to append to the conversation thread array.
11. **Q11. Explain `FindRecentDuplicateTicket` in `MongoService.cs`.**  
    **A:** Computes `threshold = DateTime.UtcNow.AddSeconds(-15)` and queries `_tickets` for matching `UserEmail`, `Message`, `CreatedAt >= threshold`, and `Status == "Open"`.
12. **Q12. How does `TicketController.CreateTicket` send confirmation emails without slowing the API response?**  
    **A:** It wraps `_emailService.SendTicketCreatedEmailAsync(...)` in `_ = Task.Run(...)` after saving the ticket to MongoDB.
13. **Q13. How does `ChatSessionController` auto-name new sessions?**  
    **A:** In `AppendMessage`, if `req.From == "user" && session.Messages.Count == 0`, it sets `newTitle` to the first 60 characters of `req.Text`.
14. **Q14. How does `ChatSessionController.CanAccess` enforce authorization?**  
    **A:** Returns `true` if `User.IsInRole("Admin")` or `session.UserEmail` matches `CurrentEmail` (case-insensitive); otherwise controllers return `Forbid()` (`403`).
15. **Q15. Explain `predict_with_confidence` in `ML_API/app.py`.**  
    **A:** Cleans text via `clean_text(text)`, calls `pipeline.predict_proba([cleaned])[0]`, finds `best_idx = int(np.argmax(proba))`, and returns `(pipeline.classes_[best_idx], round(float(proba[best_idx]), 4))`.
16. **Q16. What does `POST /retrain` in `app.py` execute?**  
    **A:** Deletes `category_model.pkl` and `sentiment_model.pkl`, reloads datasets, calls `train_model()` for both, updates global pipelines, and returns JSON status.
17. **Q17. How does `api.js` attach JWTs and handle `401` responses?**  
    **A:** `apiFetch` reads `getToken()` from `localStorage`, sets `Authorization: Bearer ${token}`, and on `response.status === 401`, removes `token`/`user` and redirects `window.location.href = "/"`.
18. **Q18. Explain `RootRedirect`, `ProtectedRoute`, and `AdminRoute` in React.**  
    **A:** `RootRedirect` renders `Login` if unauthenticated or navigates by role; `ProtectedRoute` requires `isAuthenticated()`; `AdminRoute` additionally requires `user?.role === "Admin"`.
19. **Q19. How does `Chatbot.jsx` prevent XSS when rendering markdown bold/lists from LLMs?**  
    **A:** `renderFormattedMessage` parses lines and inline `**bold**` / `` `code` `` into safe JSX elements (`<strong>`, `<code>`, `<ul>`, `<ol>`, `<p>`) instead of using `dangerouslySetInnerHTML`.
20. **Q20. Explain how `Chatbot.jsx` builds `ticketData` when the user clicks "No, escalate to human agent".**  
    **A:** Finds the preceding user query (`customerQuery`), maps `messages.slice(0, msgIndex + 1)` into `threadHistory`, attaches `category`, `priority`, `sentiment` from `msgObj.meta`, and calls `ticketAPI.create(ticketData)`.
21. **Q21. How does `ChatSidebar.jsx` group conversations?**  
    **A:** `groupByDate(sessions)` buckets `updatedAt` timestamps into `Today`, `Yesterday`, `This Week`, and `Older`, filtering out empty groups.
22. **Q22. How does `AdminDashboard.jsx` filter and sort tickets?**  
    **A:** Filters by active tab (`all`/`open`/`resolved`), category, priority, sentiment, and search query on `message`/`userEmail`, then sorts by `newest`, `oldest`, `priHigh`, or `priLow`.
23. **Q23. Why does `AdminDashboard.jsx` use `e.stopPropagation()` on `.admin-ticket-footer` and `.reply-panel`?**  
    **A:** Prevents clicks on footer buttons or the inline reply textarea from bubbling up to the card's `onClick={() => onInspect(ticket)}` handler.
24. **Q24. Explain `AppDbContext.OnModelCreating` in `Data/AppDbContext.cs`.**  
    **A:** Configures a unique index on `User.Email` (`modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique()`) for fast lookups and duplicate prevention.
25. **Q25. What does `EmailService.SendEmailAsync` do if `Smtp:AppPassword` is still `"YOUR_SMTP_APP_PASSWORD_HERE"`?**  
    **A:** Detects `"YOUR_"`, logs a warning via `ILogger`, and returns `false` gracefully without throwing an unhandled exception.

---

## Round 3 – Machine Learning Viva (Algorithms, TF-IDF, LogReg, Sentiment, Formulas & Evaluation)

1. **Q1. Why is `TfidfVectorizer` better than Bag-of-Words (CountVectorizer) for support tickets?**  
   **A:** CountVectorizer treats frequent filler words (`"the"`, `"my"`, `"please"`) as equally important as domain terms (`"refund"`, `"upi"`), whereas IDF downweights common words across the corpus.
2. **Q2. What is `sublinear_tf=True` mathematically?**  
   **A:** Replaces raw term frequency $f_{t,d}$ with $1 + \ln(f_{t,d})$ for $f_{t,d} > 0$, dampening repetition effects.
3. **Q3. Why did you set `ngram_range=(1, 3)` and `max_features=40000`?**  
   **A:** Captures single keywords (`"refund"`), two-word negations (`"not delivered"`), and three-word intent phrases (`"charged me twice"`), capped at the top 40,000 features.
4. **Q4. Explain the Softmax formula used by multi-class Logistic Regression.**  
   **A:** $P(Y=k|\mathbf{x}) = \frac{e^{z_k}}{\sum_{j=1}^K e^{z_j}}$ where $z_k = \mathbf{w}_k^T \mathbf{x} + b_k$; outputs sum to 1 across all $K$ classes.
5. **Q5. What is `argmax` and how is confidence computed?**  
   **A:** `np.argmax(proba)` selects the index with maximum Softmax probability, and that maximum probability (e.g., `0.8732`) is returned as `category_confidence` / `sentiment_confidence`.
6. **Q6. What does `class_weight="balanced"` do mathematically?**  
   **A:** Weights each class $k$ inversely proportional to its frequency: $w_k = \frac{N}{K \cdot N_k}$, preventing majority classes like `Technical` from dominating loss.
7. **Q7. What does `C=5.0` mean in `LogisticRegression`?**  
   **A:** `C` is the inverse of L2 regularization strength ($\lambda = 1/C = 0.2$). Higher `C` reduces penalty on large weights so specific domain n-grams have stronger influence.
8. **Q8. Which optimization algorithm trains the Logistic Regression weights?**  
   **A:** `solver="lbfgs"` (Limited-memory BFGS), a quasi-Newton method suitable for multi-class cross-entropy with L2 regularization, with `max_iter=2000`.
9. **Q9. What datasets train the Category model?**  
   **A:** Synthetic domain examples (`246`), Kaggle `customer_support_tickets.csv` (`8,000` enriched with product names & subjects), and IT Helpdesk `all_tickets_processed_improved_v3.csv` (`5,000`), deduplicated to `13,239` unique rows.
10. **Q10. What datasets train the Sentiment model?**  
    **A:** Amazon Review Polarity `test.csv` (`8,000` balanced), Twitter training (`balanced`), Twitter validation, priority-mapped customer tickets (`3,000`), plus synthetic negative/neutral/positive & Hinglish examples (`24,328` total rows).
11. **Q11. How do you derive sentiment from `customer_support_tickets.csv` when it has no sentiment column?**  
    **A:** `load_sentiment_data()` maps `Ticket Priority`: `Critical`/`High` $\rightarrow$ `Negative`, `Medium` $\rightarrow$ `Neutral`, `Low` $\rightarrow$ `Positive`.
12. **Q12. What was data leakage in the old pipeline and how was it fixed?**  
    **A:** Repeating synthetic rows $4\times$ before `train_test_split` leaked `140` identical rows (`6.67%`) into test. Fixed by normalizing and deduplicating (`norm_key`) *before* splitting and applying minority oversampling *only* inside `X_train`.
13. **Q13. Why use `stratify=labels` in `train_test_split`?**  
    **A:** Guarantees minority classes (`General`, `Promo`, `Shipping`) appear in the same proportion in both the 85% train and 15% test sets.
14. **Q14. What are the 3 confidence bands in `get_operational_category()`?**  
    **A:** High (`>= 0.60`), Moderate (`0.50 <= conf < 0.60`), and Low (`< 0.50`).
15. **Q15. Explain all 5 sentiment post-processing steps in `/predict`.**  
    **A:** (1) Greeting/1-word bypass $\rightarrow$ Neutral, (2) confidence `< 0.50` $\rightarrow$ Neutral, (3) `URGENCY_PHRASES` $\rightarrow$ Negative (`0.90`), (4) `NEGATIVE_SIGNAL_WORDS` (>4 words) $\rightarrow$ Negative (`0.80`), (5) `POSITIVE_PHRASES` $\rightarrow$ Positive (`0.88`), (6) $\le 4$-word anti-Negative guard $\rightarrow$ Neutral.
16. **Q16. Write the formulas for Precision, Recall, and F1-Score.**  
    **A:** $\text{Precision} = \frac{TP}{TP+FP}$, $\text{Recall} = \frac{TP}{TP+FN}$, $F1 = \frac{2PR}{P+R}$.
17. **Q17. What is the difference between Macro-F1 and Weighted-F1?**  
    **A:** Macro-F1 averages per-class F1 equally ($\frac{1}{K}\sum F1_k$); Weighted-F1 weights each class by its support ($\sum \frac{N_k}{N} F1_k$).
18. **Q18. Why is Micro-F1 equal to Accuracy in `canonical_evaluator.py`?**  
    **A:** In single-label multi-class classification, every error is both one FP and one FN, so $\text{Micro-P} = \text{Micro-R} = \text{Micro-F1} = \frac{\text{Trace}(C)}{N} = \text{Accuracy}$.
19. **Q19. What are the verified Sentiment Held-Out metrics ($N=3,650$)?**  
    **A:** Accuracy = `75.10%` (`0.7510`), Macro-F1 = `0.7414`, Weighted-F1 = `0.7521` (Negative F1 `0.7718`, Neutral F1 `0.6802`, Positive F1 `0.7723`).
20. **Q20. What are the verified Clean Held-Out Category metrics ($N=1,986$)?**  
    **A:** Raw ML Accuracy = `53.47%` (`1,062 / 1,986`, Macro-F1 `0.4469`); Operational Pipeline Accuracy = `43.00%` (`854 / 1,986`, Macro-F1 `0.4327`).
21. **Q21. What are the verified Independent Benchmark metrics ($N=160$)?**  
    **A:** Raw ML Accuracy = `43.75%` (`70/160`, Macro-F1 `0.4414`); Operational Pipeline Accuracy = `61.25%` (`98/160`, Macro-F1 `0.6322`), a `+17.50` percentage-point improvement.
22. **Q22. On the Independent Benchmark, which category performed best and which was weakest?**  
    **A:** Best: `Promo` (`F1 = 0.9474`, `Precision = 1.0000`, `Recall = 0.9000`). Lowest F1: `General` (`0.3871`) because `30` low-confidence queries from other classes safely fell back into `General`.
23. **Q23. What does `clean_text` do to emojis, URLs, and Hindi text?**  
    **A:** Strips `http...`/`www...` URLs and `@mentions`, strips punctuation via `[^\w\s]` with `re.UNICODE` (preserving Unicode/Devanagari letters), and collapses whitespace.
24. **Q24. Why does `resolve_category` in `load_category_data` have a fixed priority order?**  
    **A:** When 5 duplicate texts had conflicting labels across CSVs, `resolve_category` picks deterministically (`Returns > Technical > Billing > Product > Shipping > Account > Promo > General`) so deduplication is reproducible.
25. **Q25. What 9 mathematical assertions does `canonical_evaluator.py` enforce?**  
    **A:** Sum of supports = $N$; sum of pred counts = $N$; row sums = supports; col sums = pred counts; accuracy = trace/$N$; trace = manual matches; Macro-F1 = mean($F1_i$); Weighted-F1 = support-weighted mean; Micro-F1 = accuracy.

---

## Round 4 – Advanced Technical Viva (Security, APIs, Databases, Performance & Failure Handling)

1. **Q1. Explain how JWT Bearer middleware validates tokens in `Program.cs`.**  
   **A:** Reads `Authorization: Bearer <token>`, verifies expiration (`ValidateLifetime = true`) and HMAC-SHA256 signature (`ValidateIssuerSigningKey = true`) against `Jwt:Key`.
2. **Q2. Why are `ValidateIssuer` and `ValidateAudience` set to `false` in `Program.cs`?**  
   **A:** Because `JwtService` omits `issuer` and `audience` claims; in production we would set explicit issuer/audience values and validate both.
3. **Q3. Identify 4 real security vulnerabilities in the current codebase and how to fix them.**  
   **A:** (1) Unsalted SHA-256 in `PasswordHasher.cs` $\rightarrow$ switch to BCrypt/PBKDF2; (2) Hardcoded Admin in `AuthController.cs` $\rightarrow$ seed DB user; (3) Missing `[Authorize(Roles="Admin")]` on `TicketController` $\rightarrow$ add role attributes & server-side user email filtering; (4) `localStorage` JWT + secrets in `appsettings.json` $\rightarrow$ `HttpOnly` cookies + Secret Manager/env vars.
4. **Q4. Explain the MongoDB indexes created by `MongoService.CreateIndexesAsync()`.**  
   **A:** Compound indexes `ChatSessions(UserEmail ASC, UpdatedAt DESC)`, `Chats(UserEmail ASC, CreatedAt DESC)`, `Tickets(Status ASC, CreatedAt DESC)`, and single indexes `Tickets(CreatedAt DESC)`, `Tickets(UserEmail ASC)`.
5. **Q5. Why does `idx_sessions_email_updated` put `UserEmail` first and `UpdatedAt DESC` second?**  
   **A:** Follows the ESR (Equality, Sort, Range) rule: `GetSessions` filters by exact `UserEmail` and sorts newest first by `UpdatedAt`, enabling an index-backed scan without an in-memory sort.
6. **Q6. Compare ACID in SQL Server vs. document atomicity in MongoDB in AI-CARE.**  
   **A:** SQL Server guarantees multi-row/table ACID transactions for `Users` registration; MongoDB guarantees single-document atomicity, which makes `$push`ing a `TicketMessage` into a `Ticket` document atomic without locks across tables.
7. **Q7. How does `GoogleLogin` in `AuthController.cs` prevent spoofed Google tokens?**  
   **A:** Calls `GoogleJsonWebSignature.ValidateAsync(req.Credential, settings)` with `Audience = new[] { googleClientId }`, cryptographically verifying the RS256 signature against Google's public certificates.
8. **Q8. What happens if MongoDB is stopped while `.NET SupportAPI` is running?**  
   **A:** `Program.cs` catches startup index errors as warnings; `ChatController.SaveChat` logs DB failure and still returns the AI reply; however `TicketController` and `ChatSessionController` calls will throw `500` until MongoDB recovers.
9. **Q9. What happens if SQL Server LocalDB is stopped when a user logs in?**  
   **A:** Hardcoded Admin login still works (doesn't touch LocalDB), while regular user login/register catches the EF Core exception and returns `500` with `"Database error. Please verify LocalDB/SQL Server is running."`.
10. **Q10. How does `AIService` protect against Cloudflare blocking Groq requests?**  
    **A:** `Program.cs` configures `GroqClient` with `client.DefaultRequestHeaders.Add("User-Agent", "SupportAPI/1.0")` specifically to prevent Cloudflare error 1010 blocks.
11. **Q11. Why does `TryGroqModels` try 4 different models in a loop?**  
    **A:** If one model is rate-limited (`429`), deprecated, or temporarily unavailable, it automatically fails over to the next model in the priority list before falling back to Gemini.
12. **Q12. How does `ChatController` keep LLM token costs and latency bounded?**  
    **A:** (1) Resolves common queries in `AIService.GetReply` ($0$ tokens), (2) caps history to `.TakeLast(6)` turns, and (3) sets `max_tokens = 300` on Groq.
13. **Q13. Explain the difference between `PUT /api/ticket/{id}` and `PATCH /api/ticket/{id}/priority`.**  
    **A:** `PUT` updates status, optional admin reply (pushing to `Messages` + setting `ResolvedAt`), and triggers an email; `PATCH` updates only the `Priority` field (`High`/`Medium`/`Low`).
14. **Q14. Why does `MLService` use `HttpClient` injected via DI (`AddHttpClient<MLService>`)?**  
    **A:** `IHttpClientFactory` manages underlying `HttpMessageHandler` lifetimes, avoiding DNS staleness and socket exhaustion (`TIME_WAIT`) under load.
15. **Q15. How is duplicate ticket submission prevented, and what are its limits?**  
    **A:** `FindRecentDuplicateTicket` checks identical `UserEmail`, `Message`, `Status == "Open"`, within `15` seconds. Limitation: slightly reworded duplicates or submissions >15s apart still create new tickets.
16. **Q16. Why are `DateTime.UtcNow` timestamps used in MongoDB instead of `DateTime.Now`?**  
    **A:** UTC avoids timezone mismatches between server, database, and browser clients (`new Date(msg.sentAt).toLocaleString()` converts UTC cleanly to the user's local timezone).
17. **Q17. How do you ensure `/metrics` in Flask doesn't recompute 15% test predictions on every call?**  
    **A:** `compute_heldout_metrics()` stores the dictionary in module-level `_cached_metrics`, returning it immediately after the first computation.
18. **Q18. What happens if `POST /retrain` runs while `_cached_metrics` already holds old scores?**  
    **A:** Good catch! Looking at `app.py` line 1322, `retrain()` updates the pipelines but does **not** reset `_cached_metrics = None`—a real code edge case we should fix by adding `global _cached_metrics; _cached_metrics = None` inside `retrain()`.
19. **Q19. How does React handle a network failure if the .NET server is down?**  
    **A:** `apiFetch` catches the `fetch` error and throws `"Cannot connect to server. Is the .NET API running on port 5273?"`, which `Chatbot.jsx` renders as a warning bot bubble.
20. **Q20. Why does `App.js` use `BrowserRouter` instead of `HashRouter`?**  
    **A:** `BrowserRouter` provides clean URLs (`/dashboard`, `/admin`) using the HTML5 History API; in production Nginx/IIS must fallback unknown paths to `index.html`.
21. **Q21. Explain how `Ticket.Id` maps to MongoDB `_id`.**  
    **A:** `[BsonId]`, `[BsonRepresentation(BsonType.ObjectId)]`, `[BsonIgnoreIfNull]`, `[BsonIgnoreIfDefault]` allow C# `string? Id` to serialize cleanly as MongoDB `ObjectId` on insert and JSON `id` in API responses.
22. **Q22. How does `CORS` restrict origins, and how must it change for production?**  
    **A:** Currently `WithOrigins("http://localhost:3000")` only allows local React; production must configure the deployed HTTPS frontend domain via `appsettings.json` / environment variables.
23. **Q23. What happens if `req.Email` is omitted when calling `POST /api/chat`?**  
    **A:** `ChatController` safely reads the email from JWT claims (`ClaimTypes.Email`, `"email"`, or `User.Identity.Name`) before defaulting to `"guest@portal.com"`.
24. **Q24. How would you add rate limiting to protect Groq/Gemini API quotas?**  
    **A:** Use ASP.NET Core's built-in `AddRateLimiter()` middleware (sliding window / token bucket per authenticated user email) on `/api/chat`.
25. **Q25. How do the 3 services communicate locally on Windows?**  
    **A:** React (`:3000`) $\xrightarrow{\text{HTTP REST}}$ ASP.NET Core (`:5273`) $\xrightarrow{\text{HTTP POST}}$ Flask (`:5001`), launched via `run_project.ps1` or `run_project.bat`.

---

## Round 5 – Tough External Viva (Tricky Questions, Critical Evaluation, Limitations & Project Defence)

1. **Q1. Your research paper claims 91.99% category accuracy, 5 classes, and FastAPI—is your paper fake or mismatched?**  
   **A:** Neither—we are honest about the evolution. The paper draft reflected an earlier 5-class conceptual/reference table and listed FastAPI/React 18. In Phase 2.3.3 we audited the real 8-class Flask/React 19 codebase, removed 745 duplicate rows, eliminated test leakage, and verified **53.47%** (clean Kaggle/IT raw), **61.25%** (independent operational benchmark), and **75.10%** (sentiment) using `canonical_evaluator.py`.
2. **Q2. On your clean held-out test set ($N=1,986$), raw ML got 53.47% while your hybrid operational pipeline dropped to 43.00%! Doesn't that prove your rules made the model worse?**  
   **A:** No—on that specific Kaggle/IT dataset, raw stack traces lack e-commerce keywords, so our safety gate conservatively abstained 598 low-confidence queries into `General` (where true `General` count is only 2). On real e-commerce queries (`independent_benchmark.json`, $N=160$), the exact same operational rules boosted accuracy from **43.75%** to **61.25%** (+17.50 points).
3. **Q3. Why didn't you create a separate `"Unknown"` category instead of overloading `"General"`?**  
   **A:** Overloading `"General"` caused `General` precision on the independent benchmark to drop to `0.2857` (30 false positives) and hurt the Kaggle score. Separating `"NeedsManualReview"` from semantic `"General"` is one of our key documented architectural insights.
4. **Q4. You say `AdminDashboard.jsx` has ML metrics and analytics—show me where `AdminDashboard.jsx` calls `/metrics` or `/api/ticket/analytics`!**  
   **A:** Honestly, it doesn't yet! `TicketController` implements `GET /api/ticket/analytics` and `app.py` implements `GET /metrics`, and both work via API, but `AdminDashboard.jsx` currently computes its 4 stat cards client-side from `GET /api/ticket`. Wiring those two endpoints into dashboard charts is an immediate next step.
5. **Q5. `README.md` says duplicate ticket window is 30 minutes and `Billing + Positive = Medium`, but your code does 15 seconds and `Low`. Why?**  
   **A:** Good eye—`README.md` had outdated prose from earlier iterations. The actual executable truth in `MongoService.cs` is `windowSeconds = 15`, and `ML_API/app.py` `PRIORITY_MAP` maps `("Billing", "Positive")` to `"Low"`.
6. **Q6. Why does `ChatController` define `"Critical"` priority while `TicketController.UpdatePriority` rejects `"Critical"`?**  
   **A:** `TicketController.UpdatePriority` validates `allowed = { "High", "Medium", "Low" }`, and `AdminDashboard.jsx` only shows `High/Medium/Low` in dropdowns and KPI stats. Harmonizing `"Critical"` across Python, .NET, and React (or unifying on 3 levels) is a minor consistency fix we identified.
7. **Q7. If two different users submit the exact same ticket within 5 seconds, does your duplicate check block the second user?**  
   **A:** No—`FindRecentDuplicateTicket` filters by `t.UserEmail == email && t.Message == message`, so different users are never blocked from each other.
8. **Q8. If a customer types `"my payment failed"` vs `"payment failed"` 5 seconds later as two tickets, does duplicate check catch it?**  
   **A:** No, because it checks exact string equality `t.Message == message`. Semantic similarity (cosine similarity on TF-IDF) would catch near-duplicates in a future version.
9. **Q9. What happens if a customer writes `"My app crashed while checking my refund"`? Which category wins?**  
   **A:** Let's trace `get_operational_category`: both `Technical` (`crashed`) and `Billing` (`refund`) patterns could match; if ML predicted `Technical` with `>= 0.60`, `non_tech` extracts `Billing` and overrides `Technical` to `Billing` (`0.88`) so financial complaints aren't misrouted as pure IT bugs.
10. **Q10. Why does `Chatbot.jsx` map bot messages to `sender: "admin"` when creating a ticket transcript?**  
    **A:** In `Ticket.cs`, `TicketMessage.Sender` uses `"admin" | "user"`, and `AdminDashboard.jsx` renders `"admin"` as `"🛠️ Support Agent / AI Resolution"`. Adding a distinct `"bot"` sender style would make transcripts even clearer.
11. **Q11. Why did you use `min_df=1` in `TfidfVectorizer`? Doesn't that keep typos and noise?**  
    **A:** Yes, it keeps rare noise tokens (bounded by `max_features=40000`), which is a deliberate trade-off so single-occurrence phrases from our 246 synthetic domain examples aren't dropped; `C=5.0` L2 regularization controls overfitting.
12. **Q12. How do you know your 8-class Logistic Regression model isn't biased toward `Technical`?**  
    **A:** In fact, on the raw Independent Benchmark, raw ML **was** biased toward `Technical` (92 out of 160 predictions, precision `0.2174`!) due to the 5,000 IT Helpdesk rows. That is the exact reason we engineered the non-technical override inside `get_operational_category`, raising `Technical` precision from `0.2174` to `0.4211` and overall accuracy from `43.75%` to `61.25%`.
13. **Q13. If an attacker reads `appsettings.json` on GitHub, what risks exist?**  
    **A:** `Jwt:Key` is hardcoded in `appsettings.json` (while Groq/Gemini/Google/SMTP currently use `YOUR_*_HERE` placeholders). For production, `Jwt:Key` and all API keys must be stored in environment variables or Azure Key Vault / AWS Secrets Manager, never committed to Git.
14. **Q14. Why does `GET /api/chat/health` appear in `README.md` when `ChatController.cs` has no `Health()` method?**  
    **A:** That's another doc mismatch: `ML_API/app.py` implements `GET /health` on port `5001`, while `ChatController.cs` only implements `POST /api/chat` and `GET /api/chat`.
15. **Q15. Is `provisional_benchmark.json` ($N=80$) a fair test of your model?**  
    **A:** No—we explicitly label it the *Development / Regression Benchmark* because it was inspected while tuning regex rules (yielding `81.25%`). That's why we created the separate untouched `independent_benchmark.json` ($N=160$) for honest evaluation (`61.25%`).
16. **Q16. Can `canonical_evaluator.py` be fooled if `y_true` and `y_pred` are passed in the wrong order?**  
    **A:** Accuracy wouldn't change, but Precision and Recall would swap! However, our `run_phase233_audit.py` passes `(y_true, y_pred)` explicitly and verifies `row_sums == support` for every class.
17. **Q17. What happens if a customer types a single-word angry message like `"Worst!"` or `"Broken"`?**  
    **A:** Look at `/predict` line 1262 in `app.py`: `len(msg_low.split()) <= 1` triggers Step 1 (greeting bypass) and returns `General / Neutral / Low`! That's a real edge case in the code—single-word complaints should be checked against `NEGATIVE_SIGNAL_WORDS` before the 1-word bypass.
18. **Q18. Why does `ChatController.Chat` bypass `MLService` for short follow-ups like `"ok thanks"` vs `"what next"`?**  
    **A:** `"ok thanks"` matches `IsCasualGreeting` (`General / Neutral / Low`), while `"what next"` matches `isFollowUpPhrase` and inherits `previousCategory`/`previousPriority` from the active MongoDB session.
19. **Q19. How does `EmailService` format ticket IDs and subjects safely?**  
    **A:** `TicketController` truncates the message to 50 chars for the subject line and passes the MongoDB `ObjectId` string; `EmailService` skips sending cleanly if `AppPassword` isn't configured.
20. **Q20. What happens if the user is on `/dashboard`, creates a ticket, and switches to History?**  
    **A:** `Dashboard.js` has a `useEffect` watching `active`; switching to `"history"` triggers `fetchTickets()`, which calls `GET /api/ticket` and filters by `user?.email`.
21. **Q21. Why does `Register.jsx` return a JWT immediately instead of requiring email verification?**  
    **A:** For smooth academic/demo onboarding (`zero latency redirect`). For production, an email OTP / verification link should verify ownership before activating the account.
22. **Q22. How does your system handle a user who registers with email+password and later clicks "Sign in with Google" using the same email?**  
    **A:** `AuthController.GoogleLogin` finds the existing `User` by email, sets `IsGoogleUser = true`, updates `Picture`, saves, and issues a JWT—linking seamlessly!
23. **Q23. What if a Google OAuth user later tries email+password login?**  
    **A:** Their `Password` column is `null`, so `PasswordHasher.Hash(cleanPassword) == null` is false and they receive `401 Invalid email or password`.
24. **Q24. How would you test the entire project end-to-end automatically?**  
    **A:** Start ML (`5001`), .NET (`5273`), and MongoDB; verify `/health` and `/metrics`; register/login via `/api/auth`; test the 14 integration scenarios (greeting, billing, shipping, context inheritance, duplicate ticket prevention, 400 validation) and run `run_phase233_audit.py`.
25. **Q25. Summarize in one sentence why an external examiner should give AI-CARE full marks.**  
    **A:** AI-CARE is a genuinely working, multi-service React + .NET 10 + Flask + Dual-DB platform with hybrid ML classification, multi-turn context inheritance, graceful multi-provider fallbacks, and a mathematically audited, leakage-free evaluation pipeline (`canonical_evaluator.py`) where we know every line of code and every honest trade-off.
