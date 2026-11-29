# AI-CARE: Last-Day Quick Revision Sheet

> **Project Name:** AI-CARE – AI-Driven Customer Assistance and Real-Time Escalation Framework for Smart Customer Support  
> **Tech Stack (Verified from Code):** React 19 (`react-router-dom` v7) · ASP.NET Core 10 Web API · Python Flask + Scikit-Learn · SQL Server LocalDB (EF Core) · MongoDB · Groq API (Primary LLM) + Google Gemini API (Secondary LLM) + Gmail SMTP

---

## 1. 30-Second Viva Elevator Pitch (Memorize This)

> "Sir/Ma'am, our project **AI-CARE** is a three-service polyglot customer support platform built with **React 19**, **ASP.NET Core 10**, and **Python Flask**. When a customer sends a message, the .NET API Gateway authenticates the JWT, retrieves multi-turn session context from **MongoDB**, and calls our **Python Flask ML microservice** on port `5001`, which uses **TF-IDF (1–3 n-grams, 40,000 features) + Balanced Logistic Regression ($C=5.0$)** combined with regex domain guardrails to predict the **Category** (8 classes), **Sentiment** (3 classes), and **Priority**. Next, `AIService` checks our instant in-memory **FAQ matcher**; if no FAQ matches, it calls **Groq** (with **Google Gemini** and a local diagnostic fallback if unavailable) using the conversation history. If the user clicks *No, escalate to human agent*, a ticket is stored in **MongoDB** with 15-second duplicate protection and emailed via **Gmail SMTP**, while the Admin manages and resolves tickets in the Admin Dashboard."

---

## 2. Actual System Architecture Diagram (Verified from Repository)

```mermaid
flowchart TB
    User([Customer Browser]) -->|HTTP :3000| React[React 19 SPA<br/>Login / Register / Dashboard / Chatbot]
    Admin([Admin Browser]) -->|HTTP :3000| ReactAdmin[React 19 SPA<br/>AdminDashboard]

    React -->|REST + JWT Bearer<br/>http://localhost:5273/api| Gateway[ASP.NET Core 10 Web API<br/>Port 5273]
    ReactAdmin -->|REST + JWT Bearer<br/>http://localhost:5273/api| Gateway

    subgraph Backend ["ASP.NET Core 10 Backend (SPT/dotnet-api/SupportAPI)"]
        Gateway --> AuthC[AuthController]
        Gateway --> ChatC[ChatController]
        Gateway --> SessC[ChatSessionController]
        Gateway --> TickC[TicketController]
        ChatC --> MLSvc[MLService]
        ChatC --> AISvc[AIService]
        TickC --> EmailSvc[EmailService]
        AuthC --> JwtSvc[JwtService]
        ChatC --> MongoSvc[MongoService]
        SessC --> MongoSvc
        TickC --> MongoSvc
    end

    AuthC -->|EF Core 10| SQL[(SQL Server LocalDB<br/>AiCustomerSupport<br/>Users Table)]
    AuthC -->|Google.Apis.Auth| GOAuth[Google OAuth 2.0 Verification]
    MongoSvc -->|MongoDB.Driver| Mongo[(MongoDB<br/>SupportDB<br/>Tickets, Chats, ChatSessions)]
    MLSvc -->|POST http://127.0.0.1:5001/predict| Flask[Python Flask ML API<br/>Port 5001]
    AISvc -->|1. Instant Match| FAQ[In-Memory FAQ Matcher]
    AISvc -->|2. Primary LLM| Groq[Groq Cloud API]
    AISvc -->|3. Secondary LLM| Gemini[Google Gemini API]
    AISvc -->|4. Offline Fallback| Diag[Contextual Diagnostic Fallback]
    EmailSvc -->|SMTP Port 587| Gmail[Gmail SMTP Server]

    subgraph ML ["Python ML Microservice (SPT/ML_API/app.py)"]
        Flask --> Clean[clean_text + Greeting Bypass]
        Clean --> CatModel[Category Pipeline<br/>TF-IDF + Balanced LogReg]
        Clean --> SentModel[Sentiment Pipeline<br/>TF-IDF + Balanced LogReg]
        CatModel --> Guard[get_operational_category<br/>Confidence + Regex Guardrails]
        SentModel --> SentGuard[Sentiment Thresholds +<br/>Urgency/Negative/Short Guards]
        Guard --> Prio[derive_priority]
        SentGuard --> Prio
    end
```

