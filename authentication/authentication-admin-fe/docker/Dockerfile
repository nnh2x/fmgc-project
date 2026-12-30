# Build Angular admin FE
FROM node:22-alpine AS build
WORKDIR /app

# yarn classic
RUN corepack enable && corepack prepare yarn@1.22.22 --activate

COPY package.json yarn.lock ./
RUN yarn install --frozen-lockfile

COPY . .
# production build → dist/angular-antd-admin/browser (Angular application builder)
RUN yarn build --configuration production

# Serve with nginx + API reverse proxy
FROM nginx:1.27-alpine AS final
COPY docker/nginx.conf /etc/nginx/conf.d/default.conf
# Angular 17+ application builder outputs to browser/
COPY --from=build /app/dist/angular-antd-admin/browser /usr/share/nginx/html
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
