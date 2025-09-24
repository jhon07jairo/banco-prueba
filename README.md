# BancoApi + Angular Frontend

## 🚀 Backend (.NET 9 + SQL Server)
1. Entrar al directorio `BancoApi`
2. Ejecutar:
   ```bash
   dotnet restore
   dotnet ef database update
   dotnet run
   ```
3. El backend queda en: `https://localhost:7292/api`

---

## 🌐 Frontend (Angular 19)
1. Entrar al directorio `banco-frontend`
2. Instalar dependencias:
   ```bash
   npm install
   ```
3. Ejecutar:
   ```bash
   ng serve -o
   ```
4. El frontend queda en: `http://localhost:4200`

---

## 🐳 Docker 
Para levantar **SQL Server + Backend + Frontend** con Docker:

```bash
docker-compose up --build
```

Esto levanta:
- SQL Server en `localhost:1433`
- Backend en `http://localhost:5000/api`
- Frontend en `http://localhost:4200`

---

## ✅ Funcionalidades
- CRUD de **Clientes**
- CRUD de **Cuentas**
- CRUD de **Movimientos**
- Reporte JSON y PDF (base64)
- Validaciones de negocio:
  - Saldo insuficiente
  - Cupo diario excedido

---

## 🧪 Pruebas
- **Backend**: xUnit (saldo insuficiente y cupo diario).
