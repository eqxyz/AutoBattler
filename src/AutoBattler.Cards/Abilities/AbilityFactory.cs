using AutoBattler.Contracts;

namespace AutoBattler.Cards.Abilities;

///<summary>создаёт способность по строке из JSON (armor, thorns и тд)</summary>
public static class AbilityFactory
{
    //словарь фабрик, строка из JSON. создание способности
    private static readonly Dictionary<string, Func<int, IAbility>> Creators =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["armor"] = value => new ArmorAbility(value),
            ["sniper"] = value => new SniperAbility(value),
            ["ambush"] = value => new AmbushAbility(value),
            ["splash"] = value => new SplashAbility(value),
            ["thorns"] = value => new ThornsAbility(value),
        };

    ///<summary>есть ли такая способность</summary>
    public static bool IsKnown(string? type) =>
        !string.IsNullOrWhiteSpace(type) && Creators.ContainsKey(type.Trim());

    ///<summary>создаёт способность по данным карты</summary>
    ///<exception cref="ConfigurationException">неизвестный тип или неверное число</exception>
    public static IAbility Create(AbilityData data)
    {
        if (data == null) throw new ArgumentNullException(nameof(data));
        if (!IsKnown(data.Type)) throw new ConfigurationException($"Неизвестный тип способности '{data.Type}'.");

        try
        {
            return Creators[data.Type.Trim()](data.Value);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            //оборачиваем ошибку значения в исключение
            throw new ConfigurationException($"Неверное значение способности '{data.Type}': {data.Value}.", ex);
        }
    }
}
