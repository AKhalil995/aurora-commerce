# Aurora Commerce (E‑Commerce Demo)

A full‑stack demo shop built with:

- API: .NET 8 Minimal APIs + EF Core (SQLite) in folder: shop-api
- Web: Angular 20 + PrimeNG in folder: shop-web

This monorepo includes product browsing with filters/sort, cart management, product details with reviews, and a dummy checkout.

## Quick start

API
- cd shop-api
- dotnet restore
- dotnet run
- The API listens on the port from launchSettings.json (e.g., http://localhost:5042)

Web
- cd shop-web
- npm install
- npm start
- Browse to http://localhost:4200

## Folder structure

- shop-api – Minimal API, EF Core migrations, seed data (Data/products.json)
- shop-web – SPA with SSR support, PrimeNG components, SSR routes config

## Environment

- Node v22 LTS recommended (build warnings on odd major versions)
- .NET 8 SDK

## License

For demo/educational use.

