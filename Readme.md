
Create a new solution named IkeaCenter.GroceryMap and add the following projects to it.
----------------------------------------------------------------------------------------

1) Configure the following references.
Project	Add references to
Domain	None
Application	Domain
Infrastructure	Application, Domain
API	Application, Infrastructure

2) Create the following tables in the database.
Shelves – sample data
Id	RoomCode	RackCode	ShelfCode
1	RM01	RK01	SH01
2	RM01	RK01	SH02
3	RM01	RK02	SH01
4	RM02	RK01	SH01

Groceries – sample data
Id	GroceryCode	GroceryName	Quantity	ShelfId
1	GR001	Rice 5kg	50	1
2	GR002	Sugar 1kg	100	2
3	GR003	Cooking Oil	35	3
4	GR004	Wheat Flour	75	4

3) For testing our API visually, we can install Swagger UI.
Go to Tools → NuGet Package Manager → Package Manager Console.
Select IkeaCenter.GroceryMap.API as the default project.

PM> Install-Package Swashbuckle.AspNetCore.SwaggerUI
Restoring packages for D:\Develop\Dotnet\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj...
  GET https://api.nuget.org/v3-flatcontainer/swashbuckle.aspnetcore.swaggerui/index.json
  OK https://api.nuget.org/v3-flatcontainer/swashbuckle.aspnetcore.swaggerui/index.json 22ms
  GET https://api.nuget.org/v3-flatcontainer/swashbuckle.aspnetcore.swaggerui/11.0.1/swashbuckle.aspnetcore.swaggerui.11.0.1.nupkg
  OK https://api.nuget.org/v3-flatcontainer/swashbuckle.aspnetcore.swaggerui/11.0.1/swashbuckle.aspnetcore.swaggerui.11.0.1.nupkg 18ms
Installed Swashbuckle.AspNetCore.SwaggerUI 11.0.1 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\swashbuckle.aspnetcore.swaggerui\11.0.1 with content hash Mu0j015xm7W/Axz6J6bXrh+/qEiyUGQUIGrWWvivv732yO1LtnmyV3zRwWB1dOFvlrU/CWUZqIYe1+hIcsCacg==.
  CACHE https://api.nuget.org/v3/vulnerabilities/index.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/vulnerability.base.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/2026.12.03.11.39.26/vulnerability.update.json
Installing NuGet package Swashbuckle.AspNetCore.SwaggerUI 11.0.1.
Writing assets file to disk. Path: D:\Develop\Dotnet\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\project.assets.json
Restored D:\Develop\Dotnet\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj (in 693 ms).
Successfully installed 'Swashbuckle.AspNetCore.SwaggerUI 11.0.1' to IkeaCenter.GroceryMap.API
Executing nuget actions took 148 ms
Time Elapsed: 00:00:01.3190142


4) SwaggerUI is now installed. To use it, you need to configure it in the Program.cs file of your API project.
1. PM> Install-Package Microsoft.AspNetCore.OpenApi -Version 10.0.0
Restoring packages for D:\Develop\Dotnet\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj...
  GET https://api.nuget.org/v3-flatcontainer/microsoft.aspnetcore.openapi/index.json
  OK https://api.nuget.org/v3-flatcontainer/microsoft.aspnetcore.openapi/index.json 100ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.aspnetcore.openapi/10.0.0/microsoft.aspnetcore.openapi.10.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.aspnetcore.openapi/10.0.0/microsoft.aspnetcore.openapi.10.0.0.nupkg 51ms
Installed Microsoft.AspNetCore.OpenApi 10.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.aspnetcore.openapi\10.0.0 with content hash 0aqIF1t+sA2T62LIeMtXGSiaV7keGQaJnvwwmu+htQdjCaKYARfXAeqp4nHH9y2etpilyZ/tnQzZg4Ilmo/c4Q==.
  CACHE https://api.nuget.org/v3/vulnerabilities/index.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/vulnerability.base.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/2026.12.03.11.39.26/vulnerability.update.json
Installing NuGet package Microsoft.AspNetCore.OpenApi 10.0.0.
Generating MSBuild file D:\Develop\Dotnet\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\IkeaCenter.GroceryMap.API.csproj.nuget.g.targets.
Writing assets file to disk. Path: D:\Develop\Dotnet\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\project.assets.json
Restored D:\Develop\Dotnet\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj (in 486 ms).
Successfully uninstalled 'Microsoft.AspNetCore.OpenApi 10.0.15' from IkeaCenter.GroceryMap.API
Successfully uninstalled 'Microsoft.OpenApi 2.13.0' from IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.AspNetCore.OpenApi 10.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.OpenApi 2.0.0' to IkeaCenter.GroceryMap.API
Executing nuget actions took 331 ms
Time Elapsed: 00:00:00.8676624
PM> Install-Package Swashbuckle.AspNetCore.SwaggerUI
Restoring packages for D:\Develop\Dotnet\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj...
  CACHE https://api.nuget.org/v3/vulnerabilities/index.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/vulnerability.base.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/2026.12.03.11.39.26/vulnerability.update.json
Installing NuGet package Swashbuckle.AspNetCore.SwaggerUI 11.0.1.
Assets file has not changed. Skipping assets file writing. Path: D:\Develop\Dotnet\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\project.assets.json
Restored D:\Develop\Dotnet\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj (in 35 ms).
Executing nuget actions took 42 ms
Time Elapsed: 00:00:00.1111560
PM> 

Program.cs file configuration:
app.MapGet("/", () => Results.Redirect("/swagger"))
   .ExcludeFromDescription();
This resolves the root URL issue in your development environment by redirecting the browser to Swagger UI.

5) Now, you can run the API project and access Swagger UI by navigating to http://localhost:<port>/swagger in your web browser.
