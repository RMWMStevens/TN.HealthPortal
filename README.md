# TN.HealthPortal

A demo web portal for Topigs Norsvin, a pig breeding company. It keeps the health information of farms in one place: disease status, and the protocols for vaccination and deworming. Vets look up the farms they work with and add to their protocols.

Health information is only useful when everyone writes it down the same way, and that rarely happens by itself, so the portal puts it in one standard form. Two of us built it as a school project at HAN University of Applied Sciences, in 2022 and 2023.

![The page of a farm, with its address, production types, disease status and sources](.github/images/farm.png)

> [!NOTE]
> This is a demo, so run it on your own PC and don't put it on the internet. Login only asks for an employee code, without a password, and .NET 6 no longer gets security updates. The farms, the vet and the products in the pictures and the sample data are made up. No real pigs were involved.

## What it does

- **Farms:** each vet sees their own farms, countries and regions. One button shows the farms that were last updated more than a year ago.
- **One page per farm:** address, production types, disease status and history are in the same place for every farm, and there's a health report as PDF.
- **Protocols:** vaccination and deworming plans have the same columns everywhere, and a vet adds a line with a known product or a new one.

![The list of farms](.github/images/farm-list.png)

![The vaccination protocol of a farm](.github/images/vaccination-protocol.png)

## Run it

You need Windows and:

- the .NET 6 SDK, or a newer SDK together with the .NET 6 runtime and the ASP.NET Core 6 runtime;
- SQL Server Express LocalDB, a small SQL Server for developers. It comes with the "ASP.NET and web development" workload of Visual Studio, so you may already have it.

1. Clone this repo and open a terminal in its folder.
2. Let your browser trust the local https address. You only do this once per PC:
   ```
   dotnet dev-certs https --trust
   ```
3. Start the API:
   ```
   dotnet run --project src/TN.HealthPortal.API
   ```
4. Start the website in a second terminal:
   ```
   dotnet run --project src/TN.HealthPortal.Client
   ```
5. Open `http://localhost:5196` and log in with employee code `DEMO01`.

You don't have to set up a database: the first start of the API makes one in LocalDB, called `TN.HealthPortal`, and fills it with the sample data.

## How it's made

- **C# from front to back:** Blazor WebAssembly in the browser, an ASP.NET Core API behind it, and SQL Server through Entity Framework.
- **In layers:** the screens, the API, the rules and the data are separate projects, so each can change without the others.

Run the tests with `dotnet test src/TN.HealthPortal.sln`. They don't need a database.
