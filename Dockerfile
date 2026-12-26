# All-in-one image: the API image plus the static files of the UI image.
# The API serves the UI itself (src/API/UiHosting.cs), so no nginx is needed.
ARG API_IMAGE=ghcr.io/renedierking/landalf-api:latest
ARG UI_IMAGE=ghcr.io/renedierking/landalf-ui:latest

FROM ${UI_IMAGE} AS ui

FROM ${API_IMAGE}
COPY --from=ui /usr/share/nginx/html /app/wwwroot
EXPOSE 8080
