using AutoBattler.Contracts;

namespace AutoBattler.Cards.Abilities;

///<summary>засада +Value урона по цели с полным здоровьем</summary>
public sealed class AmbushAbility : AbilityBase
{   
    //value – бонус к урону из json
    public AmbushAbility(int value) : base(value) { }

    public override string Name => "Засада";
    public override string Description => $"+{Value} урона по цели с полным здоровьем.";

    //наносим доп урон, если цель не потеряла ни одного hp  
    public override int ModifyOutgoingDamage(IUnit owner, IUnit target, int damage) =>
        target.CurrentHealth == target.MaxHealth ? damage + Value : damage;
}
