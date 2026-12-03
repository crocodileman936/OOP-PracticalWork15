namespace Core.Text;

/// <summary>
/// Singleton Pattern: Ensures that exactly one active document session exists across the entire runtime.
/// Thread-safe via Lazy<T>.
/// </summary>
public sealed class DocumentSessionManager
{
    private static readonly Lazy<DocumentSessionManager> _instance =
        new(() => new DocumentSessionManager());

    public static DocumentSessionManager Instance => _instance.Value;

    public RootText ActiveDocument { get; private set; }

    private DocumentSessionManager()
    {
        ActiveDocument = new RootText();
    }

    public void SetActiveDocument(RootText document)
    {
        ActiveDocument = document ?? new RootText();
    }

    public void Reset()
    {
        ActiveDocument = new RootText();
    }
}