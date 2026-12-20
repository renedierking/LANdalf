# Build stage. The output is static, so build once on the native platform instead of emulating arm64.
FROM --platform=$BUILDPLATFORM node:26-alpine AS build
WORKDIR /src

COPY package.json package-lock.json .npmrc ./
RUN npm ci

COPY . .
ARG VERSION=dev
RUN VERSION=$VERSION npm run build

# Runtime stage - nginx
FROM nginx:alpine AS runtime

# envsubst for the entrypoint
RUN apk add --no-cache gettext

COPY --from=build /src/build /usr/share/nginx/html

# nginx config as template (envsubst replaces ${NGINX_PORT} at startup)
COPY nginx.conf /etc/nginx/nginx.conf.template

COPY docker-entrypoint.sh /docker-entrypoint.sh
RUN chmod +x /docker-entrypoint.sh

ENV NGINX_PORT=80

EXPOSE 80
ENTRYPOINT ["/docker-entrypoint.sh"]
