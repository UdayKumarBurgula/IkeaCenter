
Create a new solution named IkeaCenter.GroceryMap and add the following projects to it.
----------------------------------------------------------------------------------------

----------------------------------------------------------------------
Phase 1 - GroceryMap microservice using .NET 10 and Clean Architecture:
        
1) Configure the following references.
Project	         Add references to
Domain	         None
Application	     Domain
Infrastructure	 Application, Domain
API	             Application, Infrastructure

Code First with EF Core Migrations is the better architectural choice.
Architecture criteria	            Our IkeaCenter project
--------------------------------------------------------------
Greenfield application	            Yes
Existing SQL Server database	    No, as currently planned
Microservices architecture	        Yes
Clean Architecture	                Yes
Domain entities already designed	Yes
Application owns the schema	        Yes, by design
Independent service deployment	    Planned
Docker and Kubernetes	            Planned
Frequent incremental development	Yes
Database schema versioning	        Required

Architecture decisions
Design decision	            Selected approach
------------------------------------------------
ORM	Entity                  Framework Core 10
Database	                SQL Server
Development approach	    Code First
Schema versioning	        EF Core Migrations
Entity configuration	    Fluent API
DbContext placement	        Infrastructure
Migrations placement	    Infrastructure
Repository lifetime	        Scoped
Database context lifetime	Scoped
Initial data	            EF Core seeding
Source control	            Git
Database ownership	        Database per microservice
API contracts	            Reuse Phase 1 contracts

2) The business hierarchy is:
IkeaCenter
 └── Warehouse
      ├── Room 01
      │    ├── Rack 01
      │    │    ├── Shelf 01
      │    │    └── Shelf 02
      │    └── Rack 02
      │         └── Shelf 01
      └── Room 02
           └── Rack 01
                └── Shelf 01

Create the following tables in the database.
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
Restoring packages for D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj...
  GET https://api.nuget.org/v3-flatcontainer/swashbuckle.aspnetcore.swaggerui/index.json
  OK https://api.nuget.org/v3-flatcontainer/swashbuckle.aspnetcore.swaggerui/index.json 22ms
  GET https://api.nuget.org/v3-flatcontainer/swashbuckle.aspnetcore.swaggerui/11.0.1/swashbuckle.aspnetcore.swaggerui.11.0.1.nupkg
  OK https://api.nuget.org/v3-flatcontainer/swashbuckle.aspnetcore.swaggerui/11.0.1/swashbuckle.aspnetcore.swaggerui.11.0.1.nupkg 18ms
Installed Swashbuckle.AspNetCore.SwaggerUI 11.0.1 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\swashbuckle.aspnetcore.swaggerui\11.0.1 with content hash Mu0j015xm7W/Axz6J6bXrh+/qEiyUGQUIGrWWvivv732yO1LtnmyV3zRwWB1dOFvlrU/CWUZqIYe1+hIcsCacg==.
  CACHE https://api.nuget.org/v3/vulnerabilities/index.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/vulnerability.base.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/2026.12.03.11.39.26/vulnerability.update.json
Installing NuGet package Swashbuckle.AspNetCore.SwaggerUI 11.0.1.
Writing assets file to disk. Path: D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\project.assets.json
Restored D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj (in 693 ms).
Successfully installed 'Swashbuckle.AspNetCore.SwaggerUI 11.0.1' to IkeaCenter.GroceryMap.API
Executing nuget actions took 148 ms
Time Elapsed: 00:00:01.3190142


4) SwaggerUI is now installed. To use it, you need to configure it in the Program.cs file of your API project.
1. PM> Install-Package Microsoft.AspNetCore.OpenApi -Version 10.0.0
Restoring packages for D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj...
  GET https://api.nuget.org/v3-flatcontainer/microsoft.aspnetcore.openapi/index.json
  OK https://api.nuget.org/v3-flatcontainer/microsoft.aspnetcore.openapi/index.json 100ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.aspnetcore.openapi/10.0.0/microsoft.aspnetcore.openapi.10.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.aspnetcore.openapi/10.0.0/microsoft.aspnetcore.openapi.10.0.0.nupkg 51ms
Installed Microsoft.AspNetCore.OpenApi 10.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.aspnetcore.openapi\10.0.0 with content hash 0aqIF1t+sA2T62LIeMtXGSiaV7keGQaJnvwwmu+htQdjCaKYARfXAeqp4nHH9y2etpilyZ/tnQzZg4Ilmo/c4Q==.
  CACHE https://api.nuget.org/v3/vulnerabilities/index.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/vulnerability.base.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/2026.12.03.11.39.26/vulnerability.update.json
Installing NuGet package Microsoft.AspNetCore.OpenApi 10.0.0.
Generating MSBuild file D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\IkeaCenter.GroceryMap.API.csproj.nuget.g.targets.
Writing assets file to disk. Path: D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\project.assets.json
Restored D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj (in 486 ms).
Successfully uninstalled 'Microsoft.AspNetCore.OpenApi 10.0.15' from IkeaCenter.GroceryMap.API
Successfully uninstalled 'Microsoft.OpenApi 2.13.0' from IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.AspNetCore.OpenApi 10.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.OpenApi 2.0.0' to IkeaCenter.GroceryMap.API
Executing nuget actions took 331 ms
Time Elapsed: 00:00:00.8676624
PM> Install-Package Swashbuckle.AspNetCore.SwaggerUI
Restoring packages for D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj...
  CACHE https://api.nuget.org/v3/vulnerabilities/index.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/vulnerability.base.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.11.30.23.39.07/2026.12.03.11.39.26/vulnerability.update.json
Installing NuGet package Swashbuckle.AspNetCore.SwaggerUI 11.0.1.
Assets file has not changed. Skipping assets file writing. Path: D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\project.assets.json
Restored D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj (in 35 ms).
Executing nuget actions took 42 ms
Time Elapsed: 00:00:00.1111560
PM> 

Program.cs file configuration:
app.MapGet("/", () => Results.Redirect("/swagger"))
   .ExcludeFromDescription();
This resolves the root URL issue in your development environment by redirecting the browser to Swagger UI.

5) Now, you can run the API project and access Swagger UI by navigating to http://localhost:<port>/swagger in your web browser.

