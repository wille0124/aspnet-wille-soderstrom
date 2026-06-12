# CoreFitness

CoreFitness är en gymportal byggd med ASP.NET Core MVC.

## Funktioner

* Registrera konto
* Logga in och logga ut
* Redigera personuppgifter
* Byta lösenord
* Skapa medlemskap
* Visa träningspass
* Boka och avboka pass
* Visa medlemskap och bokningar på Min sida
* Ta bort konto och personlig information

## Tekniker

* ASP.NET Core MVC
* Entity Framework Core
* ASP.NET Core Identity
* SQL Server LocalDB
* xUnit

## Starta projektet

1. Öppna lösningen i Visual Studio.
2. Sätt `CoreFitness.Web` som startup-projekt.
3. Öppna Package Manager Console.
4. Kör:

Update-Database -Project CoreFitness.Infrastructure -StartupProject CoreFitness.Web

5. Starta projektet.


Om en gammal lokal databas orsakar migrationsfel kan den tas bort och skapas om:

Drop-Database -Project CoreFitness.Infrastructure -StartupProject CoreFitness.Web
Update-Database -Project CoreFitness.Infrastructure -StartupProject CoreFitness.Web

## Tester

Kör testerna genom:

Test → Run All Tests

Wille Söderström

