# AI-CARE: Machine Learning, NLP & Mathematical Foundations for Viva

This guide covers every Machine Learning (ML) and Natural Language Processing (NLP) concept implemented in `SPT/ML_API/app.py` and `SPT/ML_API/canonical_evaluator.py`, including exact formulas, worked numerical examples, and project-specific viva answers.

---

## 1. AI vs. ML vs. Deep Learning in AI-CARE

| Concept | Simple Meaning | How AI-CARE Uses It |
|---|---|---|
| **Artificial Intelligence (AI)** | Any computer system that mimics human intelligence (rules, reasoning, or learning). | AI-CARE as a whole: rule-based FAQs (`AIService.GetReply`), regex guardrails (`REFINED_CATEGORY_PATTERNS`), ML classifiers, and cloud LLMs (Groq/Gemini). |
| **Machine Learning (ML)** | Algorithms that learn patterns directly from labeled data instead of hardcoded `if-else` rules. | Two **Scikit-Learn Logistic Regression** models trained on support tickets, IT helpdesk logs, Amazon reviews, and Twitter data (`category_model.pkl`, `sentiment_model.pkl`). |
| **Deep Learning (DL)** | Multi-layer neural networks (like Transformers/BERT/LLMs) that learn hierarchical representations. | We do **not** train a local DL model (to keep inference < 15 ms on CPU); instead we consume cloud Transformer LLMs (**Groq** / **Google Gemini**) only for conversational reply generation when FAQs don't match. |

**Why Supervised Learning?**  
Both `Category` (8 labeled classes) and `Sentiment` (3 labeled classes) are **multi-class supervised classification** tasks because every training sample $(x_i, y_i)$ has an input text $x_i$ and a known ground-truth label $y_i$.

---

## 2. Text Preprocessing & Tokenization (`clean_text` in `app.py`)

In `SPT/ML_API/app.py` (lines 52–62):
```python
def clean_text(text: str) -> str:
    if not isinstance(text, str):
        return ""
    text = text.lower()
    text = re.sub(r"http\S+|www\S+", "", text)
    text = re.sub(r"@\w+", "", text)
    text = re.sub(r"[^\w\s]", " ", text, flags=re.UNICODE)
    text = re.sub(r"\s+", " ", text).strip()
    return text
```

- **Lowercasing**: Ensures `"Refund"`, `"REFUND"`, and `"refund"` map to the same feature.
- **URL & Mention Stripping**: Removes noisy web links and `@usernames` from Twitter/support data.
- **Unicode Preservation (`re.UNICODE`)**: Unlike older ASCII-only regex (`[^a-z\s]`), `\w` with `re.UNICODE` preserves Hindi/Devanagari characters (e.g., `रिफंड`, `ऑर्डर`) and digits so multilingual/Hinglish words are not erased!
- **Tokenization & N-grams**: Handled inside `TfidfVectorizer(analyzer="word", ngram_range=(1, 3))`:
  - **Unigram ($n=1$)**: `"payment"`, `"failed"`
  - **Bigram ($n=2$)**: `"payment failed"`, `"charged twice"`, `"not working"`
  - **Trigram ($n=3$)**: `"where is my"`, `"not received yet"`, `"money was deducted"`
  - **Why trigrams matter**: In `"not working"`, `"working"` alone looks positive/neutral, whereas the bigram `"not working"` captures failure!

---

## 3. Mathematical Formulation of TF-IDF

In `app.py` (`build_pipeline()`), we configure:
```python
TfidfVectorizer(
    max_features=40000,
    ngram_range=(1, 3),
    sublinear_tf=True,
    min_df=1,
    analyzer="word",
)
```

### A. Sublinear Term Frequency ($\text{TF}$)
Because `sublinear_tf=True` is set in `app.py`, Scikit-Learn replaces raw frequency $f_{t,d}$ with logarithmic dampened frequency:
$$\text{TF}_{\text{sub}}(t, d) = \begin{cases} 1 + \ln(f_{t,d}), & \text{if } f_{t,d} > 0 \\ 0, & \text{otherwise} \end{cases}$$
- **Symbols**:
  - $t$: term (unigram, bigram, or trigram)
  - $d$: document (customer message)
  - $f_{t,d}$: number of times term $t$ appears in message $d$
- **Why**: Prevents a user repeating `"refund refund refund refund"` from getting $4\times$ weight linearly.