6) Fix the following vulnerability if you encounter it:
NuGet package	                Installed version	Status
Microsoft.AspNetCore.OpenApi	10.0.0	            Vulnerability warning
Method 2 – Visual Studio NuGet Package Manager
Alternatively, you can use the Visual Studio interface:
1. Right-click IkeaCenter.GroceryMap.API.
2. Select Manage NuGet Packages.
3. Select the Installed tab.
4. Select Microsoft.AspNetCore.OpenApi.
5. Select version 11.0.0 and click Update.
6. Accept the license agreement if prompted.

7) Restore and update the packages using the NuGet Package Manager Console:
PM> dotnet restore 
  Determining projects to restore...
D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj : warning NU1903: Package 'Microsoft.OpenApi' 2.0.0 has a known high severity vulnerability, https://github.com/advisories/GHSA-v5pm-xwqc-g5wc [D:\CoreWebAPI\IkeaCenter\IkeaCenter.slnx]
  Restored D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj (in 1.47 sec).
  3 of 4 projects are up-to-date for restore.
PM> dotnet package list --vulnerable --include-transitive
  Determining projects to restore...
D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj : warning NU1903: Package 'Microsoft.OpenApi' 2.0.0 has a known high severity vulnerability, https://github.com/advisories/GHSA-v5pm-xwqc-g5wc [D:\CoreWebAPI\IkeaCenter\IkeaCenter.slnx]
  All projects are up-to-date for restore.

The following sources were used:
   https://api.nuget.org/v3/index.json
   C:\Program Files (x86)\Microsoft SDKs\NuGetPackages\

Project `IkeaCenter.GroceryMap.API` has the following vulnerable packages
   [net10.0]: 
   Transitive Package       Resolved   Severity   Advisory URL                                     
   > Microsoft.OpenApi      2.0.0      High       https://github.com/advisories/GHSA-v5pm-xwqc-g5wc

The given project `IkeaCenter.GroceryMap.Application` has no vulnerable packages given the current sources.
The given project `IkeaCenter.GroceryMap.Domain` has no vulnerable packages given the current sources.
The given project `IkeaCenter.GroceryMap.Infrastructure` has no vulnerable packages given the current sources.
PM> 

8) Manual tests from Visual studio 2026
D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.http

Complete Phase 1 - GroceryMap microservice using .NET 10 and Clean Architecture
---------------------------------------------------------------------------------

---------------------------------------------------------------------------------
Phase 2.1 – SQL Server and Entity Framework Core integration
---------------------------------------------------------------------------------

Phase 2.1 implementation checklist
Install EF Core 10 NuGet packages
Configure SQL Server connection string
Create GroceryMapDbContext
Create GroceryConfiguration using Fluent API
Create ShelfConfiguration using Fluent API
Configure primary keys, foreign keys and unique indexes
Configure initial seed data
Register DbContext using dependency injection
Generate InitialCreate migration
Apply migration to SQL Server
Verify database tables using SSMS
Replace in-memory repositories with EF Core repositories
Change repository lifetime from Singleton to Scoped
Retest all 15 existing HTTP requests
Verify data persistence after application restart
Commit Phase 2.1 changes to Git

Step 1: Install EF Core 10 NuGet packages
Required packages
NuGet package	                        Version	Target project
Microsoft.EntityFrameworkCore.SqlServer	10.0.15	Infrastructure
Microsoft.EntityFrameworkCore.Design	10.0.15	API
Microsoft.EntityFrameworkCore.Tools	    10.0.15	API
Keep the EF Core packages on the same version to avoid dependency conflicts.

Added D:\CoreWebAPI\IkeaCenter\NuGet.Config to resolve transitive package vulnerabilities in Microsoft.*, System.* and Swashbuckle.AspNetCore.* packages.

PM> Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 10.0.15 -ProjectName IkeaCenter.GroceryMap.Infrastructure
Restoring packages for D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.Infrastructure\IkeaCenter.GroceryMap.Infrastructure.csproj...
  GET https://api.nuget.org/v3-flatcontainer/microsoft.identity.client.nativeinterop/index.json
  OK https://api.nuget.org/v3-flatcontainer/microsoft.identity.client.nativeinterop/index.json 59ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.identity.client.nativeinterop/0.20.6/microsoft.identity.client.nativeinterop.0.20.6.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.identity.client.nativeinterop/0.20.6/microsoft.identity.client.nativeinterop.0.20.6.nupkg 57ms
Installed Microsoft.Identity.Client.NativeInterop 0.20.6 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.identity.client.nativeinterop\0.20.6 with content hash noyfdMfVxyWpM6xUDmlW6gUvZ5ci24z7Qoy15JvynTQfZV5vTD2NEdsnT5Gy4ngViwgdIp5iRjRy10jAKXFAgw==.
  GET https://api.nuget.org/v3/vulnerabilities/index.json
  OK https://api.nuget.org/v3/vulnerabilities/index.json 272ms
  GET https://api.nuget.org/v3-vulnerabilities/2026.12.03.23.44.28/vulnerability.base.json
  GET https://api.nuget.org/v3-vulnerabilities/2026.12.03.23.44.28/2026.12.03.23.44.28/vulnerability.update.json
  OK https://api.nuget.org/v3-vulnerabilities/2026.12.03.23.44.28/vulnerability.base.json 258ms
  OK https://api.nuget.org/v3-vulnerabilities/2026.12.03.23.44.28/2026.12.03.23.44.28/vulnerability.update.json 332ms
