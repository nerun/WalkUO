FROM docker.io/library/debian:stable-slim

# Runtime + compiler (the server compiles Scripts/ at startup)
RUN apt-get update \
    && apt-get install -y --no-install-recommends \
       mono-runtime mono-mcs ca-certificates-mono \
       libmono-system-drawing4.0-cil \
       libmono-system-data4.0-cil \
       libmono-system-web4.0-cil \
       libmono-system-windows-forms4.0-cil \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
CMD ["mono", "WalkUO.exe"]
