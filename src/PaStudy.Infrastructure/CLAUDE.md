# Infrastructure

- Register all services, repositories and factories, including those from Core, in `ConfigureDependencies/DependencyInjection.cs`.
- `PaStudyDbContext` has no `DbSet`: use `_context.Set<T>()`. A new entity enters the model through a class in `Data/Configurations`.
- An interceptor fills in `Created` and `LastModified`. It does not fill in `CreatedBy` and `LastModifiedBy`, set them by hand.
- `Assignment` is soft-deleted (`IsDeleted`) and has a global query filter.
- Hierarchies (`Assignment`, `Submission`, `Question`, `Attachment`) live in one table with a string discriminator.
- Nobody calls `DataSeederService`, and its records have no accounts, so it is not possible to sign in as them.
- `AddMessageBroker` is not connected: the API publishes nothing to RabbitMQ.
- `UserRepository.cs` is empty. Users: `UserService` in Core; sign-in and registration: `IdentityService`.
- Large files: `AssignmentRepository`, `QuizRepository`, `SubmissionRepository`. Find the method with grep and read only that.