Installing NuGet package Microsoft.EntityFrameworkCore.SqlServer 10.0.15.
Generating MSBuild file D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.Infrastructure\obj\IkeaCenter.GroceryMap.Infrastructure.csproj.nuget.g.props.
Generating MSBuild file D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.Infrastructure\obj\IkeaCenter.GroceryMap.Infrastructure.csproj.nuget.g.targets.
Writing assets file to disk. Path: D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.Infrastructure\obj\project.assets.json
Restored D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.Infrastructure\IkeaCenter.GroceryMap.Infrastructure.csproj (in 7.64 sec).
Successfully installed 'Azure.Core 1.50.0' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Azure.Identity 1.17.1' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Bcl.AsyncInterfaces 8.0.0' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Data.SqlClient 6.1.7' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Data.SqlClient.SNI.runtime 6.0.3' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.EntityFrameworkCore 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.EntityFrameworkCore.Abstractions 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.EntityFrameworkCore.Analyzers 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.EntityFrameworkCore.Relational 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.EntityFrameworkCore.SqlServer 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Extensions.Caching.Abstractions 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Extensions.Caching.Memory 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Extensions.Configuration.Abstractions 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Extensions.DependencyInjection 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Extensions.DependencyInjection.Abstractions 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Extensions.Logging 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Extensions.Logging.Abstractions 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Extensions.Options 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Extensions.Primitives 10.0.15' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Identity.Client 4.84.2' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Identity.Client.Broker 4.84.2' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Identity.Client.Extensions.Msal 4.78.0' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.Identity.Client.NativeInterop 0.20.6' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.IdentityModel.Abstractions 8.14.0' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.IdentityModel.JsonWebTokens 7.7.1' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.IdentityModel.Logging 7.7.1' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.IdentityModel.Protocols 7.7.1' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.IdentityModel.Protocols.OpenIdConnect 7.7.1' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.IdentityModel.Tokens 7.7.1' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'Microsoft.SqlServer.Server 1.0.0' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'System.ClientModel 1.8.0' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'System.Configuration.ConfigurationManager 9.0.11' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'System.Diagnostics.EventLog 9.0.11' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'System.IdentityModel.Tokens.Jwt 7.7.1' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'System.Memory.Data 8.0.1' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'System.Security.Cryptography.Pkcs 10.0.13' to IkeaCenter.GroceryMap.Infrastructure
Successfully installed 'System.Security.Cryptography.ProtectedData 9.0.11' to IkeaCenter.GroceryMap.Infrastructure
Assets file has not changed. Skipping assets file writing. Path: D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\project.assets.json
Restored D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj (in 2 ms).

NuGet Config files used:
    D:\CoreWebAPI\IkeaCenter\NuGet.Config
    C:\Users\uday\AppData\Roaming\NuGet\NuGet.Config
    C:\Program Files (x86)\NuGet\Config\Microsoft.VisualStudio.FallbackLocation.config
    C:\Program Files (x86)\NuGet\Config\Microsoft.VisualStudio.Offline.config

Feeds used:
    https://api.nuget.org/v3/index.json
Executing nuget actions took 547 ms
Time Elapsed: 00:00:09.0322794
PM> 

