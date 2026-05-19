# Gantt Backlog Portal

Portal web em ASP.NET Core MVC para acompanhamento de projetos, backlog e cronograma visual em Gantt.

## Visão Geral

O projeto nasceu como um protótipo HTML e foi convertido para uma aplicação MVC com Razor Views, controllers e services. A tela principal combina:

- KPIs do projeto;
- backlog em acordeon;
- criação e edição de tarefas em modais;
- gráfico de Gantt com DHTMLX Gantt;
- sidebar recolhível inspirada em ferramentas de gestão como Azure DevOps;
- dados iniciais carregados de JSON por um service.

## Stack

- .NET 10
- ASP.NET Core MVC
- Razor Views
- DHTMLX Gantt via CDN
- Tailwind CSS via CDN

## Estrutura

```text
GanttBacklogPortal.Web/
  Controllers/
    HomeController.cs
    ProjectsController.cs
  Data/
    project-data.json
  Models/
    ProjectData.cs
  Services/
    IProjectService.cs
    JsonProjectService.cs
  Views/
    Home/Index.cshtml
```

## Como Executar

```powershell
dotnet restore .\GanttBacklogPortal.slnx
dotnet build .\GanttBacklogPortal.slnx
dotnet run --project .\GanttBacklogPortal.Web\GanttBacklogPortal.Web.csproj
```

Depois acesse a URL exibida pelo `dotnet run`, por exemplo:

```text
http://localhost:5000
```

## Dados

Os dados iniciais do projeto ficam em:

```text
GanttBacklogPortal.Web/Data/project-data.json
```

Atualmente a edição e criação de tarefas acontecem no estado em memória da página. O endpoint `ProjectsController` expõe os dados iniciais em JSON e a camada `IProjectService` já deixa o caminho preparado para trocar a origem por banco de dados ou API.

## Endpoints

- `GET /` - dashboard principal
- `GET /projects` - lista de projetos disponíveis
- `GET /projects/current` - projeto atual com backlog
