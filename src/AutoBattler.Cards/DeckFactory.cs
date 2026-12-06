using AutoBattler.Contracts;

namespace AutoBattler.Cards;

///<summary>создаёт колоды, в том числе из списка id для загрузки сохранения</summary>
public sealed class DeckFactory : IDeckFactory
{
    //провайдер карт, чтобы по ID находить нужную карту
    private readonly ICardProvider _cards;

    //фабрика юнитов, которая будет передаваться в каждую новую колоду
    private readonly UnitFactory _units;

    public DeckFactory(ICardProvider cards, UnitFactory? units = null)
    {
        //без провайдера карт мы не сможем восстанавливать колоду из ID
        if (cards == null) throw new ArgumentNullException(nameof(cards));
        _cards = cards;

        //если фабрику юнитов не передали, то создаем стандартную
        if (units == null)
            _units = new UnitFactory();
        else
            _units = units;
    }

    //создает пустую колоду заданной вместимости
    public IDeck Create(int capacity) => new Deck(capacity, _units);

    //восстанавливает колоду из сохранения
    public IDeck Restore(int capacity, IEnumerable<string> cardIds)
    {
        if (cardIds == null) throw new ArgumentNullException(nameof(cardIds));
        
        //создаем пустую колоду нужного размера
        var deck = new Deck(capacity, _units);
        
        //идем по каждому ID из сохранения
        foreach (string id in cardIds)
        {
            Card card;
            try
            {
                //пытаемся найти карту по ID
                card = _cards.GetById(id);
            }
            catch (KeyNotFoundException)
            {
                //если карты с таким ID нет значит сохранение неисправно
                throw new ArgumentException($"Неизвестная карта '{id}'.", nameof(cardIds));
            }

            //проверяем влезет ли карта в колоду
            if (deck.IsFull) throw new ArgumentException("Карт больше, чем вмещает колода.", nameof(cardIds));
            
            //добавляем карту в колоду
            deck.Add(card);
        }

        return deck;
    }
}