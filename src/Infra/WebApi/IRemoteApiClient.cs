using Infra.WebApi.Models;

namespace Infra.WebApi;

public interface IRemoteApiClient
{
    Task<List<string>> GetCharacterNamesAsync();
    Task<RemoteCharacterDto?> GetCharacterAsync(string name);
    Task<List<string>> GetWeaponNamesAsync();
    Task<RemoteWeaponDto?> GetWeaponAsync(string name);
}