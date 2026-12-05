using AutoBattler.Contracts;

namespace AutoBattler.Cards.Abilities;

///<summary>Шип если владелец выжил после удара, бьёт атакующего на (Value) урона</summary>
public sealed class ThornsAbility : AbilityBase
{
    //value – урон шипов из json
    public ThornsAbility(int value) : base(value) { }

    public override string Name => "Шипы";
    public override string Description => $"Если выжил после удара, наносит {Value} урона атакующему.";

    //наносим ответный удар атакующему
    public override IReadOnlyList<AbilityStrike> OnDamaged(IUnit owner, IUnit attacker) =>
        new[] { new AbilityStrike(attacker, Value) };
}
