# syntax=docker/dockerfile:1.7

# ---------- deps ----------
FROM node:22-alpine AS deps

RUN apk add --no-cache git

RUN git clone --depth=1 \
    https://github.com/bearddaniel80-netizen/web-compliance.git

WORKDIR /build

RUN cp /web-compliance/frontend/package.json .

RUN --mount=type=cache,target=/root/.npm \
    npm install

# ---------- React library ----------
FROM deps AS lib

WORKDIR /components

RUN git clone --depth=1 \
    https://github.com/bearddaniel80-netizen/react-component-lib.git

# ---------- React build ----------
FROM deps AS react-runtime

WORKDIR /app

COPY --from=deps /build/node_modules ./node_modules

COPY --from=deps /web-compliance/frontend .
# To generate docs
# RUN npm run docs

RUN mkdir -p src/components

COPY --from=lib /components/react-component-lib src/components

RUN npm run build

# ---------------- dotnet build ------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS dotnet-build

WORKDIR /src

COPY csharp/WebApp.csproj .
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish

# ----------------- runtime ------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app/wwwroot

# Copy React production build into wwwroot
COPY --from=react-runtime /app/dist/ .

WORKDIR /app

COPY --from=dotnet-build /app/publish .

ENTRYPOINT ["dotnet", "WebApp.dll"]