### B. Smooth Inverse Document Frequency ($\text{IDF}$)
$$\text{IDF}(t, D) = \ln\left(\frac{1 + |D|}{1 + \text{df}(t)}\right) + 1$$
- **Symbols**:
  - $|D|$: total number of training documents in corpus $D$ (e.g., $11,253$ in Category train split)
  - $\text{df}(t)$: number of training documents containing term $t$
  - $+1$ in numerator & denominator: **smoothing** so unseen/rare terms never divide by zero.

### C. Composite TF-IDF & L2 Normalization
$$w_{t,d} = \text{TF}_{\text{sub}}(t, d) \times \text{IDF}(t, D), \qquad \mathbf{x}_d = \frac{\mathbf{w}_d}{\|\mathbf{w}_d\|_2}$$
Scikit-Learn L2-normalizes each document vector by default (`norm='l2'`), turning each message into a unit vector in $\mathbb{R}^{40000}$.

### D. Worked Numerical Example
Suppose corpus $|D| = 100$ support tickets.
- Term $t_1 = \text{"order"}$ appears in $\text{df} = 49$ tickets.
- Term $t_2 = \text{"upi"}$ appears in $\text{df} = 4$ tickets.
- Customer says: `"upi payment upi failed"` ($f_{\text{"upi"}, d} = 2$).
1. $\text{TF}_{\text{sub}}(\text{"upi"}, d) = 1 + \ln(2) \approx 1 + 0.693 = 1.693$.
2. $\text{IDF}(\text{"upi"}, D) = \ln\left(\frac{1+100}{1+4}\right) + 1 = \ln(20.2) + 1 \approx 3.006 + 1 = 4.006$.
3. $\text{IDF}(\text{"order"}, D) = \ln\left(\frac{101}{50}\right) + 1 = \ln(2.02) + 1 \approx 0.703 + 1 = 1.703$.
4. Unnormalized TF-IDF for `"upi"` $= 1.693 \times 4.006 \approx 6.78$. Notice rare domain keywords (`"upi"`) get a much higher IDF weight than common words (`"order"`).

---

## 4. Multi-Class Logistic Regression & Softmax

In `app.py`:
```python
LogisticRegression(
    max_iter=2000,
    C=5.0,
    solver="lbfgs",
    class_weight="balanced",
    random_state=42
)
```

### A. Linear Score (Logit) & Softmax Probability
For $K$ classes ($K=8$ for Category, $K=3$ for Sentiment), each class $k$ has a weight vector $\mathbf{w}_k \in \mathbb{R}^{40000}$ and bias $b_k$:
$$z_k = \mathbf{w}_k^T \mathbf{x} + b_k$$
$$P(Y = k \mid \mathbf{x}) = \text{Softmax}(\mathbf{z})_k = \frac{e^{z_k}}{\sum_{j=1}^{K} e^{z_j}}$$
- **Property**: All probabilities satisfy $0 < P(Y=k \mid \mathbf{x}) < 1$ and $\sum_{k=1}^K P(Y=k \mid \mathbf{x}) = 1$.

### B. Worked Numerical Example (Softmax + `argmax` + Confidence)
Suppose for a message, the 3 Sentiment logits are: $z_{\text{Neg}} = 2.0$, $z_{\text{Neu}} = 0.5$, $z_{\text{Pos}} = -0.5$.
1. Exponentials: $e^{2.0} \approx 7.389$, $e^{0.5} \approx 1.649$, $e^{-0.5} \approx 0.607$.
2. Sum $= 7.389 + 1.649 + 0.607 = 9.645$.
3. Probabilities:
   - $P(\text{Negative}) = 7.389 / 9.645 \approx 0.7661$
   - $P(\text{Neutral}) = 1.649 / 9.645 \approx 0.1710$
   - $P(\text{Positive}) = 0.607 / 9.645 \approx 0.0629$
4. In `predict_with_confidence()` (`app.py` lines 774–781):
   - `best_idx = np.argmax(proba)` $\rightarrow$ index of `Negative`
   - `label = "Negative"`, `confidence = 0.7661` (displayed in React as `76.6%`).

### C. Balanced Cross-Entropy Loss + L2 Regularization
Because `class_weight="balanced"` and `C=5.0` are used:
$$w_k^{(\text{bal})} = \frac{N}{K \cdot N_k}$$
where $N$ is total training samples, $K$ is number of classes, and $N_k$ is samples in class $k$. Rare classes (`Promo`, `Shipping`, `General`) get higher sample weights during training so the model doesn't ignore them.

