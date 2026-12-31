# API

- The route of a group is its class name: `/api/{ClassName}`. Renaming the class breaks the frontend. Groups register themselves, add nothing to `Program.cs`.
- The argument order is our own: `MapGet(handler, "pattern")`. The handler method name becomes the route name, so it must be unique across **all** groups.
- `Endpoints/Group.cs` contains the class `Groups`. `Endpoints/Students.cs` is empty, students are in `Users`.
- Locally: `https://localhost:5000`, Swagger at `/swagger`. Migrations are applied at startup only with `RUN_MIGRATIONS=true`.
- Put local secrets in `dotnet user-secrets`; on the server they are the variables from `src/docker-compose.yml`.
- The log `Logs/pastudy-log-*.txt` contains only errors.
