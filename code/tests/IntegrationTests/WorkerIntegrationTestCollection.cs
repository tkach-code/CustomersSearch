namespace IntegrationTests;

[CollectionDefinition(nameof(WorkerIntegrationTestCollection))]
public sealed class WorkerIntegrationTestCollection : ICollectionFixture<WorkerIntegrationTestWebAppFactory>;
