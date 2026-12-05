using AutoBattler.Contracts;

namespace AutoBattler.Cards;

///<summary>боец в бою. Здоровье меняется только через <see cref="TakeDamage"/></summary>
public sealed class Unit : IUnit
{
    //ссылка на карту – это статическое описание бойца
    private readonly Card _card;//карта не меняется поэтому readonly

    public Unit(int id, Card card, IAbility ability)
    {
        //защита от null
        if (card == null) throw new ArgumentNullException(nameof(card));
        _card = card;
        if (ability == null) throw new ArgumentNullException(nameof(ability));
        Ability = ability;
        Id = id;//Id задаем снаружи чтобы отличать бойцов
        CurrentHealth = card.Health;//в начале боя здоровье = max здоровью карты
    }

    public int Id { get; }//id бойца в бою
    //имя,hp,урон вычисляются при чтении(берутся из карты)
    public string Name => _card.Name;
    public int MaxHealth => _card.Health;
    //единственное что меняется в бою
    //private set т.к снаружи только читать, менять только через TakeDamage
    public int CurrentHealth { get; private set; }
    public int Damage => _card.Damage;
    public bool IsAlive => CurrentHealth > 0;//жив пока здоровье больше 0
    public IAbility Ability { get; }//способность выданная бойцу при создании 

    //наносит урон и возвращает сколько урона реально снято
    public int TakeDamage(int amount)
    {
        //если отрицательный урон вызывается ошибка
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), "Damage cannot be negative.");
        //нельзя снять больше hp чем есть
        //если урон больше чем hp, списываем сколько есть, не уходя в минус
        int dealt = Math.Min(amount, CurrentHealth);
        CurrentHealth -= dealt;
        //возвращаем фактически нанесенный урон, нужно для эффектов(например для шипов)
        return dealt;
    }

    //создает новый обьект текущего состояния бойца и передает его наружу
    //используем чтобы зафиксировать состояние на момент вызова и безопасно передать данные наружу
    public UnitSnapshot ToSnapshot() =>
        new(Id, Name, CurrentHealth, MaxHealth, Damage, Ability.Name);
}