PM> Install-Package Microsoft.EntityFrameworkCore.Design -Version 10.0.15 -ProjectName IkeaCenter.GroceryMap.API
Restoring packages for D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj...
  GET https://api.nuget.org/v3-flatcontainer/microsoft.entityframeworkcore.design/index.json
  OK https://api.nuget.org/v3-flatcontainer/microsoft.entityframeworkcore.design/index.json 85ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.entityframeworkcore.design/10.0.15/microsoft.entityframeworkcore.design.10.0.15.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.entityframeworkcore.design/10.0.15/microsoft.entityframeworkcore.design.10.0.15.nupkg 66ms
  GET https://api.nuget.org/v3-flatcontainer/humanizer.core/index.json
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.csharp.workspaces/index.json
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.workspaces.msbuild/index.json
  GET https://api.nuget.org/v3-flatcontainer/microsoft.extensions.dependencymodel/index.json
  GET https://api.nuget.org/v3-flatcontainer/mono.texttemplating/index.json
  GET https://api.nuget.org/v3-flatcontainer/microsoft.build.framework/index.json
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.csharp/index.json
  GET https://api.nuget.org/v3-flatcontainer/newtonsoft.json/index.json
  OK https://api.nuget.org/v3-flatcontainer/newtonsoft.json/index.json 102ms
  GET https://api.nuget.org/v3-flatcontainer/newtonsoft.json/13.0.4/newtonsoft.json.13.0.4.nupkg
  OK https://api.nuget.org/v3-flatcontainer/mono.texttemplating/index.json 117ms
  GET https://api.nuget.org/v3-flatcontainer/mono.texttemplating/3.0.0/mono.texttemplating.3.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/mono.texttemplating/3.0.0/mono.texttemplating.3.0.0.nupkg 33ms
  OK https://api.nuget.org/v3-flatcontainer/newtonsoft.json/13.0.4/newtonsoft.json.13.0.4.nupkg 45ms
  OK https://api.nuget.org/v3-flatcontainer/humanizer.core/index.json 299ms
  GET https://api.nuget.org/v3-flatcontainer/humanizer.core/2.14.1/humanizer.core.2.14.1.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.workspaces.msbuild/index.json 310ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.workspaces.msbuild/5.0.0/microsoft.codeanalysis.workspaces.msbuild.5.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.workspaces.msbuild/5.0.0/microsoft.codeanalysis.workspaces.msbuild.5.0.0.nupkg 26ms
  OK https://api.nuget.org/v3-flatcontainer/microsoft.extensions.dependencymodel/index.json 343ms
  OK https://api.nuget.org/v3-flatcontainer/humanizer.core/2.14.1/humanizer.core.2.14.1.nupkg 42ms
  OK https://api.nuget.org/v3-flatcontainer/microsoft.build.framework/index.json 343ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.extensions.dependencymodel/10.0.15/microsoft.extensions.dependencymodel.10.0.15.nupkg
  GET https://api.nuget.org/v3-flatcontainer/microsoft.build.framework/18.0.2/microsoft.build.framework.18.0.2.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.build.framework/18.0.2/microsoft.build.framework.18.0.2.nupkg 89ms
  OK https://api.nuget.org/v3-flatcontainer/microsoft.extensions.dependencymodel/10.0.15/microsoft.extensions.dependencymodel.10.0.15.nupkg 339ms
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.csharp/index.json 1034ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.csharp/5.0.0/microsoft.codeanalysis.csharp.5.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.csharp/5.0.0/microsoft.codeanalysis.csharp.5.0.0.nupkg 72ms
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.csharp.workspaces/index.json 1915ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.csharp.workspaces/5.0.0/microsoft.codeanalysis.csharp.workspaces.5.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.csharp.workspaces/5.0.0/microsoft.codeanalysis.csharp.workspaces.5.0.0.nupkg 19ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.common/index.json
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.workspaces.common/index.json
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.analyzers/index.json
  GET https://api.nuget.org/v3-flatcontainer/system.composition/index.json
  GET https://api.nuget.org/v3-flatcontainer/microsoft.build.framework/17.11.31/microsoft.build.framework.17.11.31.nupkg
  GET https://api.nuget.org/v3-flatcontainer/microsoft.visualstudio.solutionpersistence/index.json
  GET https://api.nuget.org/v3-flatcontainer/newtonsoft.json/13.0.3/newtonsoft.json.13.0.3.nupkg
  GET https://api.nuget.org/v3-flatcontainer/system.codedom/index.json
  OK https://api.nuget.org/v3-flatcontainer/microsoft.build.framework/17.11.31/microsoft.build.framework.17.11.31.nupkg 12ms
  OK https://api.nuget.org/v3-flatcontainer/newtonsoft.json/13.0.3/newtonsoft.json.13.0.3.nupkg 15ms
  OK https://api.nuget.org/v3-flatcontainer/system.composition/index.json 21ms
  GET https://api.nuget.org/v3-flatcontainer/system.composition/9.0.0/system.composition.9.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.common/index.json 59ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.common/5.0.0/microsoft.codeanalysis.common.5.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/system.composition/9.0.0/system.composition.9.0.0.nupkg 38ms
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.common/5.0.0/microsoft.codeanalysis.common.5.0.0.nupkg 39ms
  OK https://api.nuget.org/v3-flatcontainer/system.codedom/index.json 233ms
  GET https://api.nuget.org/v3-flatcontainer/system.codedom/6.0.0/system.codedom.6.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/system.codedom/6.0.0/system.codedom.6.0.0.nupkg 29ms
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.analyzers/index.json 683ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.analyzers/3.11.0/microsoft.codeanalysis.analyzers.3.11.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.analyzers/3.11.0/microsoft.codeanalysis.analyzers.3.11.0.nupkg 30ms
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.workspaces.common/index.json 761ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.workspaces.common/5.0.0/microsoft.codeanalysis.workspaces.common.5.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.codeanalysis.workspaces.common/5.0.0/microsoft.codeanalysis.workspaces.common.5.0.0.nupkg 55ms
  OK https://api.nuget.org/v3-flatcontainer/microsoft.visualstudio.solutionpersistence/index.json 1361ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.visualstudio.solutionpersistence/1.0.52/microsoft.visualstudio.solutionpersistence.1.0.52.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.visualstudio.solutionpersistence/1.0.52/microsoft.visualstudio.solutionpersistence.1.0.52.nupkg 32ms
  GET https://api.nuget.org/v3-flatcontainer/system.composition.attributedmodel/index.json
  GET https://api.nuget.org/v3-flatcontainer/system.composition.hosting/index.json
  GET https://api.nuget.org/v3-flatcontainer/system.composition.convention/index.json
  GET https://api.nuget.org/v3-flatcontainer/system.composition.runtime/index.json
  GET https://api.nuget.org/v3-flatcontainer/system.composition.typedparts/index.json
  OK https://api.nuget.org/v3-flatcontainer/system.composition.attributedmodel/index.json 126ms
  GET https://api.nuget.org/v3-flatcontainer/system.composition.attributedmodel/9.0.0/system.composition.attributedmodel.9.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/system.composition.attributedmodel/9.0.0/system.composition.attributedmodel.9.0.0.nupkg 15ms
  OK https://api.nuget.org/v3-flatcontainer/system.composition.runtime/index.json 153ms
  OK https://api.nuget.org/v3-flatcontainer/system.composition.convention/index.json 157ms
  GET https://api.nuget.org/v3-flatcontainer/system.composition.runtime/9.0.0/system.composition.runtime.9.0.0.nupkg
  GET https://api.nuget.org/v3-flatcontainer/system.composition.convention/9.0.0/system.composition.convention.9.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/system.composition.typedparts/index.json 170ms
  GET https://api.nuget.org/v3-flatcontainer/system.composition.typedparts/9.0.0/system.composition.typedparts.9.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/system.composition.convention/9.0.0/system.composition.convention.9.0.0.nupkg 19ms
  OK https://api.nuget.org/v3-flatcontainer/system.composition.runtime/9.0.0/system.composition.runtime.9.0.0.nupkg 23ms
  OK https://api.nuget.org/v3-flatcontainer/system.composition.typedparts/9.0.0/system.composition.typedparts.9.0.0.nupkg 20ms
  OK https://api.nuget.org/v3-flatcontainer/system.composition.hosting/index.json 244ms
  GET https://api.nuget.org/v3-flatcontainer/system.composition.hosting/9.0.0/system.composition.hosting.9.0.0.nupkg
  OK https://api.nuget.org/v3-flatcontainer/system.composition.hosting/9.0.0/system.composition.hosting.9.0.0.nupkg 14ms