The optimizer (**L-BFGS** — Limited-memory Broyden–Fletcher–Goldfarb–Shanno quasi-Newton algorithm) minimizes:
$$\mathcal{J}(\mathbf{W}, \mathbf{b}) = -\frac{1}{N} \sum_{i=1}^{N} w_{y_i}^{(\text{bal})} \log P(Y_i = y_i \mid \mathbf{x}_i) + \frac{1}{2C} \sum_{k=1}^{K} \|\mathbf{w}_k\|_2^2$$
- **$C = 5.0$**: Inverse regularization strength ($\lambda = \frac{1}{C} = 0.2$). Larger $C$ allows the model to fit domain-specific n-grams tightly while the L2 term still prevents weight explosion.

---

## 5. Class Imbalance, Deduplication & Data Leakage Prevention

### A. What Caused Data Leakage Earlier?
In an earlier version of AI-CARE, 246 synthetic category sentences were multiplied $4\times$ **before** calling `train_test_split()`. As a result, **140 identical sentences appeared in both training and test sets** ($6.67\%$ leakage in the $N=2,098$ split), artificially inflating `General`, `Promo`, and `Shipping` test F1 scores to `1.0000`.

### B. How Phase 2.3.3 Fixed It (`load_category_data()` & `train_model()`)
1. **Normalize & Deduplicate First**: Every row is normalized (`norm_key`), removing `745` duplicate rows (`13,984` $\rightarrow$ `13,239` unique samples) and resolving `5` conflicting labels deterministically via `resolve_category()`.
2. **Stratified Split (`train_test_split(..., test_size=0.15, stratify=labels, random_state=42)`)**: Splits `13,239` unique rows into `11,253` train and `1,986` test while preserving exact class proportions in both sets (**0.00% cross-split leakage**).
3. **Train-Only Minority Augmentation**: Only *after* splitting, `train_model()` repeats minority training classes (`Shipping`, `Promo`, `General`) inside `X_train` only (`reps = min(5, int(200 / len(sub)))`), leaving `X_test` completely untouched.

---

## 6. Evaluation Metrics, Formulas & Canonical Audit Results

All metrics are computed and mathematically verified by `canonical_evaluator.py` using 9 automated assertions.

### A. Confusion Matrix & Accuracy
For $K$ classes, element $C_{i,j}$ is the count of samples with true class $i$ predicted as class $j$.
$$\text{Accuracy} = \frac{\text{Trace}(C)}{N} = \frac{\sum_{i=1}^{K} C_{i,i}}{N}$$
In single-label multi-class classification, **Accuracy = Micro-Precision = Micro-Recall = Micro-F1**.

### B. Per-Class Precision, Recall, F1-Score
For class $i$:
- $TP_i = C_{i,i}$ (Diagonal)
- $FP_i = \text{ColSum}_i - TP_i$ (Predicted as $i$, actually another class)
- $FN_i = \text{RowSum}_i - TP_i$ (Actually $i$, predicted as another class)

$$\text{Precision}_i = \frac{TP_i}{TP_i + FP_i}, \qquad \text{Recall}_i = \frac{TP_i}{TP_i + FN_i}, \qquad F1_i = \frac{2 \cdot \text{Precision}_i \cdot \text{Recall}_i}{\text{Precision}_i + \text{Recall}_i}$$

### C. Macro-F1 vs. Weighted-F1
$$F1_{\text{macro}} = \frac{1}{K} \sum_{i=1}^{K} F1_i, \qquad F1_{\text{weighted}} = \sum_{i=1}^{K} \left(\frac{\text{Support}_i}{N}\right) F1_i$$
- **Why report both?** On an imbalanced dataset (`Clean Held-Out`: `Technical` has 769 samples, `General` has only 2), Weighted-F1 is dominated by large classes, whereas Macro-F1 treats every category equally (1/8th weight each), exposing weakness on minority classes.

### D. Worked Numerical Example from Actual Independent Benchmark ($N = 160$)
From `evaluation_audit_results.json` (`Independent Benchmark - Operational Pipeline`, 20 samples per class):
- Per-class F1 scores:
  - Account: $0.6875$ ($TP=11, FP=1, FN=9$)
  - Billing: $0.6000$ ($TP=9, FP=1, FN=11$)
  - General: $0.3871$ ($TP=12, FP=30, FN=8$)
  - Product: $0.5000$ ($TP=7, FP=1, FN=13$)
  - Promo: $0.9474$ ($TP=18, FP=0, FN=2$)
  - Returns: $0.6471$ ($TP=11, FP=3, FN=9$)
  - Shipping: $0.7368$ ($TP=14, FP=4, FN=6$)
  - Technical: $0.5517$ ($TP=16, FP=22, FN=4$)
