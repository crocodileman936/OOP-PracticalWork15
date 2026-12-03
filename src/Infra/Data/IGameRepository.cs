using Core.Game;

namespace Infra.Data;

public interface IGameRepository
{
    void Save(Game game, string filePath);
    void Load(Game game, string filePath);
}