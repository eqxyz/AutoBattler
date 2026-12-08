using AutoBattler.Cards.Abilities;
using AutoBattler.Contracts;

namespace AutoBattler.Cards.Selection;

///<summary>Выбор отряда в консоли. Команды: номер карты, r1 (убрать), d (готово)</summary>
public sealed class ConsoleSquadSelector : ISquadSelector
{
    //поток для чтения команд от игрока
    private readonly TextReader _input;
    //поток для вывода текста в консоль
    private readonly TextWriter _output;

    public ConsoleSquadSelector(TextReader input, TextWriter output)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));
        _input = input;
        if (output == null) throw new ArgumentNullException(nameof(output));
        _output = output;
    }

    /// <exception cref="EndOfStreamException">ввод закончился раньше, чем игрок подтвердил отряд</exception>
    public void EditDeck(string playerName, IDeck deck, IReadOnlyList<Card> availableCards)
    {
        if (playerName == null) throw new ArgumentNullException(nameof(playerName));
        if (deck == null) throw new ArgumentNullException(nameof(deck));
        if (availableCards == null) throw new ArgumentNullException(nameof(availableCards));
        if (availableCards.Count == 0) throw new ArgumentException("Нет карт для выбора.", nameof(availableCards));

        //бесконечный цикл пока игрок не подтвердит отряд
        while (true)
        {
            //показываем текущее состояние
            PrintState(playerName, deck, availableCards);

            //читаем введенную строку
            string? line = _input.ReadLine();
            if (line == null) throw new EndOfStreamException("Ввод закончился, а отряд не подтверждён.");
            //приводим к нижнему регистру и убираем пробелы по краям
            string command = line.Trim().ToLowerInvariant();

            //проверяем что ввели d или готово
            if (command is "d" or "done" or "г" or "готово")
            {
                //если отряд заполнен то выходим из метода
                if (deck.IsFull) return;
                _output.WriteLine($"Отряд ещё не заполнен ({deck.Count}/{deck.Capacity}).");
            }
            //проверяем что ввели r или у (удалить)
            else if (command.StartsWith('r') || command.StartsWith('у'))
            {
                RemoveCard(deck, command);
            }
            //иначе пытаемся добавить карту
            else
            {
                AddCard(deck, availableCards, command);
            }
        }
    }

    //добавляет карту в отряд
    private void AddCard(IDeck deck, IReadOnlyList<Card> availableCards, string command)
    {
        //пробуем превратить строку в число (номер карты)
        if (!int.TryParse(command, out int number))
        {
            _output.WriteLine("Неизвестная команда. Введите номер карты, r<номер> или d.");
            return;
        }

        //проверяем что номер в пределах списка доступных карт
        if (number < 1 || number > availableCards.Count)
        {
            _output.WriteLine($"Карты с номером {number} нет.");
            return;
        }

        //проверяем что отряд не заполнен
        if (deck.IsFull)
        {
            _output.WriteLine("Отряд заполнен. Уберите карту командой r<номер> или введите d.");
            return;
        }

        //добавляем карту (вычитаем 1 потому что индексы начинаются с 0)
        deck.Add(availableCards[number - 1]);
    }

    //удаляет карту из отряда
    private void RemoveCard(IDeck deck, string command)
    {
        //берем часть строки после первой буквы (r или у) и пробуем распарсить в число
        if (!int.TryParse(command[1..].Trim(), out int number))
        {
            _output.WriteLine("Формат: r<номер>, например r1.");
            return;
        }

        //проверяем что номер в пределах текущего отряда
        if (number < 1 || number > deck.Count)
        {
            _output.WriteLine($"В отряде нет места с номером {number}.");
            return;
        }

        //удаляем карту по id
        deck.Remove(deck.Cards[number - 1].Id);
    }

    //выводит на экран меню и текущее состояние
    private void PrintState(string playerName, IDeck deck, IReadOnlyList<Card> availableCards)
    {
        _output.WriteLine();
        _output.WriteLine("----------------------------------------");
        _output.WriteLine($"{playerName.ToUpperInvariant()}: соберите отряд ({deck.Count}/{deck.Capacity})");
        _output.WriteLine("Доступные карты:");
        
        //выводим список всех доступных карт
        for (int i = 0; i < availableCards.Count; i++)
        {
            Card card = availableCards[i];
            IAbility ability = AbilityFactory.Create(card.Ability);
            _output.WriteLine(
                $"  {i + 1}) {card.Name,-10} здоровье {card.Health,-4} урон {card.Damage,-3} [{ability.Name}]");
            _output.WriteLine($"       {ability.Description}");
        }

        _output.WriteLine("Ваш отряд:");
        //если отряд пустой пишем об этом
        if (deck.Count == 0) _output.WriteLine("  (пусто)");
        //выводим список карт которые уже в отряде
        for (int i = 0; i < deck.Count; i++)
            _output.WriteLine($"  {i + 1}) {deck.Cards[i].Name}");

        _output.WriteLine("Команды: номер карты: добавить | r<номер> (или у<номер>): убрать | d (или г): готово");
        _output.Write("> ");
    }
}