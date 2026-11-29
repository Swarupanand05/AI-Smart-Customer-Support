# AI-CARE: External Viva Questions (High-Priority, Advanced & Tricky)

This guide focuses on the toughest questions an experienced external B.Tech examiner will ask after reading the source code, evaluation JSONs, and academic reports—including honest defenses and code-vs-documentation discrepancies.

---

## Part 1: Very Important – Must Prepare

### Q1. Why did you choose Logistic Regression instead of Random Forest or Deep Learning (BERT)?
- **Simple Meaning**: Logistic Regression is a fast linear classifier that works directly on high-dimensional word-frequency vectors without heavy CPU/GPU overhead.
- **How We Use It**: Our `TfidfVectorizer` produces up to `40,000` sparse features. Tree-based models like Random Forest struggle with 40,000 sparse text columns (slow training, large `.pkl` files, poor probability calibration on rare n-grams), and BERT requires GPU/hundreds of milliseconds per query. `LogisticRegression(C=5.0, class_weight="balanced", solver="lbfgs")` trains in seconds, serves `/predict` in milliseconds on CPU, and gives calibrated probabilities via Softmax for our `0.50`/`0.60` confidence gates.
- **Possible Follow-up**: *When would you switch to BERT?* When handling deep sarcasm or complex cross-sentence semantics where bag-of-ngrams fails, provided we have GPU hosting.

### Q2. Why use both SQL Server LocalDB and MongoDB instead of just one database?
- **Simple Meaning**: We matched the database type to the shape of the data—relational tables for fixed user accounts, document storage for growing chat/ticket threads.
- **How We Use It**:
  - **SQL Server LocalDB** (`AppDbContext.cs`) stores the `Users` table (`UserId`, `Email` unique index, `Password`, `Role`, `IsGoogleUser`) where strict schema and unique constraints matter.
  - **MongoDB** (`MongoService.cs`) stores `ChatSessions` (each document embeds a variable-length `List<SessionMessage>`), `Chats`, and `Tickets` (embedding `List<TicketMessage>` reply threads). Updating a chat or ticket thread is a single atomic `$push` operation without complex SQL joins.
- **Possible Follow-up**: *Could SQL Server JSON columns or PostgreSQL JSONB replace MongoDB?* Yes, in production consolidating onto one database like PostgreSQL (with relational tables + `JSONB`) reduces operational complexity.

### Q3. Why not use only an LLM (Groq/Gemini) for classification, sentiment, and response?
- **Simple Meaning**: Calling an external LLM for every single task is slower, costs money/rate-limits, can hallucinate category labels, and stops working offline.
- **How We Use It**:
  1. **Local ML (`app.py`)** classifies into the exact 8 closed-set categories and 3 sentiments in milliseconds at zero API cost and works even without internet.
  2. **In-Memory FAQ (`AIService.GetReply`)** handles common greetings, refund SLAs, and tracking questions instantly without calling Groq or Gemini.
  3. **Cloud LLMs (`TryGroqModels` / `TryGeminiModels`)** are invoked only for open-ended queries, already grounded with ML `category` and `sentiment` in the system prompt.
- **Possible Follow-up**: *What happens if Groq and Gemini both fail?* `AIService.GetContextualDiagnosticFallback` returns a deterministic, category- and sentiment-aware response so the user still gets structured guidance.

### Q4. How do you prevent LLM hallucinations in AI-CARE?
- **Simple Meaning**: We restrict when the LLM runs and tell it strictly what context to stick to.
- **How We Use It**:
  - Routine policy questions (refund timelines, UPI debits, DNR, GST invoices) bypass the LLM completely via `AIService.GetReply()` deterministic responses.
  - When the LLM is called, `AIService.GetAIReply()` injects the ML-verified `Category` and `Sentiment`, limits `temperature = 0.4`, caps `max_tokens = 300`, passes up to 6 prior turns (`conversationHistory.TakeLast(6)`), and instructs the model to stay concise (3–4 sentences).
  - For live order database lookups, we honestly acknowledge that AI-CARE does not yet connect to an external Order Management System (OMS) database, so order-ID replies reassure the customer and offer ticket escalation rather than inventing fake tracking statuses.
