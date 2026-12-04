using AutoBattler.Contracts;

namespace AutoBattler.Cards.Abilities;

///<summary>cнайпер +Value урона по цели у которой половина здоровья или меньше</summary>
public sealed class SniperAbility : AbilityBase
{
    //value – бонус к урону из json
    public SniperAbility(int value) : base(value) { }

    public override string Name => "Снайпер";
    public override string Description => $"+{Value} урона по цели, у которой осталась половина здоровья или меньше.";

    //наносим доп урок если у цели осталось <=50% здоровья
    public override int ModifyOutgoingDamage(IUnit owner, IUnit target, int damage) =>
        target.CurrentHealth * 2 <= target.MaxHealth ? damage + Value : damage;
}
