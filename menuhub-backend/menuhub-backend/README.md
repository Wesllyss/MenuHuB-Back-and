# MenuHub – Cardápio Digital & Pedidos (REST + SignalR)

Este pacote contém o esqueleto de **backend (.NET 8)** e **frontend (Vue 3 + Vite)**.
Siga o README do repositório original para instruções detalhadas.

## Backend
- Pasta: `src/MenuHub.Api`
- Rodar migrações e API:
  ```bash
  dotnet ef migrations add Initial
  dotnet ef database update
  dotnet run
  ```

## Frontend
- Pasta: `web/menuhub-web`
- Instalar e rodar:
  ```bash
  npm install
  npm run dev
  ```