- **Possible Follow-up**: *If a customer enters a fake Order ID like `OD-99999`, will the LLM claim it found it?* Currently the system prompt tells the LLM to acknowledge the Order ID and confirm action initiation; connecting an OMS verification API before the prompt is a key future improvement.

### Q5. What happens if the Python ML API (port 5001) crashes or is stopped?
- **Simple Meaning**: The .NET backend catches the failure and switches to a built-in rule-based backup so chat stays online.
- **How We Use It**: In `MLService.Predict()`, the `HttpClient` has a 10-second timeout wrapped in `try/catch`. On non-200 status, `TaskCanceledException`, or connection error, it calls `ExecuteControlledFallback(message, contextCategory, contextPriority)`, which preserves the active session category or uses keyword checks to assign category, sentiment, and priority.
- **Possible Follow-up**: *What is the downside of the fallback?* It lacks TF-IDF statistical generalization and cannot evaluate `/metrics`, so monitoring `/health` is still essential.

---

## Part 2: Important – High Probability

### Q6. Can sentiment alone determine ticket priority?
- **Simple Meaning**: No—both *how angry* the customer is (sentiment) and *what is broken* (category) matter.
- **How We Use It**: Both `PRIORITY_MAP` in `app.py` and `GetSmartPriority()` in `ChatController.cs` take `(sentiment, category)` pairs. For example, a `Negative` `Billing` or `Account` issue (payment deducted twice / hacked account) becomes `High`/`Critical`, whereas a `Negative` `Product` or `Promo` query is `Low`/`Medium`, and a `Positive` `Billing` message ("thank you for the invoice") stays `Low`.
- **Possible Follow-up**: *Why is there a slight mismatch between `app.py` and `ChatController.cs` on `"Critical"`?* In `app.py`, `PRIORITY_MAP` outputs `High/Medium/Low`, whereas `ChatController.GetSmartPriority` and `MLService.ExecuteControlledFallback` define `"Critical"` for negative Billing/Account. Because `ChatController` prefers non-empty `mlPriority` from Flask, live ML responses return `"High"`, while fallback responses can return `"Critical"`.

### Q7. How do you prevent unauthorized access to user chats, sessions, and admin pages?
- **Simple Meaning**: We check JWT tokens on the backend and role checks on the frontend, though we have an important backend gap to be honest about.
- **How We Use It**:
  - **JWT Bearer Auth**: `ChatController`, `ChatSessionController`, and `TicketController` all have `[Authorize]`.
  - **Session Ownership (`ChatSessionController.CanAccess`)**: Verifies `User.IsInRole("Admin") || session.UserEmail == CurrentEmail`, returning `403 Forbid` if another user tries to read, append to, or delete someone else's session.
  - **Frontend Guards**: `ProtectedRoute.jsx` checks `isAuthenticated()` and `AdminRoute.jsx` checks `user?.role === "Admin"`.
- **Honest Gap**: `TicketController` only has class-level `[Authorize]` without `[Authorize(Roles = "Admin")]` on `GetTickets()` or `UpdateStatus()`, and `Dashboard.js` filters tickets by email on the client side. Adding `[Authorize(Roles = "Admin")]` and server-side email filtering for users is our top production security fix.

### Q8. What happens if two users (or the same user twice) submit the exact same ticket?
- **Simple Meaning**: Duplicate prevention stops accidental double-clicks by the same user within 15 seconds, while allowing two different users with the same problem to each get a ticket.
- **How We Use It**: In `TicketController.CreateTicket()`, `_mongoService.FindRecentDuplicateTicket(ticket.UserEmail, ticket.Message)` queries MongoDB for `t.UserEmail == email && t.Message == message && t.CreatedAt >= DateTime.UtcNow.AddSeconds(-15) && t.Status == "Open"`.
  - Same user, same message within 15s $\rightarrow$ returns existing `ticketId` with `isDuplicate: true` (no new document, no duplicate email).
  - Different users (`UserEmail` differs) $\rightarrow$ both get their own separate tickets!
- **Possible Follow-up**: *What if the same user submits the same message 20 seconds later?* A new ticket is created because `windowSeconds = 15` (note: `README.md` mentions 30 minutes, which is a documentation mismatch with the 15-second code constant).

