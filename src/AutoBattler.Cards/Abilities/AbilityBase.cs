using AutoBattler.Contracts;

namespace AutoBattler.Cards.Abilities;

/// <summary>Базовый класс для способностей. По умолчанию ничего не меняет, каждая способность переопределяет нужный метод.</summary>
public abstract class AbilityBase : IAbility
{
    //пустой результат для методов которые не добавляют удары
    private static readonly IReadOnlyList<AbilityStrike> NoStrikes = Array.Empty<AbilityStrike>();

    //value это число из cards.json и оно должно быть > 0
    protected AbilityBase(int value)
    {
        if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Значение способности должно быть больше 0");
        Value = value;
    }
    //название способности
    public abstract string Name { get; }
    
    //описание для логов
    public abstract string Description { get; }

    ///<summary>Число способности из cards.json.</summary>
    protected int Value { get; }

    //модифицирует исходящий урон. По началу без изменений 
    public virtual int ModifyOutgoingDamage(IUnit owner, IUnit target, int damage) => damage;

    //модифицирует входящий урон. По началу без изменений
    public virtual int ModifyIncomingDamage(IUnit owner, IUnit attacker, int damage) => damage;

    //доп удары после атаки. по умолчанию пусто
    public virtual IReadOnlyList<AbilityStrike> OnAttack(IUnit owner, IUnit target, IReadOnlyList<IUnit> enemies) =>
        NoStrikes;

    //доп удары после получения урона. по умолчанию пусто
    public virtual IReadOnlyList<AbilityStrike> OnDamaged(IUnit owner, IUnit attacker) => NoStrikes;
}
