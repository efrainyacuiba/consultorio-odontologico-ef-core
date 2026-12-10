# Comandos (Windows PowerShell / terminal)

```bash
# 0. Requisitos: .NET 8 SDK y PostgreSQL. Herramienta de migraciones (una sola vez):
dotnet tool install --global dotnet-ef

# 1. Dentro de la carpeta ConsultorioDb: restaurar paquetes
dotnet restore

# 2. Edita appsettings.json: Database=ConsultorioDb, Username y Password de tu PostgreSQL
#    (la base se crea sola con "database update"; no hace falta crearla antes)

# 3. Generar la migración inicial (Code First)
dotnet ef migrations add InitialCreate

# 4. Crear la base de datos y las tablas  <-- captura para la evidencia
dotnet ef database update

# 5. Probar la conexión
dotnet run          # abrir http://localhost:5xxx/salud (el puerto lo muestra la consola)

# 6. Git
git init
git add .
git commit -m "feat: modelo de datos y migracion inicial de Consultorio Odontologico"
git remote add origin <URL_DE_TU_REPOSITORIO>
git push -u origin main
```
Diagrama: pgAdmin > clic derecho en la base ConsultorioDb > **ERD For Database**.
