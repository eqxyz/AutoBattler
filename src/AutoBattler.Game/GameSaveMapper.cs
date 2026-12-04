using AutoBattler.Contracts;

namespace AutoBattler.Game;

/// <summary>переводит игроков в данные сохранения и обратно</summary>
public static class GameSaveMapper
{
    /// <summary>cобирает сохранение из игроков</summary>
    public static GameSave ToSave(IEnumerable<Player> players, int nextLevelId, DateTime savedAtUtc) =>
        new()
        {
            NextLevelId = nextLevelId,
            SavedAtUtc = savedAtUtc,
            Players = players.Select(ToPlayerSave).ToList()
        };

    /// <summary>данные одного игрока для сохранения</summary>
    public static PlayerSave ToPlayerSave(Player player) =>
        new()
        {
            Name = player.Name,
            Health = player.Health,
            DeckCapacity = player.Deck.Capacity,
            DeckCardIds = player.Deck.CardIds.ToList()
        };

    /// <summary>восстанавливает игрока из сохранения</summary>
    /// <exception cref="ArgumentException">неверные данные</exception>
    public static Player ToPlayer(PlayerSave save, IDeckFactory deckFactory) =>
        new(save.Name, save.Health, deckFactory.Restore(save.DeckCapacity, save.DeckCardIds));
}
