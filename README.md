#  Unicorn Bike Rentals

A modern ASP.NET Core MVC web application for browsing bikes, components, clothing, and accessories.

## Quick Start

### Prerequisites
- Docker
- Docker Compose

### Run the Application

1. **Build and start the containers:**
   ```bash
   docker-compose down
   docker build -t legacy-store-app:1.0 .
   docker-compose up
   ```

2. **Access the application:**
   - Open your browser and go to: **http://localhost:8085**

3. **Stop the application:**
   ```bash
   docker-compose down
   ```

##  Project Structure

```
legacy-cycle-store-mvc-app/
├── AdventureWorksMVC/          # Main application
│   ├── Controllers/            # MVC Controllers
│   ├── Views/                  # Razor Views
│   ├── Business/               # Business logic & models
│   └── wwwroot/                # Static files
├── docker-compose.yml          # Docker services configuration
├── Dockerfile                  # Application container
└── CYCLE_STORE_Schema_data.sql # Database initialization
```

## Technology Stack

- **Framework:** ASP.NET Core 8.0 MVC
- **Database:** SQL Server 2022
- **ORM:** Entity Framework 6
- **Containerization:** Docker

## Features

- Browse 4 main categories: Bikes, Components, Clothing, Accessories
- View subcategories within each category
- Modern, responsive UI with gradient backgrounds
- Clean navigation with back buttons

## Database

The application uses SQL Server with the AdventureWorks CYCLE_STORE database:
- **Host:** localhost
- **Port:** 1433
- **Database:** CYCLE_STORE
- **Username:** sa
- **Password:** YourStrong@Passw0rd

Database is automatically initialized on first run.

## Configuration

Edit `docker-compose.yml` to change:
- Port mappings (default: 8085, 8086)
- Database credentials
- Environment variables

## Notes

- First startup may take 30-60 seconds for database initialization
- Database data persists in Docker volume `sqldata`
- To reset database: `docker-compose down -v`

## Troubleshooting

**Port already in use:**
```bash
# Change ports in docker-compose.yml
ports:
  - "8090:8080"  # Change 8085 to 8090
```

**Database connection issues:**
```bash
# Restart containers
docker-compose restart
```

**Clear everything and start fresh:**
```bash
docker-compose down -v
docker rmi legacy-store-app:1.0
docker build -t legacy-store-app:1.0 .
docker-compose up
```