---

## 3. Complete Project Execution-Flow Diagram (Message to Escalation)

```mermaid
sequenceDiagram
    actor U as Customer
    participant R as React (Chatbot.jsx)
    participant A as api.js (:5273/api)
    participant C as ChatController.cs
    participant M as MongoService
    participant ML as MLService -> Flask (:5001)
    participant AI as AIService
    participant T as TicketController.cs
    participant E as EmailService

    U->>R: Types message & clicks Send
    R->>A: Ensure session via POST /api/chatsession
    R->>A: POST /api/chatsession/{id}/message (user msg)
    R->>A: POST /api/chat (message, email, sessionId)
    A->>C: Request + Authorization: Bearer JWT
    C->>C: Check IsCasualGreeting(trimmedMsg)
    C->>M: GetSession(sessionId) -> last 6 turns & previousCategory
    alt Greeting
        C->>C: Set General / Neutral / Low (conf 1.0)
    else Short follow-up or Order ID (e.g. OD-12345)
        C->>C: Inherit previousCategory & previousPriority
    else Normal query
        C->>ML: Predict(queryToPredict) -> POST /predict
        ML-->>C: {category, sentiment, priority, confidences}
    end
    alt Not Order ID & Not Short Follow-up
        C->>AI: GetReply(message) [Instant FAQ Check]
    end
    alt FAQ matched
        AI-->>C: Instant formatted FAQ reply
    else No FAQ match
        C->>AI: GetGroqReply(..., conversationHistory)
        AI->>AI: Try Groq -> Failover Gemini -> Local Diagnostic Fallback
        AI-->>C: Reply text
    end
    C->>M: SaveChat(ChatMessage)
    C-->>R: {reply, category, sentiment, categoryConf, sentimentConf, priority, isFaq, isGreeting}
    R->>A: POST /api/chatsession/{id}/message (bot reply + metadata)
    R-->>U: Render reply + badges + satisfaction buttons
    opt User clicks "No, escalate to human agent"
        U->>R: Clicks escalate
        R->>T: POST /api/ticket (with threadHistory)
        T->>M: FindRecentDuplicateTicket (15s window)
        alt No duplicate within 15s
            T->>M: CreateTicket(ticket)
            T-->>E: Task.Run -> SendTicketCreatedEmailAsync
        end
        T-->>R: {message, ticketId}
    end
```

---

## 4. Must-Remember File & Port Map

| Component | Port | Main Entry File | Key Responsibility |
|---|---|---|---|
| **React Frontend** | `3000` | `SPT/Frontend/login-app/src/App.js` | Routes (`/`, `/register`, `/dashboard`, `/admin`), JWT UI guards |
| **ASP.NET Core API** | `5273` | `SPT/dotnet-api/SupportAPI/Program.cs` | REST Gateway, JWT Auth, CORS, EF Core + MongoDB, Orchestration |
| **Python Flask ML API** | `5001` | `SPT/ML_API/app.py` | TF-IDF + Logistic Regression inference, Hybrid Rules, `/metrics` |
| **SQL Server LocalDB** | LocalDB | `Data/AppDbContext.cs` | `Users` table (Auth, Google OAuth flag, SHA-256 Password hash) |
| **MongoDB** | `27017` | `Services/MongoService.cs` | `Tickets`, `Chats`, `ChatSessions` collections in `SupportDB` |

---

## 5. Key API Endpoints Cheat Sheet (Verified in Controllers)