Installed Microsoft.EntityFrameworkCore.Design 10.0.15 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.entityframeworkcore.design\10.0.15 with content hash qCTGE4sLT4BJECCedcx5AYXlj9cc3mDgtWyxyeGAQxxpxSFh0nJ0tb/8djU/nVdtILlrXSWAisMeMOIFfPO1WA==.
Installed Mono.TextTemplating 3.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\mono.texttemplating\3.0.0 with content hash YqueG52R/Xej4VVbKuRIodjiAhV0HR/XVbLbNrJhCZnzjnSjgMJ/dCdV0akQQxavX6hp/LC6rqLGLcXeQYU7XA==.
Installed System.CodeDom 6.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\system.codedom\6.0.0 with content hash CPc6tWO1LAer3IzfZufDBRL+UZQcj5uS207NHALQzP84Vp/z6wF0Aa0YZImOQY8iStY0A2zI/e3ihKNPfUm8XA==.
Installed System.Composition.TypedParts 9.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\system.composition.typedparts\9.0.0 with content hash aRZlojCCGEHDKqh43jaDgaVpYETsgd7Nx4g1zwLKMtv4iTo0627715ajEFNpEEBTgLmvZuv8K0EVxc3sM4NWJA==.
Installed System.Composition.AttributedModel 9.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\system.composition.attributedmodel\9.0.0 with content hash iri00l/zIX9g4lHMY+Nz0qV1n40+jFYAmgsaiNn16xvt2RDwlqByNG4wgblagnDYxm3YSQQ0jLlC/7Xlk9CzyA==.
Installed System.Composition.Convention 9.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\system.composition.convention\9.0.0 with content hash +vuqVP6xpi582XIjJi6OCsIxuoTZfR0M7WWufk3uGDeCl3wGW6KnpylUJ3iiXdPByPE0vR5TjJgR6hDLez4FQg==.
Installed System.Composition.Runtime 9.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\system.composition.runtime\9.0.0 with content hash w1HOlQY1zsOWYussjFGZCEYF2UZXgvoYnS94NIu2CBnAGMbXFAX8PY8c92KwUItPmowal68jnVLBCzdrWLeEKA==.
Installed Microsoft.Build.Framework 17.11.31 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.build.framework\17.11.31 with content hash 9bGe48OGm0EO69HHpex0shnNLH7ZEB4Nwj7mofeLUoQcl9NeuIJe9F9dawKJF3E0bf5qPTwH/v3eyCXgMD4HuA==.
Installed Microsoft.Build.Framework 18.0.2 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.build.framework\18.0.2 with content hash sOSb+0J4G/jCBW/YqmRuL0eOMXgfw1KQLdC9TkbvfA5xs7uNm+PBQXJCOzSJGXtZcZrtXozcwxPmUiRUbmd7FA==.
Installed Microsoft.CodeAnalysis.CSharp.Workspaces 5.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.codeanalysis.csharp.workspaces\5.0.0 with content hash Al/Q8B+yO8odSqGVpSvrShMFDvlQdIBU//F3E6Rb0YdiLSALE9wh/pvozPNnfmh5HDnvU+mkmSjpz4hQO++jaA==.
Installed System.Composition.Hosting 9.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\system.composition.hosting\9.0.0 with content hash OFqSeFeJYr7kHxDfaViGM1ymk7d4JxK//VSoNF9Ux0gpqkLsauDZpu89kTHHNdCWfSljbFcvAafGyBoY094btQ==.
Installed Microsoft.CodeAnalysis.Workspaces.MSBuild 5.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.codeanalysis.workspaces.msbuild\5.0.0 with content hash /G+LVoAGMz6Ae8nm+PGLxSw+F5RjYx/J7irbTO5uKAPw1bxHyQJLc/YOnpDxt+EpPtYxvC9wvBsg/kETZp1F9Q==.
Installed Newtonsoft.Json 13.0.3 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\newtonsoft.json\13.0.3 with content hash HrC5BXdl00IP9zeV+0Z848QWPAoCr9P3bDEZguI+gkLcBKAOxix/tLEAAHC+UvDNPv4a2d18lOReHMOagPa+zQ==.
Installed System.Composition 9.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\system.composition\9.0.0 with content hash 3Djj70fFTraOarSKmRnmRy/zm4YurICm+kiCtI0dYRqGJnLX6nJ+G3WYuFJ173cAPax/gh96REcbNiVqcrypFQ==.
Installed Newtonsoft.Json 13.0.4 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\newtonsoft.json\13.0.4 with content hash pdgNNMai3zv51W5aq268sujXUyx7SNdE2bj1wZcWjAQrKMFZV260lbqYop1d2GM67JI1huLRwxo9ZqnfF/lC6A==.
Installed Microsoft.VisualStudio.SolutionPersistence 1.0.52 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.visualstudio.solutionpersistence\1.0.52 with content hash oNv2JtYXhpdJrX63nibx1JT3uCESOBQ1LAk7Dtz/sr0+laW0KRM6eKp4CZ3MHDR2siIkKsY8MmUkeP5DKkQQ5w==.
Installed Microsoft.Extensions.DependencyModel 10.0.15 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.extensions.dependencymodel\10.0.15 with content hash 087ome/PndkacsUGmB6OoTyhQ3UwoSRqv9odKbvdD4h3o6TqSIVIK/v1WaNKZ/oiMUVuMcV0l2yXdt55RHRxGw==.
Installed Microsoft.CodeAnalysis.Common 5.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.codeanalysis.common\5.0.0 with content hash ZXRAdvH6GiDeHRyd3q/km8Z44RoM6FBWHd+gen/la81mVnAdHTEsEkO5J0TCNXBymAcx5UYKt5TvgKBhaLJEow==.
Installed Humanizer.Core 2.14.1 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\humanizer.core\2.14.1 with content hash lQKvtaTDOXnoVJ20ibTuSIOf2i0uO0MPbDhd1jm238I+U/2ZnRENj0cktKZhtchBMtCUSRQ5v4xBCUbKNmyVMw==.
Installed Microsoft.CodeAnalysis.Workspaces.Common 5.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.codeanalysis.workspaces.common\5.0.0 with content hash ZbUmIvT6lqTNKiv06Jl5wf0MTMi1vQ1oH7ou4CLcs2C/no/L7EhP3T8y3XXvn9VbqMcJaJnEsNA1jwYUMgc5jg==.
Installed Microsoft.CodeAnalysis.CSharp 5.0.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.codeanalysis.csharp\5.0.0 with content hash 5DSyJ9bk+ATuDy7fp2Zt0mJStDVKbBoiz1DyfAwSa+k4H4IwykAUcV3URelw5b8/iVbfSaOwkwmPUZH6opZKCw==.
Installed Microsoft.CodeAnalysis.Analyzers 3.11.0 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.codeanalysis.analyzers\3.11.0 with content hash v/EW3UE8/lbEYHoC2Qq7AR/DnmvpgdtAMndfQNmpuIMx/Mto8L5JnuCfdBYtgvalQOtfNCnxFejxuRrryvUTsg==.
  CACHE https://api.nuget.org/v3/vulnerabilities/index.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.12.03.23.44.28/vulnerability.base.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.12.03.23.44.28/2026.12.03.23.44.28/vulnerability.update.json
