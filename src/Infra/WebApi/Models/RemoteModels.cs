namespace Infra.WebApi.Models;

public class RemoteCharacterDto
{
    public string name { get; set; } = string.Empty;
    public string title { get; set; } = string.Empty;
    public string vision { get; set; } = string.Empty;
    public string weapon { get; set; } = string.Empty;
    public string nation { get; set; } = string.Empty;
    public string description { get; set; } = string.Empty;
    public int rarity { get; set; } = 4;
    public List<RemoteSkillDto> skillTalents { get; set; } = new();
}

public class RemoteSkillDto
{
    public string name { get; set; } = string.Empty;
    public string unlock { get; set; } = string.Empty;
    public string description { get; set; } = string.Empty;
    public string type { get; set; } = string.Empty;
}

public class RemoteWeaponDto
{
    public string name { get; set; } = string.Empty;
    public string type { get; set; } = string.Empty;
    public int rarity { get; set; } = 4;
    public int baseAttack { get; set; } = 42;
    public string subStat { get; set; } = string.Empty;
}