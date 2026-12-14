# Reactivities Command Log

## Solution setup

**Comment:** Move to the parent folder that contains the project activities.

```powershell
cd "Projects New"
```

**Comment:** Move into the activities folder.

```powershell
cd "06- Activities"
```

**Comment:** Create the Reactivities project folder.

```powershell
mkdir Reactivities
```

**Comment:** Display detailed .NET environment information.

```powershell
dotnet info
```

**Comment:** Display the installed .NET SDK and runtime versions.

```powershell
dotnet --info
```

**Comment:** Create a .NET solution in the Reactivities folder.

```powershell
dotnet new sln
```

**Comment:** Rename the current Git branch to main.

```powershell
git branch -M main
```

## API project

**Comment:** Create the ASP.NET Core Web API project with controllers.

```powershell
dotnet new webapi -n API -controllers
```

**Comment:** Add the API project to the solution.

```powershell
dotnet sln add API
```

**Comment:** Enter the API project directory.

```powershell
cd API
```

**Comment:** Run the API once.

```powershell
dotnet run
```

**Comment:** Run the API with hot reload enabled.

```powershell
dotnet watch
```

**Comment:** Start the API with hot reload again.

```powershell
dotnet watch
```

**Comment:** Start the API with hot reload one more time.

```powershell
dotnet watch
```

**Comment:** Install the Entity Framework CLI tool globally for .NET 10.

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

**Comment:** Verify the installed Entity Framework CLI commands.

```powershell
dotnet ef
```

**Comment:** Create the InitialCreate database migration.

```powershell
dotnet ef migrations add InitialCreate -p Persistence -s API
```

**Comment:** Apply the migration to the database.

```powershell
dotnet ef database update -p Persistence -s API
```

**Comment:** Drop the database.

```powershell
dotnet ef database drop -p Persistence -s API
```

**Comment:** Generate a .gitignore file for the .NET project.

```powershell
dotnet new gitignore
```

## Domain project

**Comment:** Create the Domain class library project.

```powershell
dotnet new classlib -n Domain
```

**Comment:** Add the Domain project to the solution.

```powershell
dotnet sln add Domain
```

## Application project

**Comment:** Create the Application class library project.

```powershell
dotnet new classlib -n Application
```

**Comment:** Add the Application project to the solution.

```powershell
dotnet sln add Application
```
**Comment:** Add MediatR to the Application project for CQRS request handling.

```powershell
dotnet add package MediatR --version 12.5.0
```

## Persistence project

**Comment:** Create the Persistence class library project.

```powershell
dotnet new classlib -n Persistence
```

**Comment:** Add the Persistence project to the solution.

```powershell
dotnet sln add Persistence
```

## Client project

**Comment:** Create a Vite project and choose the React TypeScript template.

```powershell
npm create vite@latest
```

**Comment:** Attempt to enter a directory named cl.

```powershell
cd cl
```

**Comment:** Enter the generated client directory.

```powershell
cd client
```

**Comment:** Start Vite directly from the client directory.

```powershell
vite
```

**Comment:** Install the client dependencies.

```powershell
npm install
```

**Comment:** Start the Vite development server through the npm script.

```powershell
npm run dev
```

**Comment:** Install Axios and React Router DOM in the client project.

```powershell
npm install axios react-router-dom
```

**Comment:** Install MUI components and its Emotion styling dependencies in the client project.

```powershell
npm install @mui/material @emotion/react @emotion/styled
```

**Comment:** Install the Roboto font package in the client project.

```powershell
npm install @fontsource/roboto
```

**Comment:** Attempt to install MUI icons with a trailing backslash.

```powershell
npm install @mui/icons-material\
```

**Comment:** Install MUI icons correctly in the client project.

```powershell
npm install @mui/icons-material
```

**Comment:** Start the Vite development server again from the client project.

```powershell
npm run dev
```