### Q9. How does multi-turn conversation context work?
- **Simple Meaning**: If a user already told the bot their issue (e.g., `"I want to return my shoes"`) and then just sends `"OD-492019"` or `"What next?"`, the system remembers the category instead of predicting `"General"`.
- **How We Use It**: `ChatController.Chat()` fetches the session from MongoDB, locates the last non-`General` bot `Category`/`Priority`, and checks if the new message is an Order ID (`\b(OD|ORD|ORDER)[-_#]?\d+\b` or 5–14 digits) or a short follow-up (`wordCount <= 4` or phrases like `"what next"`, `"next steps"`). If so, it inherits `previousCategory` & `previousPriority` and passes the last 6 messages (`conversationHistory`) to `AIService` so Groq/Gemini knows what `"that"` or `"OD-492019"` refers to.

---

## Part 3: Advanced – Technical Follow-ups

### Q10. Why is the operational pipeline accuracy (43.00%) LOWER than raw ML accuracy (53.47%) on the clean held-out dataset ($N=1,986$)?
- **Simple Meaning**: On noisy IT/Kaggle logs that lack e-commerce keywords, our safety rules intentionally choose to abstain into `General` rather than make risky automated guesses.
- **How We Use It**: `evaluation_audit_results.json` shows raw ML gets `1,062 / 1,986` (`53.47%`), while the operational pipeline gets `854 / 1,986` (`43.00%`). Why? Because `get_operational_category()` routes low-confidence queries (`< 0.50` with no regex match) to `General` (`598` predictions). In the Kaggle/IT test split, only `2` rows are labeled `General`, so those `598` safe abstentions count as misclassifications on that static test split—even though on the realistic 8-class e-commerce **Independent Benchmark ($N=160$)**, the exact same operational pipeline jumps from **43.75%** (raw ML) to **61.25%** (+17.50 percentage points)!
- **Possible Follow-up**: *How would you fix that metric penalty cleanly?* Add a separate `"NeedsManualReview"` / `"Unknown"` abstention label instead of overloading `"General"`.

### Q11. How do you justify the Independent Benchmark ($N=160$)?
- **Simple Meaning**: We built a balanced, untouched 160-query e-commerce test set (20 per class across all 8 categories) that was never used during training or regex tuning, and we explicitly disclose its limits.
- **How We Use It**: Unlike `provisional_benchmark.json` ($N=80$, used during rule iteration, where operational accuracy is `81.25%`), `independent_benchmark.json` ($N=160$) was kept separate from rule tuning and achieved **61.25% accuracy** and **0.6322 Macro-F1** vs. **43.75% / 0.4414** for raw ML. As documented in `README.md` and `app.py`, it is internally curated (not third-party certified) and is presented transparently alongside `canonical_evaluator.py` assertions.

### Q12. How would you scale AI-CARE to 50,000+ customer messages per month?
- **Simple Meaning**: Run multiple stateless instances behind a load balancer, replace Flask's dev server with Gunicorn/Waitress, add caching/queues, and move off LocalDB.
- **How We Use It**:
  1. **ML Service**: Replace `app.run()` (Flask dev server) with **Gunicorn + Uvicorn/WSGI workers** behind Nginx/container replicas (`category_model.pkl` is stateless and thread-safe for read-only inference).
  2. **Backend**: Run multiple stateless ASP.NET Core containers (JWT is already stateless!).
  3. **Caching & Queues**: Add **Redis** for frequent FAQ/session caching and **RabbitMQ/Azure Service Bus** for background SMTP emails instead of fire-and-forget `Task.Run(...)` inside `TicketController`.
  4. **Databases**: Migrate SQL Server LocalDB (single-machine file DB) to **Azure SQL / SQL Server / PostgreSQL**, and deploy **MongoDB Atlas** replica set.

---

## Part 4: Tricky Questions – Examiner May Try to Confuse Us

