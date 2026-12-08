using System.Text.Json;
using AutoBattler.Contracts;

namespace AutoBattler.Cards;

///<summary>читает уровни из levels.json и проверяет их</summary>
public sealed class LevelProvider : ILevelProvider
{
    //настройки чтения json 
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    //список всех уровней, которые уже отсортированы по ID
    private readonly List<LevelInfo> _levels;

    //приватный конструктор, снаружи можно создать только через LoadFromFile или FromJson
    private LevelProvider(List<LevelInfo> levels)
    {
        _levels = levels;
    }

    ///<summary>читает уровни из файла</summary>
    ///<exception cref="ConfigurationException">нет файла или неверные данные</exception>
    public static LevelProvider LoadFromFile(string path, ICardProvider cards)
    {
        //проверка на наличие файла
        if (!File.Exists(path)) throw new ConfigurationException($"Файл уровней не найден: {path}");
        string json;
        try
        {
            //читаем текст файла
            json = File.ReadAllText(path);
        }
        catch (IOException ex)
        {
            //файл есть, но прочитать нельзя н/р нет прав
            throw new ConfigurationException($"Не удалось прочитать файл уровней: {ex.Message}", ex);
        }

        //отдаем текст на разбор в FromJson, передавая список карт, который нужен для проверки
        return FromJson(json, cards);
    }

    ///<summary>Читает уровни из текста json</summary>
    ///<exception cref="ConfigurationException">неверный json или данные</exception>
    public static LevelProvider FromJson(string json, ICardProvider cards)
    {
        //без списка карт мы не сможем проверить AvailableCardIds
        if (cards == null) throw new ArgumentNullException(nameof(cards));

        LevelsFileDto? file;
        try
        {
            //превращаем сырой текст в DTO-объекты
            file = JsonSerializer.Deserialize<LevelsFileDto>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            //синтаксическая ошибка в json
            throw new ConfigurationException($"levels.json содержит ошибку: {ex.Message}", ex);
        }

        //убеждаемся что список уровней не пустой
        if (file == null || file.Levels == null || file.Levels.Count == 0)
            throw new ConfigurationException("В levels.json должен быть непустой список 'levels'.");

        //собираем все существующие ID карт в HashSet для быстрой проверки
        var knownCards = new HashSet<string>(cards.GetAll().Select(c => c.Id), StringComparer.OrdinalIgnoreCase);
        
        //для проверки на дубликаты ID уровней
        var ids = new HashSet<int>();
        var levels = new List<LevelInfo>();

        //идем по каждому уровню из json
        for (int i = 0; i < file.Levels.Count; i++)
        {
            LevelDto? dto = file.Levels[i];
            //строка для точного указания места ошибки
            string place = $"levels[{i}]";

            //валидация
            if (dto == null) throw new ConfigurationException($"{place}: пустая запись уровня.");
            if (string.IsNullOrWhiteSpace(dto.Name)) throw new ConfigurationException($"{place}: нужно поле 'name'.");
            if (dto.SquadSize < 1) throw new ConfigurationException($"{place} (id {dto.Id}): 'squadSize' должно быть не меньше 1.");
            if (dto.StartingHealth < 1) throw new ConfigurationException($"{place} (id {dto.Id}): 'startingHealth' должно быть не меньше 1.");
            if (dto.DamagePerSurvivor < 1) throw new ConfigurationException($"{place} (id {dto.Id}): 'damagePerSurvivor' должно быть не меньше 1.");
            if (!ids.Add(dto.Id)) throw new ConfigurationException($"{place}: id уровня {dto.Id} повторяется.");

            //если в уровне указаны доступные карты, проверяем что они реально существуют
            if (dto.AvailableCardIds != null)
            {
                foreach (string cardId in dto.AvailableCardIds)
                {
                    if (!knownCards.Contains(cardId))
                        throw new ConfigurationException($"{place} (id {dto.Id}): неизвестная карта '{cardId}'.");
                }
            }

            //все проверки пройдены значит создаем LevelInfo
            levels.Add(new LevelInfo(
                dto.Id,
                dto.Name.Trim(), //обрезаем пробелы по краям
                dto.SquadSize,
                dto.StartingHealth,
                dto.DamagePerSurvivor,
                dto.AvailableCardIds?.ToList())); //копируем список чтобы DTO потом можно было выбросить
        }

        //сортируем уровни по возрастанию Id
        levels = levels.OrderBy(l => l.Id).ToList();

        //проверяем что размер отряда не уменьшается с ростом уровня
        for (int i = 1; i < levels.Count; i++)
        {
            if (levels[i].SquadSize < levels[i - 1].SquadSize)
                throw new ConfigurationException(
                    $"Уровень {levels[i].Id}: 'squadSize' не может быть меньше, чем на уровне {levels[i - 1].Id}.");
        }

        return new LevelProvider(levels);
    }

    //возвращает все уровни, они только для чтения
    public IReadOnlyList<LevelInfo> GetAll() => _levels.AsReadOnly();

    //первый уровень 
    public LevelInfo GetFirst() => _levels[0];

    //ищет уровень по Id, бросает исключение если не найден
    public LevelInfo GetById(int id) =>
        _levels.FirstOrDefault(l => l.Id == id) ?? throw new KeyNotFoundException($"Уровень {id} не найден.");

    //возвращает следующий уровень или null если текущий был последним
    public LevelInfo? GetNext(int currentLevelId)
    {
        int index = _levels.FindIndex(l => l.Id == currentLevelId);
        if (index < 0) throw new KeyNotFoundException($"Уровень {currentLevelId} не найден.");

        //если следующий индекс выходит за границы списка значит уровней больше нет
        return index + 1 < _levels.Count ? _levels[index + 1] : null;
    }
}