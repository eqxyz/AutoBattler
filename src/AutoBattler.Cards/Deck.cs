using AutoBattler.Contracts;

namespace AutoBattler.Cards;

/// <summary>колода игрока, карт не больше, чем вместимость</summary>
public sealed class Deck : IDeck
{
    //список карт, которые сейчас лежат в колоде
    private readonly List<Card> _cards = new();

    //фабрика, которая будет создавать юниты(бойцов) из этих карт
    private readonly UnitFactory _unitFactory;

    public Deck(int capacity, UnitFactory unitFactory)
    {
        //проверяем на то что колода не может быть нулевой или отрицательной
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity), "Вместимость должна быть не менее 1");

        //без фабрики мы не сможем создавать юнитов
        if (unitFactory == null) throw new ArgumentNullException(nameof(unitFactory));
        _unitFactory = unitFactory;
        Capacity = capacity;
    }

    //максимальное количество карт
    public int Capacity { get; private set; }
    
    //текущее количество карт в колоде
    public int Count => _cards.Count;
    
    //заполнена ли колода до предела
    public bool IsFull => _cards.Count >= Capacity;
    
    //возвращает карты только для чтения (чтобы снаружи их не изменили)
    public IReadOnlyList<Card> Cards => _cards.AsReadOnly();
    
    //возвращает список только ID карт н/р для сохранения прогресса
    public IReadOnlyList<string> CardIds => _cards.Select(c => c.Id).ToList();

    //добаввляем карту в колоду
    public void Add(Card card)
    {
        if (card == null) throw new ArgumentNullException(nameof(card));
        if (IsFull) throw new InvalidOperationException("Колода заполнена");
        _cards.Add(card);
    }

    //удаляем карту по ID
    public bool Remove(string cardId)
    {
        //ищем индекс карты в списке
        int index = _cards.FindIndex(c => c.Id == cardId);

        //если не нашли (-1), значит удалять нечего
        if (index < 0) return false;
        _cards.RemoveAt(index);
        return true;
    }

    //очистить колоду от всех карт
    public void Clear() => _cards.Clear();

    //изменить вместимость колоды
    public void Resize(int newCapacity)
    {
        if (newCapacity < 1)
            throw new ArgumentOutOfRangeException(nameof(newCapacity), "Вместимость должна быть не менее 1");

        //нельзя сделать колоду меньше, чем сейчас в ней лежит карт
        if (newCapacity < _cards.Count)
            throw new ArgumentOutOfRangeException(nameof(newCapacity), "Новая емкость меньше, чем количество карт");
        Capacity = newCapacity;
    }

    //создаем отряд бойцов (IUnit) из карт в колоде
    public IReadOnlyList<IUnit> CreateSquad()
    {
        //из пустой колоды отряд не собрать
        if (_cards.Count == 0) throw new InvalidOperationException("Невозможно создать отряд из пустой колоды");

        //проходим по каждой карте и просим фабрику сделать из нее юнита
        return _cards.Select(card => _unitFactory.Create(card)).ToList();
    }
}