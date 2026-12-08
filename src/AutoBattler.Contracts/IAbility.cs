namespace AutoBattler.Contracts;

///<summary>Способность бойца. Сама ничего не меняет, только возвращает значения, применяет их <see cref="IBattleService"/></summary>
public interface IAbility
{
    ///<summary>Название способности</summary>
    string Name { get; }

    ///<summary>описание для игрока</summary>
    string Description { get; }

    ///<summary>меняет урон, который наносит владелец</summary>
    int ModifyOutgoingDamage(IUnit owner, IUnit target, int damage);

    ///<summary>меняет урон, который получает владелец</summary>
    int ModifyIncomingDamage(IUnit owner, IUnit attacker, int damage);

    ///<summary>дополнительные удары после атаки владельца в enemies живые враги</summary>
    IReadOnlyList<AbilityStrike> OnAttack(IUnit owner, IUnit target, IReadOnlyList<IUnit> enemies);

    /// <summary>Дополнительные удары, когда владельца ударили и он выжил.</summary>
    IReadOnlyList<AbilityStrike> OnDamaged(IUnit owner, IUnit attacker);
}