Installing NuGet package Microsoft.EntityFrameworkCore.Design 10.0.15.
Generating MSBuild file D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\IkeaCenter.GroceryMap.API.csproj.nuget.g.props.
Generating MSBuild file D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\IkeaCenter.GroceryMap.API.csproj.nuget.g.targets.
Writing assets file to disk. Path: D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\project.assets.json
Restored D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj (in 15.21 sec).
Successfully installed 'Humanizer.Core 2.14.1' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.Build.Framework 18.0.2' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.CodeAnalysis.Analyzers 3.11.0' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.CodeAnalysis.Common 5.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.CodeAnalysis.CSharp 5.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.CodeAnalysis.CSharp.Workspaces 5.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.CodeAnalysis.Workspaces.Common 5.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.CodeAnalysis.Workspaces.MSBuild 5.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.EntityFrameworkCore.Design 10.0.15' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.Extensions.DependencyModel 10.0.15' to IkeaCenter.GroceryMap.API
Successfully installed 'Microsoft.VisualStudio.SolutionPersistence 1.0.52' to IkeaCenter.GroceryMap.API
Successfully installed 'Mono.TextTemplating 3.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'Newtonsoft.Json 13.0.4' to IkeaCenter.GroceryMap.API
Successfully installed 'System.CodeDom 6.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'System.Composition 9.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'System.Composition.AttributedModel 9.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'System.Composition.Convention 9.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'System.Composition.Hosting 9.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'System.Composition.Runtime 9.0.0' to IkeaCenter.GroceryMap.API
Successfully installed 'System.Composition.TypedParts 9.0.0' to IkeaCenter.GroceryMap.API
Executing nuget actions took 241 ms
Time Elapsed: 00:00:15.7776490
PM> Install-Package Microsoft.EntityFrameworkCore.Tools -Version 10.0.15 -ProjectName IkeaCenter.GroceryMap.API
Restoring packages for D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj...
  GET https://api.nuget.org/v3-flatcontainer/microsoft.entityframeworkcore.tools/index.json
  OK https://api.nuget.org/v3-flatcontainer/microsoft.entityframeworkcore.tools/index.json 165ms
  GET https://api.nuget.org/v3-flatcontainer/microsoft.entityframeworkcore.tools/10.0.15/microsoft.entityframeworkcore.tools.10.0.15.nupkg
  OK https://api.nuget.org/v3-flatcontainer/microsoft.entityframeworkcore.tools/10.0.15/microsoft.entityframeworkcore.tools.10.0.15.nupkg 35ms
Installed Microsoft.EntityFrameworkCore.Tools 10.0.15 from https://api.nuget.org/v3/index.json to C:\Users\uday\.nuget\packages\microsoft.entityframeworkcore.tools\10.0.15 with content hash Bt4XAuvcawtLn61wzS2wOC5iVO4PnY37A7LgrmogYNW/iwl8bnb7CD9hi89OIU1n9d+wiPzCW3WubbDU4KwXog==.
  CACHE https://api.nuget.org/v3/vulnerabilities/index.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.12.03.23.44.28/vulnerability.base.json
  CACHE https://api.nuget.org/v3-vulnerabilities/2026.12.03.23.44.28/2026.12.03.23.44.28/vulnerability.update.json
Installing NuGet package Microsoft.EntityFrameworkCore.Tools 10.0.15.
Generating MSBuild file D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\IkeaCenter.GroceryMap.API.csproj.nuget.g.props.
Writing assets file to disk. Path: D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\obj\project.assets.json
Restored D:\CoreWebAPI\IkeaCenter\IkeaCenter.GroceryMap.API\IkeaCenter.GroceryMap.API.csproj (in 391 ms).
Successfully installed 'Microsoft.EntityFrameworkCore.Tools 10.0.15' to IkeaCenter.GroceryMap.API
Executing script file 'C:\Users\uday\.nuget\packages\microsoft.entityframeworkcore.tools\10.0.15\tools\init.ps1'
Executing nuget actions took 345 ms
Time Elapsed: 00:00:00.7467314
PM> 

========== Rebuild All: 4 succeeded, 0 failed, 0 skipped ==========
========== Rebuild completed at 8:46 AM and took 09.485 seconds ==========

PM> dotnet package list --vulnerable --include-transitive
  Determining projects to restore...
  All projects are up-to-date for restore.

The following sources were used:
   https://api.nuget.org/v3/index.json

The given project `IkeaCenter.GroceryMap.API` has no vulnerable packages given the current sources.
The given project `IkeaCenter.GroceryMap.Application` has no vulnerable packages given the current sources.
The given project `IkeaCenter.GroceryMap.Domain` has no vulnerable packages given the current sources.
The given project `IkeaCenter.GroceryMap.Infrastructure` has no vulnerable packages given the current sources.
PM> 


Clean Architecture folder structure
-------------------------------------------------------------
IkeaCenter
│
├── IkeaCenter.GroceryMap.API
│   ├── Controllers
│   │   └── GroceryMapController.cs
│   ├── Program.cs                  [Modify]
│   └── appsettings.json            [Modify]
│
├── IkeaCenter.GroceryMap.Application
│   ├── DTOs
│   ├── Interfaces
│   └── Services
│
├── IkeaCenter.GroceryMap.Domain
│   └── Entities
│       ├── Grocery.cs
│       └── Shelf.cs
│
└── IkeaCenter.GroceryMap.Infrastructure
    ├── Persistence                 [New]
    │   ├── GroceryMapDbContext.cs 
    │   ├── Configurations
    │   │   ├── GroceryConfiguration.cs
    │   │   └── ShelfConfiguration.cs
    │   └── Migrations
    │       ├── InitialCreate.cs
    │       ├── InitialCreate.Designer.cs
    │       └── GroceryMapDbContextModelSnapshot.cs
    │
    └── Repositories
        ├── GroceryRepository.cs     [Modify]
        └── ShelfRepository.cs       [Modify]


        
Important concepts
Concept	                            Responsibility
------------------------------------------------------------
DbContext	                        Manages database interaction and change tracking
DbSet	                            Represents a collection of database entities
DbContextOptions	                Contains database provider and configuration
OnModelCreating	                    Configures the EF Core model
ApplyConfigurationsFromAssembly	    Discovers Fluent API configuration classes
SaveChangesAsync	                Persists tracked changes to the database


