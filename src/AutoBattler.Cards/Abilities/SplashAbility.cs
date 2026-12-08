using AutoBattler.Contracts;

namespace AutoBattler.Cards.Abilities;

/// <summary>всплеск: после атаки бьёт следующего живого врага на (Value) урона</summary>
public sealed class SplashAbility : AbilityBase
{
    //value – урон всплеска из json
    public SplashAbility(int value) : base(value) { }

    public override string Name => "Всплеск";
    public override string Description => $"После атаки наносит {Value} урона следующему живому врагу.";

    //ищем первого живого врача, кроме основной цели и бьем его
    public override IReadOnlyList<AbilityStrike> OnAttack(IUnit owner, IUnit target, IReadOnlyList<IUnit> enemies)
    {
        foreach (IUnit enemy in enemies)
        {
            if (enemy.IsAlive && enemy.Id != target.Id)
                return new[] { new AbilityStrike(enemy, Value) };
        }
        //нет подходящих врагов значит ничего не добавляем
        return base.OnAttack(owner, target, enemies);
    }
}