| Method & Path | Controller | Auth | Purpose |
|---|---|---|---|
| `POST /api/auth/login` | `AuthController` | Public | Email/password login (`admin@support.com` / `Admin@123` or DB) |
| `POST /api/auth/register` | `AuthController` | Public | Registers `"User"` in SQL Server & returns JWT immediately |
| `POST /api/auth/google` | `AuthController` | Public | Validates Google ID token, upserts user, returns JWT |
| `POST /api/chat` | `ChatController` | `[Authorize]` | ML prediction + FAQ/LLM reply + saves to `Chats` |
| `GET /api/chat?email=...` | `ChatController` | `[Authorize]` | Fetches last 50 `Chats` by email |
| `GET /api/chatsession` | `ChatSessionController` | `[Authorize]` | Lists current user's sessions (newest first) |
| `POST /api/chatsession` | `ChatSessionController` | `[Authorize]` | Creates a new empty `ChatSession` |
| `GET /api/chatsession/{id}` | `ChatSessionController` | `[Authorize]` | Gets full session messages (Owner or Admin check) |
| `POST /api/chatsession/{id}/message` | `ChatSessionController` | `[Authorize]` | Appends message; sets title from 1st user message (max 60 chars) |
| `DELETE /api/chatsession/{id}` | `ChatSessionController` | `[Authorize]` | Deletes session (Owner or Admin check) |
| `POST /api/ticket` | `TicketController` | `[Authorize]` | Creates ticket (15s duplicate check) + async SMTP email |
| `GET /api/ticket` | `TicketController` | `[Authorize]` | Returns all tickets sorted newest first |
| `GET /api/ticket/analytics` | `TicketController` | `[Authorize]` | Status, priority, category, 7-day trend, avg resolution hours |
| `PUT /api/ticket/{id}` | `TicketController` | `[Authorize]` | Updates status/priority, appends admin reply, sends email |
| `PATCH /api/ticket/{id}/priority` | `TicketController` | `[Authorize]` | Sets priority (`High`, `Medium`, or `Low`) |
| `POST /api/ticket/{id}/reply` | `TicketController` | `[Authorize]` | Appends customer follow-up to `Ticket.Messages` |
| `POST /predict` | Flask (`app.py`) | Internal | Returns `category`, `sentiment`, `priority`, confidences |
| `GET /health` | Flask (`app.py`) | Internal | Confirms models loaded and lists classes |
| `GET /metrics` | Flask (`app.py`) | Internal | Cached held-out & benchmark metrics from `canonical_evaluator.py` |
| `POST /retrain` | Flask (`app.py`) | Internal | Deletes `.pkl` files and retrains both pipelines |

---

## 6. ML Hyperparameters, Formulas & Verified Numbers

### Model Configuration (`SPT/ML_API/app.py`)
- **Vectorizer**: `TfidfVectorizer(max_features=40000, ngram_range=(1, 3), sublinear_tf=True, min_df=1, analyzer="word")`
- **Classifier**: `LogisticRegression(max_iter=2000, C=5.0, solver="lbfgs", class_weight="balanced", random_state=42)`
- **8 Category Classes**: `Account`, `Billing`, `General`, `Product`, `Promo`, `Returns`, `Shipping`, `Technical`
- **3 Sentiment Classes**: `Negative`, `Neutral`, `Positive`
- **Dataset Cleaning (`load_category_data`)**: `13,984` raw rows → `745` duplicates removed & `5` conflicting labels resolved → **`13,239` unique rows** (`0.00%` cross-split leakage). 85/15 stratified split = `11,253` train / `1,986` test.
- **Sentiment Data (`load_sentiment_data`)**: `24,328` total rows (Amazon reviews, Twitter train/val, priority-mapped tickets, synthetic Hinglish/English). 85/15 stratified split = `20,678` train / `3,650` test.

