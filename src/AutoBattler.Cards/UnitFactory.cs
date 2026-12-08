using AutoBattler.Cards.Abilities;
using AutoBattler.Contracts;

namespace AutoBattler.Cards;

///<summary>делает бойцов из карт</summary>
public sealed class UnitFactory
{
    private int _nextId = 1;//счетчик ID для каждого созданного бойца

    ///<summary>создаёт бойца из карты</summary>
    public IUnit Create(Card card)
    {
        if (card == null) throw new ArgumentNullException(nameof(card));
        // создаёт конкретную реализацию IAbility (Armor, Sniper и тд)
        return new Unit(_nextId++, card, AbilityFactory.Create(card.Ability));
    }
}
