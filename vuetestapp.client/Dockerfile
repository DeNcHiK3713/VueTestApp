FROM node:lts-alpine AS build-stage
WORKDIR /app
COPY vuetestapp.client/package*.json ./
RUN npm install
COPY vuetestapp.client/ .
RUN npm run build

FROM nginx:stable-alpine AS production-stage
COPY vuetestapp.client/asp_proxy.conf /etc/nginx/conf.d/
COPY --from=build-stage /app/dist /usr/share/nginx/html
EXPOSE 80 
CMD ["nginx", "-g", "daemon off;"]