### Must-Know Verified Evaluation Numbers (`evaluation_audit_results.json` & `/metrics`)
| Benchmark | $N$ | Raw ML Acc | Raw Macro-F1 | Operational Acc | Operational Macro-F1 |
|---|---|---|---|---|---|
| **Clean Held-Out Split** | `1,986` | **53.47%** | **0.4469** | **43.00%** | **0.4327** |
| **Development Benchmark** | `80` (10/class) | **65.00%** | **0.6595** | **81.25%** | **0.8182** |
| **Independent Benchmark** | `160` (20/class) | **43.75%** | **0.4414** | **61.25%** | **0.6322** |
| **Sentiment Held-Out** | `3,650` | **75.10%** | **0.7414** | **75.10%** (Weighted-F1: 0.7521) | **0.7414** |
| **Historical Contaminated** | `2,098` (6.67% leak) | 57.01% | 0.7067 | N/A | N/A |

### Must-Know Formulas
- **TF-IDF**: $\text{TF-IDF}(t, d, D) = \text{TF}(t, d) \times \text{IDF}(t, D)$, where sublinear TF is $1 + \log(\text{tf})$ (when $\text{tf} > 0$) and Scikit-Learn smooth IDF is $\log\left(\frac{1 + |D|}{1 + \text{df}(t)}\right) + 1$.
- **Softmax**: $P(Y = k \mid \mathbf{x}) = \frac{\exp(\mathbf{w}_k^T \mathbf{x} + b_k)}{\sum_{j=1}^K \exp(\mathbf{w}_j^T \mathbf{x} + b_j)}$
- **Precision**: $\frac{TP}{TP + FP}$ | **Recall**: $\frac{TP}{TP + FN}$ | **F1**: $\frac{2 \cdot P \cdot R}{P + R}$
- **Macro-F1**: $\frac{1}{K}\sum_{k=1}^K F1_k$ | **Weighted-F1**: $\sum_{k=1}^K \frac{\text{support}_k}{N} F1_k$ | **Accuracy**: $\frac{\text{Trace}(C)}{N}$

---

## 7. Critical Code vs. Documentation Discrepancies (Be Ready!)

If an examiner compares your report/research paper against the code, **state the truth from the code**:
1. **Flask vs. FastAPI**: The research paper says FastAPI and React 18, but the actual code uses **Python Flask** (`app.py`) and **React 19** (`package.json`).
2. **Accuracy Claims**: The research paper table claims `91.99%` category accuracy (5 classes) and `88.76%` sentiment accuracy, which were copied from reference/earlier narrative drafts. Our canonical audit (`canonical_evaluator.py`) proves `61.25%` operational accuracy on the 8-class independent benchmark ($N=160$), `53.47%` raw ML on the clean held-out split ($N=1,986$), and `75.10%` sentiment accuracy ($N=3,650$).
3. **LLM Providers**: The older report only mentions Gemini, whereas actual `AIService.cs` uses **Groq primary → Gemini secondary → Local Contextual Diagnostic Fallback**.
4. **Duplicate Window**: `README.md` says 30 minutes, whereas `MongoService.FindRecentDuplicateTicket` actually enforces a **15-second** window (`windowSeconds = 15`).
5. **Ticket Creation**: The paper says Tier 3 auto-creates tickets, whereas `ChatController.cs` sets `ticketCreated = false` and tickets are created on-demand when the customer clicks **"No, escalate to human agent"** in `Chatbot.jsx`.
6. **Unused Endpoints in UI**: `TicketController` has `GET /api/ticket/analytics` and Flask has `GET /metrics`, but `AdminDashboard.jsx` currently computes the 4 KPI cards client-side from `GET /api/ticket`.
7. **Priority Label Difference**: `ML_API/app.py` (`PRIORITY_MAP`) returns `"High"` for negative Billing/Account, whereas `ChatController.GetSmartPriority` / `MLService.ExecuteControlledFallback` use `"Critical"`, while `TicketController.UpdatePriority` only allows `"High"`, `"Medium"`, or `"Low"`.
