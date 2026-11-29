# Stage 1: Build React SPA
FROM node:20-alpine AS build
WORKDIR /app

COPY package*.json ./
RUN npm ci --silent

COPY . ./

ARG REACT_APP_API_URL=http://localhost:5273/api
ARG REACT_APP_GOOGLE_CLIENT_ID=108988897836-rg1ngravkt59trtc39moh82ku2gkaqo0.apps.googleusercontent.com
ENV REACT_APP_API_URL=$REACT_APP_API_URL
ENV REACT_APP_GOOGLE_CLIENT_ID=$REACT_APP_GOOGLE_CLIENT_ID

RUN npm run build

# Stage 2: Serve with Nginx
FROM nginx:alpine
COPY --from=build /app/build /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
