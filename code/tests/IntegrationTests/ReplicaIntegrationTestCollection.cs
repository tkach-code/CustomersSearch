namespace IntegrationTests;

[CollectionDefinition(nameof(ReplicaIntegrationTestCollection))]
public sealed class ReplicaIntegrationTestCollection : ICollectionFixture<ReplicaIntegrationTestWebAppFactory>;
