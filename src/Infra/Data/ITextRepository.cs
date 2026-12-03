using Core.Text;

namespace Infra.Data;

public interface ITextRepository
{
    void Save(RootText document, string filePath);
    RootText Load(string filePath);
}