### Q13. "Your research paper says 91.99% category accuracy, 5 classes, and FastAPI—why does your code show 61.25% / 53.47%, 8 classes, and Flask?"
- **Honest, Confident Answer**:
  > "Sir/Ma'am, we want to be completely transparent. The earlier research paper draft cited a 5-class literature/prototype table (`91.99%`) and mentioned FastAPI and React 18. During our **Phase 2.3.3 Canonical Reconciliation Audit**, we audited the actual code in `SPT/ML_API/app.py`, discovered `140` leaked synthetic duplicate rows in an earlier test split, removed all duplicates (`13,984` → `13,239`), expanded to 8 e-commerce categories, and wrote `canonical_evaluator.py` with 9 mathematical assertions. The true, leakage-free numbers in the running code are **53.47%** raw ML on the noisy Kaggle/IT held-out split ($N=1,986$), **61.25%** operational accuracy on our balanced 8-class independent benchmark ($N=160$), and **75.10%** on the sentiment held-out split ($N=3,650$). The running backend ML service is **Flask** (`app.py`), and the frontend is **React 19** (`package.json`)."

### Q14. "What happens if an attacker opens `/api/ticket` using a normal Customer's JWT token in Postman?"
- **Honest Answer**:
  > "Currently, `TicketController` has `[Authorize]` at the class level, which verifies a valid JWT, but `GetTickets()` does not yet have `[Authorize(Roles = "Admin")]` or server-side filtering by `UserEmail`—`Dashboard.js` filters by email on the client side. We identified this during our security audit: to make it production-ready, we should add `[Authorize(Roles = "Admin")]` on `UpdateStatus`, `UpdatePriority`, and `GetAnalytics`, and filter `GetTickets()` by `CurrentEmail` whenever the caller is not in the `Admin` role."

### Q15. "Why are you using `SHA-256` without a salt in `PasswordHasher.cs`? Isn't that insecure?"
- **Honest Answer**:
  > "Yes, Sir/Ma'am. `PasswordHasher.cs` currently uses unsalted `SHA256.Create()`. While it prevents plaintext storage, unsalted SHA-256 is fast on GPUs and vulnerable to rainbow-table attacks if two users share the same password. For production, we should replace it with **BCrypt**, **Argon2id**, or ASP.NET Core's `PasswordHasher<User>` (PBKDF2 with per-user random salt and high iteration count)."

### Q16. "What is the biggest technical limitation of AI-CARE right now?"
- **Honest Answer**:
  1. **No Live OMS / Payment Gateway Integration**: The chatbot gives SLA guidance and acknowledges Order IDs via LLM prompt context, rather than querying a real Orders/Payments database.
  2. **Hardcoded Admin & Placeholder Secrets in Dev Config**: `AuthController.cs` has hardcoded `admin@support.com` / `Admin@123`, and `appsettings.json` stores secrets/placeholders (`Jwt:Key`, `Groq:ApiKey`, `Gemini:ApiKey`, `Smtp:AppPassword`) that must move to environment variables / Secret Manager in production.
  3. **Unused Analytics & Metrics UI**: `GET /api/ticket/analytics` and Flask `GET /metrics` are built and tested on the backend, but `AdminDashboard.jsx` currently computes basic ticket counts client-side rather than rendering charts from those two endpoints.
  4. **No Automated Retraining Trigger / Drift Detection**: `/retrain` exists as a manual endpoint, not an automated feedback loop from admin ticket corrections.

### Q17. "Why should an organization use AI-CARE instead of a traditional helpdesk?"
- **Answer**: Traditional helpdesks force human agents to read every message manually, assign categories/priorities by hand, and answer repetitive questions ("Where is my order?", "How do I get my GST invoice?"). AI-CARE filters repetitive inquiries through instant in-memory FAQs ($0$ LLM cost), pre-classifies non-FAQ issues across 8 categories + sentiment + priority before a ticket is ever opened, preserves multi-turn context across follow-ups, and gives admins a threaded resolution workspace with 1-click templates and automated email alerts.

### Q18. "What would you improve if given another 3 months?"
- **Answer**:
  1. Connect `AdminDashboard.jsx` to `GET /api/ticket/analytics` and `GET /metrics` with interactive charts.
  2. Add `[Authorize(Roles = "Admin")]`, BCrypt/PBKDF2 password hashing, HTTP-only cookie JWTs, and environment-variable secrets.
  3. Integrate a mock/real Order Management & Payment API so Order IDs (`OD-XXXXX`) return live tracking/refund status.
  4. Fine-tune a lightweight Transformer (e.g., DistilBERT) or active-learning retraining pipeline using admin-corrected ticket categories.
