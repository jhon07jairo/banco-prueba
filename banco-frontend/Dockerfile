# Etapa 1: build
FROM node:20 AS build
WORKDIR /app

COPY package*.json ./
RUN npm install

COPY . .
RUN npm run build -- --configuration production

# Etapa 2: Nginx para servir el frontend
FROM nginx:stable-alpine
COPY --from=build /app/dist/banco-frontend/browser /usr/share/nginx/html
EXPOSE 80
