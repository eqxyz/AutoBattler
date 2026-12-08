using System.Text.Json;
using AutoBattler.Cards.Abilities;
using AutoBattler.Contracts;

namespace AutoBattler.Cards;

///<summary>читает карты из cards.json и проверяет их</summary>
public sealed class CardProvider : ICardProvider
{
    //настройки чтения JSON (стиль camelCase в JSON)
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    //список всех карт (для перебора)
    private readonly List<Card> _cards;
    //словарь для быстрого поиска карты по id
    private readonly Dictionary<string, Card> _byId;

    //приватный конструктор, снаружи можно создать только через LoadFromFile или FromJson
    private CardProvider(List<Card> cards)
    {
        _cards = cards;
        //заполняем словарь, игнорируя регистр
        _byId = cards.ToDictionary(c => c.Id, StringComparer.OrdinalIgnoreCase);
    }

    ///<summary>читает карты из файла</summary>
    ///<exception cref="ConfigurationException">нет файла или неверные данные</exception>
    public static CardProvider LoadFromFile(string path)
    {
        //проверяем, существует ли файл вообще
        if (!File.Exists(path)) throw new ConfigurationException($"Файл карт не найден: {path}");
        string json;
        try
        {
            //пытаемся прочитать текст файла
            json = File.ReadAllText(path);
        }
        catch (IOException ex)
        {
            //если файл есть, но прочитать нельзя н/р нет прав
            throw new ConfigurationException($"Не удалось прочитать файл карт: {ex.Message}", ex);
        }

        //передаем текст в метод, который умеет разбирать JSON
        return FromJson(json);
    }

    ///<summary>читает карты из текста json</summary>
    ///<exception cref="ConfigurationException">неверный JSON или данные</exception>
    public static CardProvider FromJson(string json)
    {
        CardsFileDto? file;
        try
        {
            //превращаем сырой текст в DTO-объекты
            file = JsonSerializer.Deserialize<CardsFileDto>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            //если в json синтаксическая ошибка
            throw new ConfigurationException($"cards.json содержит ошибку: {ex.Message}", ex);
        }

        //проверяем что файл вообще прочитался и в нем есть карты
        if (file == null || file.Cards == null || file.Cards.Count == 0)
            throw new ConfigurationException("В cards.json должен быть непустой список 'cards'.");

        //сюда будем складывать готовые карты
        var cards = new List<Card>();

        //для проверки на дубликаты ID
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        //мдем по каждой карте из JSON
        for (int i = 0; i < file.Cards.Count; i++)
        {
            CardDto? dto = file.Cards[i];

            //строка для понятного сообщения об ошибке (например, "cards[0]")
            string place = $"cards[{i}]";

            // валидация
            if (dto == null) throw new ConfigurationException($"{place}: пустая запись карты.");
            if (string.IsNullOrWhiteSpace(dto.Id)) throw new ConfigurationException($"{place}: нужно поле 'id'.");
            if (string.IsNullOrWhiteSpace(dto.Name)) throw new ConfigurationException($"{place}: нужно поле 'name'.");
            if (dto.Health <= 0) throw new ConfigurationException($"{place} ({dto.Id}): 'health' должно быть больше 0.");
            if (dto.Damage <= 0) throw new ConfigurationException($"{place} ({dto.Id}): 'damage' должно быть больше 0.");
            if (dto.Ability == null) throw new ConfigurationException($"{place} ({dto.Id}): нужно поле 'ability'.");
            if (!AbilityFactory.IsKnown(dto.Ability.Type))
                throw new ConfigurationException($"{place} ({dto.Id}): неизвестный тип способности '{dto.Ability.Type}'.");
            if (dto.Ability.Value <= 0)
                throw new ConfigurationException($"{place} ({dto.Id}): 'value' способности должно быть больше 0.");
            if (!ids.Add(dto.Id)) throw new ConfigurationException($"{place}: id карты '{dto.Id}' повторяется.");

            //если все проверки прошли, создаем нормальную карту card
            cards.Add(new Card(
                dto.Id.Trim(), //удаляем пробелы по краям
                dto.Name.Trim(),
                dto.Health,
                dto.Damage,
                //приводим тип способности к нижнему регистру
                new AbilityData(dto.Ability.Type!.Trim().ToLowerInvariant(), dto.Ability.Value)));
        }

        return new CardProvider(cards);
    }

    //возвращает список всех карт для чтения
    public IReadOnlyList<Card> GetAll() => _cards.AsReadOnly();

    //ищет карту по ID. Если нет – бросает исключение
    public Card GetById(string id)
    {
        if (id == null) throw new ArgumentNullException(nameof(id));
        return _byId.TryGetValue(id, out Card? card)
            ? card
            : throw new KeyNotFoundException($"Карта '{id}' не найдена.");
    }

    //возвращает карты доступные для конкретного уровня
    public IReadOnlyList<Card> GetAvailableFor(LevelInfo level)
    {
        if (level == null) throw new ArgumentNullException(nameof(level));
        //если список доступных карт пуст или null — возвращаем вообще все карты
        if (level.AvailableCardIds == null || level.AvailableCardIds.Count == 0) return GetAll();

        //используем HashSet для быстрой проверки "есть ли ID в разрешенных"
        var allowed = new HashSet<string>(level.AvailableCardIds, StringComparer.OrdinalIgnoreCase);
        return _cards.Where(c => allowed.Contains(c.Id)).ToList();
    }
}