namespace AutoBattler.Cards;

//классы только для чтения JSON. Дальше из них делаются Card и LevelInfo.

//корневой обьект json-файла с картами
internal sealed class CardsFileDto
{
    //список карт, если в json не было поля cards то null
    public List<CardDto?>? Cards { get; set; }
}

//описание одной карты в json
internal sealed class CardDto
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }
    public AbilityDto? Ability { get; set; }//способность может отсутствовать
}

//описание способности
internal sealed class AbilityDto
{
    public string? Type { get; set; }//тип способности н/р armor,sniper
    public int Value { get; set; }//параметр способности
}

//корневой обьект json файла с уровнями
internal sealed class LevelsFileDto
{
    //список уровней, если в json не было поля levels то null
    public List<LevelDto?>? Levels { get; set; }
}


internal sealed class LevelDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int SquadSize { get; set; }
    public int StartingHealth { get; set; }
    public int DamagePerSurvivor { get; set; }//урон за каждого выжившего бойца
    public List<string>? AvailableCardIds { get; set; }//какие карты доступны на этом уровне
}
