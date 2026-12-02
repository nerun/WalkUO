FROM docker.io/library/debian:stable-slim

# Runtime + compiler (the server compiles Scripts/ at startup)
RUN apt-get update \
    && apt-get install -y --no-install-recommends \
       mono-runtime mono-mcs ca-certificates-mono \
       libmono-system-drawing4.0-cil \
       libmono-system-data4.0-cil \
       libmono-system-web4.0-cil \
       libmono-system-windows-forms4.0-cil \
    && rm -rf /var/lib/apt/lists/* \
    # The server P/Invokes "libz"; slim images only ship libz.so.1
    && ln -s /usr/lib/x86_64-linux-gnu/libz.so.1 /usr/lib/x86_64-linux-gnu/libz.so

WORKDIR /app
CMD ["mono", "WalkUO.exe"]
