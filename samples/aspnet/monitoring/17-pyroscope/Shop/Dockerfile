FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Shop.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

# Нативний профайлер Pyroscope: окрема збірка під кожну архітектуру.
ARG TARGETARCH
ARG PYROSCOPE_VERSION=1.6.3
RUN case "$TARGETARCH" in arm64) ARCH=aarch64 ;; *) ARCH=x86_64 ;; esac \
    && mkdir /pyroscope \
    && curl -fsSL "https://github.com/grafana/pyroscope-dotnet/releases/download/pyroscope-$PYROSCOPE_VERSION/pyroscope.$PYROSCOPE_VERSION-glibc-$ARCH.tar.gz" \
       | tar xz -C /pyroscope

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
COPY --from=build /pyroscope /pyroscope

# Профайлер підключається до середовища виконання .NET через ці змінні, без змін у коді.
ENV CORECLR_ENABLE_PROFILING=1 \
    CORECLR_PROFILER={BD1A650D-AC5D-4896-B64F-D6FA25D6B26A} \
    CORECLR_PROFILER_PATH=/pyroscope/Pyroscope.Profiler.Native.so \
    LD_PRELOAD=/pyroscope/Pyroscope.Linux.ApiWrapper.x64.so \
    LD_LIBRARY_PATH=/pyroscope

ENTRYPOINT ["dotnet", "Shop.dll"]