- **Accuracy** $= \frac{11+9+12+7+18+11+14+16}{160} = \frac{98}{160} = \mathbf{0.6125\ (61.25\%)}$
- **Billing Precision** $= \frac{9}{9+1} = 0.9000$; **Billing Recall** $= \frac{9}{20} = 0.4500$; **Billing F1** $= \frac{2 \times 0.90 \times 0.45}{0.90 + 0.45} = \mathbf{0.6000}$
- **Macro-F1** $= \frac{0.6875+0.6000+0.3871+0.5000+0.9474+0.6471+0.7368+0.5517}{8} \approx \mathbf{0.6322}$

### E. Summary of Verified Metrics Across All Evaluations
1. **Clean Held-Out Category Split ($N=1,986$, 0% leakage)**: Raw ML Accuracy = **53.47%** (Macro-F1 = **0.4469**, Weighted-F1 = **0.5624**); Operational Pipeline Accuracy = **43.00%** (Macro-F1 = **0.4327**, Weighted-F1 = **0.4900**).
   - *Why lower?* The Kaggle/IT dataset has noisy technical logs without e-commerce keywords. Raw ML guesses `Technical`/`Returns`, while `get_operational_category()` conservatively abstains into `General` when confidence $< 0.50$ and no regex matches (`598` predictions into `General`, when true `General` support is only `2`).
2. **Independent Operational Benchmark ($N=160$, 20/class)**: Raw ML Accuracy = **43.75%** (Macro-F1 = **0.4414**); Operational Pipeline Accuracy = **61.25%** (Macro-F1 = **0.6322**). Gain = **+17.50 percentage points**.
3. **Development Benchmark ($N=80$, 10/class)**: Raw ML Accuracy = **65.00%** (Macro-F1 = **0.6595**); Operational Pipeline Accuracy = **81.25%** (Macro-F1 = **0.8182**).
4. **Sentiment Held-Out Split ($N=3,650$, Train $20,678$)**: Accuracy = **75.10%**, Macro-F1 = **0.7414**, Weighted-F1 = **0.7521**.

---

## 7. High-Probability ML Viva Questions

**Q1: Why `C=5.0` instead of default `C=1.0` in Logistic Regression?**  
- **Simple Meaning**: `C` controls how strictly the model fits the training words versus shrinking weights.  
- **How We Use It**: With 40,000 sparse TF-IDF n-grams, `C=1.0` underfits rare domain bigrams/trigrams; tuning to `C=5.0` gave stronger discrimination while keeping L2 regularization active.  
- **Follow-up**: *What happens if you set `C=1000`?* It weakens regularization and causes overfitting to noisy words in training data.

**Q2: Why do you have both `category_model.pkl` and `sentiment_model.pkl` instead of one joint model?**  
- **Simple Meaning**: Category (8 topics) and Sentiment (3 emotions) are independent dimensions—a `Billing` issue can be `Neutral` ("download GST invoice") or `Negative` ("money deducted twice").  
- **How We Use It**: Training two separate pipelines (`Sentiment` on 24,328 review/tweet/ticket rows, `Category` on 13,239 unique ticket rows) lets each use its ideal dataset and output independent probabilities that combine in `derive_priority()`.  
- **Follow-up**: *Could one BERT model do multi-task learning?* Yes, as a future upgrade, though it would require GPU/higher memory than our lightweight CPU Flask service.

**Q3: How does your Hybrid Pipeline work in `get_operational_category()`?**  
- **Simple Meaning**: It checks ML confidence first and uses regex domain rules as a safety net / tie-breaker.  
- **How We Use It**:  
  1. If ML `conf >= 0.60`: keep ML prediction, *unless* ML said `Technical` while a non-technical regex (`Billing`, `Shipping`, `Returns`, etc.) matched (prevents IT helpdesk bias from hijacking e-commerce complaints).  
  2. If `0.50 <= conf < 0.60`: keep ML if regex agrees, or override `Technical`/`General` with matched e-commerce domain regex.  
  3. If `conf < 0.50`: use matched regex (conf `0.85`), otherwise fall back safely to `General`.  
- **Follow-up**: *Why didn't you just use regex alone?* Regex cannot generalize to unseen wording variations that TF-IDF + Logistic Regression handles well when confidence is high.