Explain the database configuration
Fluent API method	        SQL Server behavior
--------------------------------------------------------
ToTable()	                Defines table name
HasKey()	                Primary key
ValueGeneratedOnAdd()	    Generated ID
IsRequired()	            NOT NULL
HasMaxLength(30)	        nvarchar(30)
HasIndex().IsUnique()	    Unique index
HasForeignKey()	Foreign     key relationship
HasCheckConstraint()	    Database validation
HasDefaultValueSql()	    SQL default value
HasData()	                Model-managed seed data

Why database-level constraints?
---------------------------------------------
Application validation alone is insufficient because multiple HTTP requests or external database operations may occur concurrently.

We enforce data integrity at three levels:
(A) API validation
Required fields, quantity range and string length.
(B) Application validation
Valid shelf and business rules.
(C) SQL Server constraints
Primary key, foreign key, unique index and check constraint.


IkeaCenter\IkeaCenter.GroceryMap.Infrastructure\Configurations\ShelfConfiguration.cs Why composite unique index?
-------------------------------------------------------------------------------------------------------------------
The same shelf code may exist inside different racks or rooms.
RoomCode	RackCode	ShelfCode	Allowed?
RM01	RK01	SH01	Yes
RM01	RK01	SH02	Yes
RM01	RK02	SH01	Yes
RM02	RK01	SH01	Yes
RM01	RK01	SH01	No – duplicate

The combination of RoomCode, RackCode and ShelfCode must be unique.

Option 1: Seed data is part of Infrastructure project> Configuration > EntityConfiguration class 
-------------------------------------------------------------------------------------------------------

Step 8. Generate InitialCreate migration
---------------------------------------------------------------------------------------------------
Open Package Manager Console.
Set the API project as the startup project and execute:
$env:ASPNETCORE_ENVIRONMENT = "Development"

Verify that EF Core can discover our DbContext:
Get-DbContext -Project IkeaCenter.GroceryMap.Infrastructure -StartupProject IkeaCenter.GroceryMap.API

Generate the migration:
Add-Migration InitialCreate -Project IkeaCenter.GroceryMap.Infrastructure -StartupProject IkeaCenter.GroceryMap.API -Context GroceryMapDbContext -OutputDir Persistence/Migrations

EF Core supports separate startup and migration target projects.
8.1 Expected generated files
 IkeaCenter.GroceryMap.Infrastructure
 Persistence
    Configurations
        Migrations
            <timestamp>_InitialCreate.cs
            <timestamp>_InitialCreate.Designer.cs
            GroceryMapDbContextModelSnapshot.cs
        GroceryMapDbContext.cs

8.2 Understand migration files
Generated file	                Responsibility
InitialCreate.cs	            Up and Down schema operations
InitialCreate.Designer.cs	    Metadata for this migration
ModelSnapshot.cs	            Current EF Core model representation

Up method:
Used to apply changes, such as creating tables, indexes and constraints.
Down method:
Used to reverse migration changes. Reverting the initial migration would drop the created tables and could destroy data.
ModelSnapshot:
EF Core compares the current model with the snapshot when generating subsequent migrations.

8.3 Review the SQL before applying
Script-Migration -Project IkeaCenter.GroceryMap.Infrastructure -StartupProject IkeaCenter.GroceryMap.API -Context GroceryMapDbContext
Review the generated SQL for table creation, seed data, indexes and foreign key constraints.

Step 9: Apply migration to SQL Server
Execute:
Update-Database -Project IkeaCenter.GroceryMap.Infrastructure -StartupProject IkeaCenter.GroceryMap.API -Context GroceryMapDbContext

Expected console output will be similar to:
----------------------------------------------------------
Build started...
Build succeeded.

Applying migration '..._InitialCreate'.

Creating table 'Shelves'.
Creating table 'Groceries'.
Creating indexes.
Inserting seed data.

Done.

This is illustrative output; the actual EF Core log format may differ.

Verify migration history:
Get-Migration -Project IkeaCenter.GroceryMap.Infrastructure -StartupProject IkeaCenter.GroceryMap.API -Context GroceryMapDbContext

Update-Database applies pending migrations to the configured database.

Step 10: Verify SQL Server tables using SSMS
Open SSMS → Databases → Refresh.
    SQL Server
        Databases
            IkeaCenterGroceryMapDb
             Tables
                dbo.__EFMigrationsHistory
                dbo.Groceries
                dbo.Shelves

Execute the following SQL queries:
USE IkeaCenterGroceryMapDb;
GO
SELECT * FROM dbo.Groceries;
SELECT * FROM dbo.Shelves;
SELECT * FROM dbo.__EFMigrationsHistory;

Expected Groceries data
Id	GroceryCode	GroceryName	Quantity	ShelfId
1	GR001	Rice 5kg	50	1
2	GR002	Sugar 1kg	100	2
3	GR003	Cooking Oil	35	3
4	GR004	Wheat Flour	75	4

Expected Shelves data
Id	RoomCode	RackCode	ShelfCode	IsActive
1	RM01	RK01	SH01	1
2	RM01	RK01	SH02	1
3	RM01	RK02	SH01	1
4	RM02	RK01	SH01	1

Verify table relationship using SQL JOIN
SELECT
    g.Id,
    g.GroceryCode,
    g.GroceryName,
    g.Quantity,
    s.RoomCode,
    s.RackCode,
    s.ShelfCode
FROM dbo.Groceries AS g
INNER JOIN dbo.Shelves AS s
    ON g.ShelfId = s.Id
ORDER BY g.Id;


This is equivalent to the logical join we implemented in our Phase 1 Application service.

Step 11: Replace in-memory repositories with EF Core
Once both database tables are verified, replace the existing repository implementations.

Our repository interfaces will remain unchanged.

Step 11: Replace in-memory repositories with EF Core
Once both database tables are verified, replace the existing repository implementations.

Our repository interfaces will remain unchanged.
11.1 Update GroceryRepository.cs

File: Infrastructure/Repositories/GroceryRepository.cs
---------------------------------------------------
using IkeaCenter.GroceryMap.Application.Interfaces;
using IkeaCenter.GroceryMap.Domain.Entities;
using IkeaCenter.GroceryMap.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace IkeaCenter.GroceryMap.Infrastructure.Repositories;

