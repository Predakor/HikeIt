FROM debian:bookworm-slim

RUN apt-get update && apt-get install -y --no-install-recommends \
      osmium-tool \
      curl \
      ca-certificates \
      python3 \
      python3-pip \
    && pip3 install --no-cache-dir --break-system-packages azure-storage-blob \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /work
COPY extract.py ./
RUN chmod +x extract.py

ENTRYPOINT ["python3", "extract.py"]
