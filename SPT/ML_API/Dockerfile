FROM python:3.12-slim

WORKDIR /app

# Install Python dependencies first for better Docker layer caching
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt

# Copy runtime code, pre-trained models, benchmarks, and lightweight CSVs
COPY app.py canonical_evaluator.py ./
COPY *.pkl *.json ./
COPY all_tickets_processed_improved_v3.csv customer_support_tickets.csv twitter_training.csv twitter_validation.csv ./

EXPOSE 5001

CMD ["gunicorn", "-w", "2", "-b", "0.0.0.0:5001", "--timeout", "120", "app:app"]