public class GroceryRepository : IGroceryRepository
{
    private readonly GroceryMapDbContext _context;

    public GroceryRepository(
        GroceryMapDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Grocery>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Groceries
            .AsNoTracking()
            .OrderBy(g => g.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Grocery?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await _context.Groceries
            .AsNoTracking()
            .FirstOrDefaultAsync(
                g => g.Id == id,
                cancellationToken);
    }

    public async Task<Grocery?> AddAsync(
        Grocery grocery,
        CancellationToken cancellationToken)
    {
        var exists = await _context.Groceries
            .AnyAsync(
                g => g.GroceryCode == grocery.GroceryCode,
                cancellationToken);

        if (exists)
            return null;

        _context.Groceries.Add(grocery);

        try
        {
            await _context.SaveChangesAsync(
                cancellationToken);

            return grocery;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlEx
                && sqlEx.Number is 2601 or 2627)
        {
            _context.Entry(grocery).State =
                EntityState.Detached;

            return null;
        }
    }
}

The initial AnyAsync() check alone cannot guarantee uniqueness because both requests could execute it before either inserts a record.

The SQL Server unique index provides the final protection.

We catch SQL Server duplicate-key errors and return null, preserving our existing Phase 1 service contract.

For now, this mapping assumes the duplicate-key failure during grocery insertion represents a grocery code conflict. If we add more unique constraints, we should refine this error handling.
11.3 Update ShelfRepository.cs

File: Infrastructure/Repositories/ShelfRepository.cs
-------------------------------------------------------
using IkeaCenter.GroceryMap.Application.Interfaces;
using IkeaCenter.GroceryMap.Domain.Entities;
using IkeaCenter.GroceryMap.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IkeaCenter.GroceryMap.Infrastructure.Repositories;

public class ShelfRepository : IShelfRepository
{
    private readonly GroceryMapDbContext _context;

    public ShelfRepository(
        GroceryMapDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Shelf>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Shelves
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Shelf?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await _context.Shelves
            .AsNoTracking()
            .FirstOrDefaultAsync(
                s => s.Id == id,
                cancellationToken);
    }
}

11.4 Phase 1 vs Phase 2 repository implementation
Operation	Phase 1	Phase 2.1
Storage	List<Grocery>	SQL Server
Get all	ToList()	ToListAsync()
Get by ID	FirstOrDefault()	FirstOrDefaultAsync()
Add	List.Add()	DbSet.Add()
Save changes	Immediate memory update	SaveChangesAsync()
Duplicate protection	Lock	Database unique index
ID generation	Max(Id) + 1	SQL Server Identity
Lifetime	Singleton	Scoped
Data persistence	Until restart	Persistent


Step 12: Change dependency injection lifetime
This is a very important architectural change.

Open Program.cs.

Remove:
builder.Services.AddSingleton<
    IGroceryRepository, GroceryRepository>();

builder.Services.AddSingleton<
    IShelfRepository, ShelfRepository>();


Replace with:
builder.Services.AddScoped<
    IGroceryRepository, GroceryRepository>();

builder.Services.AddScoped<
    IShelfRepository, ShelfRepository>();


Retain:
builder.Services.AddScoped<
    IGroceryMapService, GroceryMapService>();


12.1 Final dependency injection flow
IkeaCenter\docs\Seed_Option1.svg"

Interview question: Why can't we register EF Core repositories as Singleton?
AddDbContext() registers the DbContext as Scoped by default.

If a Singleton repository consumes a Scoped DbContext, it creates a captive dependency.

Additionally, DbContext is not thread-safe and must not be used concurrently by multiple requests.

Therefore, our repositories and application service will be Scoped.

Step 13: Retest all 15 existing HTTP requests
We do not need to recreate the .http file.

Open:
IkeaCenter.GroceryMap.API.http
Restart the application and execute the existing requests.

IkeaCenter\docs\Seed_Option1_Screen2.svg

Architectural improvements planned for the next stage
Our current Application service loads grocery and shelf collections separately and joins them in memory. It is acceptable for this small learning application, but it will not scale efficiently with millions of records.

In Phase 2.2, we will improve this using database-side projections, joins, pagination and filtering.
Phase 2.1 – Now	Phase 2.2 – Later
Basic EF Core repositories	Optimized database queries
Application-side LINQ join	SQL-side join
AsNoTracking	Projection and performance optimization
Existing response structure	Strongly typed API responses
Controller exception handling	Global exception handling
Basic validation	Centralized validation
Basic health check	Database health check

Immediate implementation milestone
Complete these three stages first:
- Stage A: Install EF Core packages and configure the SQL Server connection string.
- Stage B: Create DbContext and Fluent API configuration classes.
- Stage C: Generate and apply InitialCreate, then verify the tables in SSMS.
After confirming that the database and seed records exist, replace the in-memory repositories and change their lifetimes to Scoped.

I have assumed a new, locally hosted SQL Server database, Windows Authentication, globally unique grocery codes and our existing two-entity design. The code is based on our Phase 1 implementation and has not yet been compiled or executed in your local environment.

We will implement only Phase 2.1 now. Redis, RabbitMQ, OpenIddict, additional microservices, Docker, Kubernetes and Angular will remain separate upcoming stages.

------------------------------------------------------------------------------------------------------------------------------------------------------------

Option 2: Custom JSON-based, configuration-controlled Seed Data Engine rather than directly using EF Core's HasData() or UseSeeding()
--------------------------------------------------------------------------------------------------------------------------------------

Component	            Responsibility
-------------------------------------------------------------------------------------------------------
Program.cs	            Triggers seeding during application startup
Seeding:EnableSeedData	Enables or disables seeding through configuration
SeedDataEngine.cs	    Centralized seeding orchestration
SeedAllAsync()	        Executes seeding methods in dependency order
SeedData/v1/	        Versioned JSON seed files
JsonSerializer	        Converts JSON into seed DTOs
TenantContext	        Initializes tenant-specific context
IgnoreQueryFilters()	Bypasses global query filters for controlled seed queries
ILogger	                Structured logging
Logical business code	Identifies existing records independently of primary keys
Exception handling	    Logs startup failures and propagates exceptions in the visible startup handler



