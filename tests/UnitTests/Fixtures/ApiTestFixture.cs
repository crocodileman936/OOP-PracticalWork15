using Infra.WebApi;

namespace UnitTests.Fixtures;

/// <summary>
/// xUnit Class Fixture sharing context across API tests (Requirement from doc).
/// </summary>
public class ApiTestFixture : IDisposable
{
    public IRemoteApiClient ApiClient { get; }

    public ApiTestFixture()
    {
        // Initializes client with resilient fallback handling
        ApiClient = new GenshinApiClient();
    }

    public void Dispose()
    {
        // Cleanup if necessary
    }
}