using System.IO;
using System;
using System.Globalization;
using System.Text;

class Program
{
    const int Capacity = 100;
    static int[] ids = new int[Capacity];
    static string[] brands = new string[Capacity];
    static string[] plates = new string[Capacity];
    static int[] workCodes = new int[Capacity];
    static DateTime[] accepted = new DateTime[Capacity];
    static double[] workCosts = new double[Capacity];
    static double[] partCosts = new double[Capacity];
    static string[] statuses = new string[Capacity];
    static int count = 0, nextId = 1;
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Папка даних: " + PathTo(""));
        InitCategories();
        LoadAll();
        dirty = false;
        if (!InitUsers()) return;
        if (!Authenticate()) { AskSave(); return; }
        while (true)
        {
            Console.Clear();
            Console.WriteLine("АВТОСЕРВІС — ЛР17. Замовлення на ремонт");
            Console.WriteLine("Роль: " + roles[currentUser]);
            if (IsAdmin()) Console.WriteLine("1. Показати всі замовлення\n2. Додати замовлення\n3. Пошук\n4. Змінити\n5. Видалити\n6. Зведена таблиця\n17. Додати 6 тестових замовлень\n18. Підсумки за місяць\n20. Про програму\n10. ЛР7–8\n11. ЛР9\n12. Статистика\n13. Довідник\n14. Коди символів\n15. Змінити пароль\n16. Вийти з акаунта\n7. Зберегти всі дані\n8. Завантажити всі дані\n9. CSV\n0. Вихід");
            else Console.WriteLine("1. Перегляд\n3. Пошук\n6. Зведена таблиця\n18. Підсумки\n12. Статистика\n14. Коди символів\n15. Змінити пароль\n16. Вийти з акаунта\n0. Вихід");
            int choice = ReadInt("Вибір: ", 0, 20);
            if (choice == 0) { AskSave(); break; }
            switch (choice)
            {
                case 7: if (RequireAdmin()) SaveAll(); break;
                case 8: if (RequireAdmin() && (!dirty || ReadInt("Відкинути незбережені зміни? 1 — так, 0 — ні: ",0,1)==1)) { LoadAll(); if (!recordsLoadFailed && !usersLoadFailed) dirty=false; if (currentUser < 0 && !Authenticate()) { AskSave(); return; } } break;
                case 9: if (RequireAdmin()) { int csvChoice=ReadInt("1 — експорт, 2 — імпорт, 3 — приклад лапок: ",1,3); if (csvChoice==1) ExportCsv(); else if(csvChoice==2) ImportCsv(); else Console.WriteLine(Escape("Деталь; \"приклад\"")); } break;
                case 1: PrintOrders(ids, brands, plates, workCodes, accepted, workCosts, partCosts, statuses, count); break;
                case 2: AddOrder(ids, brands, plates, workCodes, accepted, workCosts, partCosts, statuses, ref count, ref nextId); break;
                case 10: Legacy8(); break;
                case 11: Legacy9(); break;
                case 3: Search(ids, brands, plates, workCodes, accepted, workCosts, partCosts, statuses, count, ReadInt("1 — текст, 2 — вартість робіт: ", 1, 2) == 2); break;
                case 4: Edit(ids, brands, plates, workCodes, accepted, workCosts, partCosts, statuses, count); break;
                case 5: Delete(ids, brands, plates, workCodes, accepted, workCosts, partCosts, statuses, ref count); break;
                case 12: ShowStats(ids, workCodes, accepted, workCosts, partCosts, count); break;
                case 13: DirectoryMenu(); break;
                case 14: EncodingDemo(); break;
                case 15: ChangePassword(); break;
                case 16: currentUser = -1; if (!Authenticate()) { AskSave(); return; } break;
                case 6: PrintGrid(BuildGrid(workCodes, accepted, workCosts, partCosts, count, ReadInt("Рік: ", 2000, 2100), ReadInt("1 — кількість, 2 — сума: ", 1, 2) == 2)); break;
                case 17: SeedOrders(ids, brands, plates, workCodes, accepted, workCosts, partCosts, statuses, ref count, ref nextId); break;
                case 18:
                    if (count == 0) { Console.WriteLine("Замовлень поки немає."); break; }
                    int year = ReadInt("Рік: ", 2000, 2100);
                    int month = ReadInt("Місяць (1–12): ", 1, 12);
                    PrintMonthlyTotals(workCodes, accepted, workCosts, partCosts, count, year, month);
                    break;
                case 20: Console.WriteLine("Бушко Михайло, КН-21. Тема №4 — Автосервіс. Лабораторна №17."); break;
                default: Console.WriteLine("Немає такого пункту меню."); break;
            }
            Console.Write("\nEnter — продовжити..."); Console.ReadLine();
        }
    }
    static void AddOrder(int[] ids, string[] brands, string[] plates, int[] codes, DateTime[] dates, double[] works, double[] parts, string[] statuses, ref int count, ref int nextId)
    {
        if (!RequireAdmin()) return;
        if (count >= ids.Length) { Console.WriteLine($"Сховище заповнене ({ids.Length} замовлень)."); return; }
        string brand = ReadChecked("Марка автомобіля: ", ValidName);
        string plate = ReadChecked("Державний номер: ", ValidPlate);
        int code = ChooseCategory();
        if (code == 0) return;
        DateTime date = ReadDate("Дата прийому (дд.мм.рррр): ");
        double work = ReadDouble("Вартість робіт, грн: ", 0, 1000000);
        double part = ReadDouble("Вартість запчастин, грн: ", 0, 1000000);
        string status = ReadChecked("Статус: ", ValidName);
        Store(ids, brands, plates, codes, dates, works, parts, statuses, ref count, ref nextId, brand, plate, code, date, work, part, status);
        Console.WriteLine($"Додано замовлення №{ids[count - 1]}.");
    }
    static void Store(int[] ids, string[] brands, string[] plates, int[] codes, DateTime[] dates, double[] works, double[] parts, string[] statuses, ref int count, ref int nextId, string brand, string plate, int code, DateTime date, double work, double part, string status)
    {
        if (count >= ids.Length) return;
        ids[count] = nextId; brands[count] = brand; plates[count] = plate; codes[count] = code;
        dates[count] = date; works[count] = work; parts[count] = part; statuses[count] = status;
        count++; nextId++; dirty = true;
    }
    static void SeedOrders(int[] ids, string[] brands, string[] plates, int[] codes, DateTime[] dates, double[] works, double[] parts, string[] statuses, ref int count, ref int nextId)
    {
        if (!RequireAdmin()) return;
        if (ids.Length - count < 6) { Console.WriteLine("Недостатньо місця для шести записів."); return; }
        for (int k = 1; k <= 4; k++) if (!IsActive(k)) { Console.WriteLine("Для тестових записів потрібні активні види 1–4."); return; }
        DateTime today = DateTime.Today;
        Store(ids, brands, plates, codes, dates, works, parts, statuses, ref count, ref nextId, "Toyota", "AO1234AA", 1, today, 1800, 950, "Прийнято");
        Store(ids, brands, plates, codes, dates, works, parts, statuses, ref count, ref nextId, "Skoda", "AO5678BB", 2, today, 2500, 4200, "В роботі");
        Store(ids, brands, plates, codes, dates, works, parts, statuses, ref count, ref nextId, "Ford", "AO9012CC", 1, today, 1200, 800, "Готово");
        Store(ids, brands, plates, codes, dates, works, parts, statuses, ref count, ref nextId, "Renault", "AO3456DD", 3, today, 3200, 1700, "Прийнято");
        Store(ids, brands, plates, codes, dates, works, parts, statuses, ref count, ref nextId, "Honda", "AO7890EE", 2, today.AddDays(-2), 1600, 3000, "В роботі");
        Store(ids, brands, plates, codes, dates, works, parts, statuses, ref count, ref nextId, "Volkswagen", "AO2468FF", 4, today.AddDays(-1), 900, 200, "Готово");
        Console.WriteLine("Додано 6 тестових замовлень.");
    }
    static void PrintOrders(int[] ids, string[] brands, string[] plates, int[] codes, DateTime[] dates, double[] works, double[] parts, string[] statuses, int count)
    {
        if (count == 0) { Console.WriteLine("Замовлень поки немає."); return; }
        Header();
        for (int i = 0; i < count; i++) Row(ids, brands, plates, codes, dates, works, parts, statuses, i);
        Console.WriteLine($"Замовлень: {count}.");
        DateTime current = DateTime.Today;
        Console.WriteLine($"Підсумки за {current:MM.yyyy}:");
        PrintMonthlyTotals(codes, dates, works, parts, count, current.Year, current.Month);
    }
    static double TotalForWorkType(int[] codes, DateTime[] dates, double[] works, double[] parts, int count, int year, int month, int code)
    {
        double total = 0;
        for (int i = 0; i < count; i++) if (codes[i] == code && dates[i].Year == year && dates[i].Month == month) total += works[i] + parts[i];
        return total;
    }
    static void PrintMonthlyTotals(int[] codes, DateTime[] dates, double[] works, double[] parts, int count, int year, int month)
    {
        double grand = 0;
        for (int code = 1; code <= catCount; code++) { double total = TotalForWorkType(codes, dates, works, parts, count, year, month, code); Console.WriteLine($"{CategoryName(code)}: {total:F2} грн"); grand += total; }
        Console.WriteLine($"Разом: {grand:F2} грн.");
    }
    static string ReadText(string prompt)
    {
        while (true) { Console.Write(prompt); string text = Normalize(Console.ReadLine()); if (text.Length > 0 && text.Length <= 60) return text; Console.WriteLine("Введіть непорожній текст до 60 символів."); }
    }
    static DateTime ReadDate(string prompt)
    {
        while (true) { Console.Write(prompt); if (DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date) && date.Year >= 2000 && date.Date <= DateTime.Today) return date; Console.WriteLine("Введіть коректну дату не пізніше сьогоднішньої у форматі дд.мм.рррр."); }
    }
    static int ReadInt(string prompt, int min, int max)
    {
        while (true) { Console.Write(prompt); if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max) return v; Console.WriteLine($"Введіть ціле число від {min} до {max}."); }
    }
    static double ReadDouble(string prompt, double min, double max)
    {
        while (true) { Console.Write(prompt); string input = Normalize(Console.ReadLine()).Replace(',', '.'); if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && !double.IsNaN(v) && !double.IsInfinity(v) && v >= min && v <= max) return v; Console.WriteLine($"Введіть число від {min} до {max}."); }
    }


    private const double LaborRate = 850.0;
    private const double PartsCost = 1200.0;
    private const int MaxRows = 10;
    private const int MaxColumns = 12;

    static void Legacy8()
    {
        if (!RequireAdmin()) return;
        Console.OutputEncoding = Encoding.UTF8;
        bool running = true;

        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1": ShowAbout(); Pause(); break;
                case "2": ShowCostTable(); Pause(); break;
                case "3": ShowWorkloadTable(); Pause(); break;
                case "0": running = false; break;
                default: Console.WriteLine("Немає такого пункту меню."); Pause(); break;
            }
        }

        Console.WriteLine("Роботу програми завершено.");
    }

    // Виводить головне меню застосунку.
    static void ShowMenu()
    {
        Console.WriteLine("======================================");
        Console.WriteLine("   СЕРВІСНИЙ ЦЕНТР РЕМОНТУ АВТОМОБІЛІВ");
        Console.WriteLine("======================================");
        Console.WriteLine("1 — Довідка про програму");
        Console.WriteLine("2 — Таблиця вартості ремонту");
        Console.WriteLine("3 — Суми за видами робіт і місяцями");
        Console.WriteLine("0 — Вихід");
        Console.Write("Ваш вибір: ");
    }

    // Показує інформацію про тему, сутності та поля.
    static void ShowAbout()
    {
        Console.WriteLine("Тема: Сервісний центр з ремонту автомобілів");
        Console.WriteLine("Сутності: Користувач, Замовлення на ремонт, Вид робіт (довідник).");
        Console.WriteLine("Поля сутності «Замовлення на ремонт»:");
        Console.WriteLine("int номер замовлення");
        Console.WriteLine("string марка авто");
        Console.WriteLine("string держномер");
        Console.WriteLine("int код виду робіт");
        Console.WriteLine("DateTime дата прийому");
        Console.WriteLine("double вартість робіт");
        Console.WriteLine("double вартість запчастин");
        Console.WriteLine("string статус");
        Console.WriteLine("Підсумкова величина: сума по кожному виду робіт за місяць.");
    }

    // Повертає повну вартість: робота плюс запчастини.
    static double CalculateCost(double hours, double rate, double parts)
    {
        return hours * rate + parts;
    }

    // Запитує межі та крок і передає їх методу табулювання.
    static void ShowCostTable()
    {
        Console.WriteLine("ТАБЛИЦЯ ОРІЄНТОВНОЇ ВАРТОСТІ РЕМОНТУ");
        double start = ReadDouble8("Початок (кількість годин, 0..1000): ", 0, 1000);
        double end = ReadDouble8("Кінець (години, не менше початку): ", start, 1000);
        double step = ReadDouble8("Крок (0,1..100): ", 0.1, 100);
        PrintCostTable(start, end, step);
    }

    // Табулювання з трьома параметрами: початок, кінець і крок.
    static void PrintCostTable(double start, double end, double step)
    {
        Console.WriteLine();
        Console.WriteLine($"{"Години",12} | {"Вартість, грн",18}");
        Console.WriteLine(new string('-', 34));

        for (double hours = start; hours <= end + 1e-9; hours += step)
        {
            double total = CalculateCost(hours, LaborRate, PartsCost);
            Console.WriteLine($"{hours,12:F2} | {total,18:F2}");
        }
    }

    // Таблиця сум за видами робіт і місяцями з підсумками.
    static void ShowWorkloadTable()
    {
        Console.WriteLine("СУМИ ЗА ВИДАМИ РОБІТ І МІСЯЦЯМИ");
        int rows = ReadInt8($"Кількість видів робіт (1..{MaxRows}): ", 1, MaxRows);
        int columns = ReadInt8($"Кількість місяців (1..{MaxColumns}): ", 1, MaxColumns);

        double[,] amounts = new double[MaxRows, MaxColumns];
        double[] columnTotals = new double[MaxColumns];
        double grandTotal = 0;

        for (int row = 0; row < rows; row++)
        {
            double rowTotal = 0;

            for (int column = 0; column < columns; column++)
            {
                amounts[row, column] = (row + 1) * 1000 + (column + 1) * 500;
                rowTotal += amounts[row, column];
                columnTotals[column] += amounts[row, column];
            }

            grandTotal += rowTotal;
        }

        Console.WriteLine();
        Console.Write($"{"Вид робіт",14}");
        for (int column = 0; column < columns; column++)
            Console.Write($" | {"Місяць " + (column + 1),12}");
        Console.WriteLine($" | {"Разом",12}");
        Console.WriteLine(new string('-', 16 + (columns + 1) * 15));

        for (int row = 0; row < rows; row++)
        {
            double rowTotal = 0;
            Console.Write($"{"Вид " + (row + 1),14}");

            for (int column = 0; column < columns; column++)
            {
                Console.Write($" | {amounts[row, column],12:F2}");
                rowTotal += amounts[row, column];
            }

            Console.WriteLine($" | {rowTotal,12:F2}");
        }

        Console.WriteLine(new string('-', 16 + (columns + 1) * 15));
        Console.Write($"{"Разом",14}");
        for (int column = 0; column < columns; column++)
            Console.Write($" | {columnTotals[column],12:F2}");
        Console.WriteLine($" | {grandTotal,12:F2}");
        Console.WriteLine("Примітка: суми умовні, демонстраційні.");
    }

    // Читає дійсне число в межах і повторює запит у разі помилки.
    static double ReadDouble8(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";

            if (!double.TryParse(input, out double value))
            {
                Console.WriteLine("Помилка: введіть число.");
                continue;
            }

            if (double.IsNaN(value) || double.IsInfinity(value) || value < min || value > max)
            {
                Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                continue;
            }

            return value;
        }
    }

    // Читає ціле число в межах і повторює запит у разі помилки.
    static int ReadInt8(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out int value))
            {
                Console.WriteLine("Помилка: введіть ціле число.");
                continue;
            }

            if (value < min || value > max)
            {
                Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                continue;
            }

            return value;
        }
    }

    // Пауза перед поверненням до меню та очищення консолі.
    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Натисніть будь-яку клавішу, щоб продовжити...");
        Console.ReadKey(true);
        Console.Clear();
    }



    const int Capacity9 = 100;
    static void Legacy9()
    {
        if (!RequireAdmin()) return;
        Console.OutputEncoding = Encoding.UTF8;
        double[] costs = new double[Capacity9];
        int count = 0;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("АВТОСЕРВІС — ЛР9. Вартість ремонтних робіт");
            Console.WriteLine("1. Показати значення\n2. Додати значення\n3. Видалити за номером\n4. Показати статистику\n5. Дослід: значення та посилання\n6. Про програму\n0. Вихід");
            int choice = ReadInt9("Вибір: ", 0, 6);
            if (choice == 0) break;
            switch (choice)
            {
                case 1: PrintValues(costs, count); break;
                case 2:
                    if (count == Capacity9) Console.WriteLine("Сховище заповнене.");
                    else { double value = ReadDouble9("Вартість робіт, грн: ", 0, 1000000); AddValue(costs, ref count, value); Console.WriteLine($"Значень у Main після виклику: {count}."); }
                    break;
                case 3: RemoveAt(costs, ref count, ReadInt9("Номер рядка: ", 1, 101)); break;
                case 4:
                    Statistics9(costs, count, out double sum, out double average);
                    Console.WriteLine($"Кількість: {count}; сума: {sum:F2} грн; середнє: {average:F2} грн.");
                    if (FindMaximum(costs, count, out double max, out int number)) Console.WriteLine($"Найбільше: {max:F2} грн, номер {number}.");
                    else Console.WriteLine("Набір порожній, максимуму немає.");
                    break;
                case 5: DemonstratePassing(); break;
                case 6: Console.WriteLine("Бушко Михайло, КН-21. Тема №4 — Автосервіс. Лабораторна №9."); break;
            }
            Console.Write("\nEnter — продовжити..."); Console.ReadLine();
        }
    }
    static void AddValue(double[] values, ref int count, double value)
    {
        if (count >= values.Length) { Console.WriteLine("Сховище заповнене."); return; }
        values[count] = value; count++;
    }
    static void PrintValues(double[] values, int count)
    {
        if (count == 0) { Console.WriteLine("Значень поки немає."); return; }
        Console.WriteLine($"{"№",5} {"Вартість робіт, грн",22}");
        for (int i = 0; i < count; i++) Console.WriteLine($"{i + 1,5} {values[i],22:F2}");
        Console.WriteLine($"Усього: {count}.");
    }
    static bool FindMaximum(double[] values, int count, out double maximum, out int number)
    {
        maximum = 0; number = 0;
        if (count == 0) return false;
        maximum = values[0]; number = 1;
        for (int i = 1; i < count; i++) if (values[i] > maximum) { maximum = values[i]; number = i + 1; }
        return true;
    }
    static void Statistics9(double[] values, int count, out double sum, out double average)
    {
        sum = 0;
        for (int i = 0; i < count; i++) sum += values[i];
        average = count == 0 ? 0 : sum / count;
    }
    static void RemoveAt(double[] values, ref int count, int index)
    {
        if (index < 1 || index > count) { Console.WriteLine("Неправильний номер; масив не змінено."); return; }
        for (int i = index - 1; i < count - 1; i++) values[i] = values[i + 1];
        count--; values[count] = 0;
        Console.WriteLine($"Видалено рядок {index}; залишилося {count}.");
    }
    static void TryChangeNumber(int value) { value += 100; Console.WriteLine($"У методі int = {value}"); }
    static void ChangeFirstElement(int[] values) { values[0] += 100; Console.WriteLine($"У методі масив[0] = {values[0]}"); }
    static void DemonstratePassing()
    {
        int number = 50; int[] numbers = { 50 };
        Console.WriteLine($"До: int = {number}; масив[0] = {numbers[0]}");
        TryChangeNumber(number); ChangeFirstElement(numbers);
        Console.WriteLine($"Після: int = {number}; масив[0] = {numbers[0]}");
        Console.WriteLine("int передано копією; елемент масиву змінено в тому самому об'єкті.");
    }
    static int ReadInt9(string prompt, int min, int max)
    {
        while (true) { Console.Write(prompt); if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max) return v; Console.WriteLine($"Введіть ціле число від {min} до {max}."); }
    }
    static double ReadDouble9(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt); string input = Normalize(Console.ReadLine()).Replace(',', '.');
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && !double.IsNaN(v) && !double.IsInfinity(v) && v >= min && v <= max) return v;
            Console.WriteLine($"Введіть число від {min} до {max}.");
        }
    }


    // Лінійний пошук за номером.
    static int FindIndexById(int[] ids, int count, int id)
    {
        for (int i = 0; i < count; i++) if (ids[i] == id) return i;
        return -1;
    }
    static void Header() => Console.WriteLine($"{"№",4} | {Fit("Марка",15)} | {Fit("Номер",15)} | {Fit("Вид",20)} | {Fit("Дата",10)} | {"Роботи",10} | {"Запчастини",11} | {Fit("Статус",15)}");
    static void Row(int[] ids, string[] brands, string[] plates, int[] codes, DateTime[] dates, double[] works, double[] parts, string[] statuses, int i)
    {
        Console.WriteLine($"{ids[i],4} | {Fit(brands[i],15)} | {Fit(plates[i],15)} | {Fit(CategoryName(codes[i]),20)} | {dates[i]:dd.MM.yyyy} | {works[i],10:F2} | {parts[i],11:F2} | {Fit(statuses[i],15)}");
    }
    // Виводимо всі збіги, заголовок лише за наявності результату.
    static void Search(int[] ids, string[] brands, string[] plates, int[] codes, DateTime[] dates, double[] works, double[] parts, string[] statuses, int count, bool range)
    {
        string query = ""; bool prefix = false;
        double from = 0, to = 0;
        if (range)
        {
            from = ReadDouble("Від: ", 0, 1000000);
            to = ReadDouble("До: ", 0, 1000000);
            if (from > to) { Console.WriteLine("Нижня межа більша за верхню."); return; }
        }
        else { Console.Write("Текст для пошуку: "); query = Normalize(Console.ReadLine()); if (query.Length == 0) { Console.WriteLine("Порожній запит."); return; } prefix = ReadInt("1 — будь-де, 2 — з початку: ", 1, 2) == 2; }
        int found = 0;
        for (int i = 0; i < count; i++)
        {
            string fields = "";
            if (!range)
            {
                if (Matches(brands[i], query, prefix)) fields += "марка; ";
                if (Matches(plates[i], query, prefix)) fields += "номер; ";
                if (Matches(CategoryName(codes[i]), query, prefix)) fields += "вид робіт; ";
                if (Matches(statuses[i], query, prefix)) fields += "статус; ";
            }
            if (!(range ? works[i] >= from && works[i] <= to : fields.Length > 0)) continue;
            if (found == 0) Header();
            Row(ids, brands, plates, codes, dates, works, parts, statuses, i); found++;
            if (!range) Console.WriteLine("Збіг: " + fields);
        }
        Console.WriteLine(found == 0 ? "Збігів немає." : $"Знайдено: {found}");
    }

    // Enter зберігає старе значення; неправильне введення повторюється.
    static string Optional(string label, string old, Func<string, bool> valid)
    {
        while (true)
        {
            Console.Write($"{label} [{old}]: ");
            string value = Normalize(Console.ReadLine());
            if (value == "") return old;
            if (valid(value)) return value;
            Console.WriteLine("Некоректне значення.");
        }
    }
    static bool ValidMoney(string x) => double.TryParse(x.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0 && v <= 1000000;
    static double EditMoney(string label, double old) => double.Parse(Optional(label, old.ToString(CultureInfo.InvariantCulture), ValidMoney).Replace(',', '.'), CultureInfo.InvariantCulture);
    static void Edit(int[] ids, string[] brands, string[] plates, int[] codes, DateTime[] dates, double[] works, double[] parts, string[] statuses, int count)
    {
        if (!RequireAdmin()) return;
        int i = FindIndexById(ids, count, ReadInt("Номер: ", 1, int.MaxValue));
        if (i < 0) { Console.WriteLine("Запису немає."); return; }
        brands[i] = Optional("Марка", brands[i], ValidName);
        plates[i] = Optional("Держномер", plates[i], ValidPlate);
        codes[i] = int.Parse(Optional("Код виду робіт", codes[i].ToString(), x => int.TryParse(x, out int v) && IsActive(v)));
        dates[i] = DateTime.ParseExact(Optional("Дата", dates[i].ToString("dd.MM.yyyy"), x => DateTime.TryParseExact(x, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d) && d.Year >= 2000 && d <= DateTime.Today), "dd.MM.yyyy", CultureInfo.InvariantCulture);
        works[i] = EditMoney("Роботи", works[i]);
        parts[i] = EditMoney("Запчастини", parts[i]);
        statuses[i] = Optional("Статус", statuses[i], ValidName);
        dirty = true; Console.WriteLine("Запис змінено.");
    }

    // Зсув усіх полів синхронно; nextId не змінюємо.
    static void Delete(int[] ids, string[] brands, string[] plates, int[] codes, DateTime[] dates, double[] works, double[] parts, string[] statuses, ref int count)
    {
        if (!RequireAdmin()) return;
        int index = FindIndexById(ids, count, ReadInt("Номер: ", 1, int.MaxValue));
        if (index < 0) { Console.WriteLine("Запису немає."); return; }
        if (ReadInt("Видалити? 1 — так, 0 — ні: ", 0, 1) == 0) return;
        for (int i = index; i < count - 1; i++)
        {
            ids[i] = ids[i+1]; brands[i] = brands[i+1]; plates[i] = plates[i+1]; codes[i] = codes[i+1];
            dates[i] = dates[i+1]; works[i] = works[i+1]; parts[i] = parts[i+1]; statuses[i] = statuses[i+1];
        }
        count--;
        ids[count] = codes[count] = 0; brands[count] = plates[count] = statuses[count] = "";
        dates[count] = default; works[count] = parts[count] = 0;
        dirty = true; Console.WriteLine("Видалено.");
    }

    static void OrderStats(int[] ids, int[] codes, DateTime[] dates, double[] works, double[] parts, int count, int year, int month, out int number, out double[] totals, out double min, out double max, out int minId, out int maxId, out double mean)
    {
        number = count; totals = new double[21]; min = max = mean = 0; minId = maxId = 0;
        if (count == 0) return;
        min = max = works[0]; minId = maxId = ids[0];
        // Один прохід: суми за місяць і статистика вартості робіт.
        for (int i = 0; i < count; i++)
        {
            if (dates[i].Year == year && dates[i].Month == month && codes[i] >= 1 && codes[i] <= 20) totals[codes[i]] += works[i] + parts[i];
            if (works[i] < min) { min = works[i]; minId = ids[i]; }
            if (works[i] > max) { max = works[i]; maxId = ids[i]; }
            mean += works[i];
        }
        mean /= count;
    }
    static void ShowStats(int[] ids, int[] codes, DateTime[] dates, double[] works, double[] parts, int count)
    {
        if (count == 0) { Console.WriteLine("Замовлень немає."); return; }
        int year = ReadInt("Рік: ", 2000, 2100), month = ReadInt("Місяць: ", 1, 12);
        OrderStats(ids, codes, dates, works, parts, count, year, month, out int n, out double[] totals, out double min, out double max, out int minId, out int maxId, out double mean);
        Console.WriteLine($"Кількість: {n}; мінімум: {min:F2} (№{minId}); максимум: {max:F2} (№{maxId}); середнє: {mean:F2}");
        for (int i = 1; i <= catCount; i++) Console.WriteLine($"{CategoryName(i)}: {totals[i]:F2} грн");
    }

    const int CatCapacity = 20;
    static int[] catIds = new int[CatCapacity];
    static string[] catNames = new string[CatCapacity];
    static bool[] catActive = new bool[CatCapacity];
    static int catCount = 0, nextCatId = 1;
    // Назва унікальна незалежно від регістру.
    static void AddCategory(string name)
    {
        if (userCount > 0 && !RequireAdmin()) return;
        for (int i = 0; i < catCount; i++)
            if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase)) { Console.WriteLine("Назва вже існує."); return; }
        if (catCount == CatCapacity) { Console.WriteLine("Довідник заповнений."); return; }
        catIds[catCount] = nextCatId++; catNames[catCount] = name; catActive[catCount] = true; catCount++; dirty = true;
    }
    static void PrintCategories(bool activeOnly)
    {
        int shown = 0;
        for (int i = 0; i < catCount; i++)
            if (!activeOnly || catActive[i]) { Console.WriteLine($"{catIds[i]}: {catNames[i]} — {(catActive[i] ? "активний" : "вимкнений")}"); shown++; }
        if (shown == 0) Console.WriteLine("Немає позицій.");
    }
    static void DirectoryMenu()
    {
        if (!RequireAdmin()) return;
        while (true)
        {
            int choice = ReadInt("1 — перегляд, 2 — додати, 3 — вимкнути, 0 — назад: ", 0, 3);
            if (choice == 0) return;
            if (choice == 1) PrintCategories(false);
            if (choice == 2) AddCategory(ReadChecked("Назва: ", ValidName));
            if (choice == 3) DisableCategory();
        }
    }
    static void InitCategories()
    {
        AddCategory("Діагностика"); AddCategory("Ремонт двигуна"); AddCategory("Ходова частина"); AddCategory("Електрика"); AddCategory("ТО");
    }

    static void DisableCategory()
    {
        if (!RequireAdmin()) return;
        PrintCategories(false);
        int i = FindIndexById(catIds, catCount, ReadInt("Код: ", 1, int.MaxValue));
        if (i < 0) { Console.WriteLine("Позиції немає."); return; }
        catActive[i] = false; dirty = true;
        Console.WriteLine("Позицію вимкнено.");
    }

    static string CategoryName(int id)
    {
        int i = FindIndexById(catIds, catCount, id);
        return i < 0 ? "(невідома)" : catNames[i];
    }
    static bool IsActive(int id)
    {
        int i = FindIndexById(catIds, catCount, id);
        return i >= 0 && catActive[i];
    }
    static int ChooseCategory()
    {
        bool any = false;
        for (int i = 0; i < catCount; i++) if (catActive[i]) any = true;
        if (!any) { Console.WriteLine("Немає активних видів робіт; замовлення не додано."); return 0; }
        PrintCategories(true);
        while (true)
        {
            int id = ReadInt("Код активного виду (0 — скасувати): ", 0, int.MaxValue);
            if (id == 0 || IsActive(id)) return id;
            Console.WriteLine("Виберіть активний вид.");
        }
    }

    // Рядки — види робіт, стовпці — місяці вибраного року.
    static double[,] BuildGrid(int[] codes, DateTime[] dates, double[] works, double[] parts, int count, int year, bool sumMode)
    {
        double[,] grid = new double[catCount, 12];
        for (int i = 0; i < count; i++)
        {
            int row = FindIndexById(catIds, catCount, codes[i]);
            if (row >= 0 && dates[i].Year == year) grid[row, dates[i].Month - 1] += sumMode ? works[i] + parts[i] : 1;
        }
        return grid;
    }
    // Підсумки рядків і стовпців обчислюються незалежно.
    static void PrintGrid(double[,] grid)
    {
        if (grid.GetLength(0) == 0) { Console.WriteLine("Довідник порожній."); return; }
        Console.Write("Вид робіт                     ");
        for (int j = 0; j < 12; j++) Console.Write($"{j+1,12}");
        Console.WriteLine($"{"Разом",12}");
        double rowGrand = 0, colGrand = 0;
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            double rowTotal = 0;
            Console.Write($"{Fit(catNames[i],30)}");
            for (int j = 0; j < 12; j++) { Console.Write($"{grid[i,j],12:F2}"); rowTotal += grid[i,j]; }
            Console.WriteLine($"{rowTotal,12:F2}"); rowGrand += rowTotal;
        }
        Console.Write($"{"Разом",-30}");
        for (int j = 0; j < 12; j++)
        {
            double colTotal = 0;
            for (int i = 0; i < grid.GetLength(0); i++) colTotal += grid[i,j];
            Console.Write($"{colTotal,12:F2}"); colGrand += colTotal;
        }
        Console.WriteLine($"{colGrand,12:F2}");
        Console.WriteLine($"Рядки: {rowGrand:F2}; стовпці: {colGrand:F2}; збіг: {(Math.Abs(rowGrand-colGrand) < 0.000001 ? "так" : "ні")}");
    }
    // Нормалізація пробілів перед збереженням і пошуком.
    static string Normalize(string input)
    {
        string result = (input ?? "").Trim();
        while (result.Contains("  ")) result = result.Replace("  ", " ");
        return result;
    }

    // Назва має містити принаймні дві літери.
    static bool ValidName(string value)
    {
        int letters = 0;
        foreach (char c in value)
        {
            if (char.IsLetter(c)) letters++;
            else if (c != ' ' && c != '-' && c != '\'' && c != '’') return false;
        }
        return letters >= 2 && value.Length <= 60;
    }
    static bool ValidPlate(string value)
    {
        if (value.Length < 2 || value.Length > 15) return false;
        foreach (char c in value) if (!char.IsLetterOrDigit(c) && c != ' ' && c != '-') return false;
        return true;
    }
    static string ReadChecked(string prompt, Func<string, bool> valid)
    {
        while (true)
        {
            string value = ReadText(prompt);
            if (valid(value)) return value;
            Console.WriteLine("Некоректні символи або довжина.");
        }
    }

    // Ширина є максимальною і мінімальною одночасно.
    static string Fit(string value, int width)
    {
        return value.Length <= width ? value.PadRight(width) : value.Substring(0, width - 1) + "…";
    }

    static bool Matches(string value, string query, bool prefix)
    {
        return prefix ? value.StartsWith(query, StringComparison.OrdinalIgnoreCase) : value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    static void EncodingDemo()
    {
        Console.Write("Рядок: "); string text = Console.ReadLine() ?? "";
        int symbols = 0;
        Console.WriteLine("Символ | Unicode | UTF-8 (байти)");
        foreach (Rune rune in text.EnumerateRunes())
        {
            Console.WriteLine($"{rune} | U+{rune.Value:X4} ({rune.Value}) | {rune.Utf8SequenceLength}");
            symbols++;
        }
        Console.WriteLine($"Символів: {symbols}; UTF-16 одиниць: {text.Length}; UTF-8 байтів: {Encoding.UTF8.GetByteCount(text)}");
    }

    const int UserCapacity = 50;
    static int[] userIds = new int[UserCapacity], hashes = new int[UserCapacity];
    static string[] logins = new string[UserCapacity], fullNames = new string[UserCapacity], roles = new string[UserCapacity];
    static bool[] userActive = new bool[UserCapacity];
    static int userCount = 0, nextUserId = 1, currentUser = -1;
    // Навчальний відбиток, не криптографічний захист.
    static int PasswordHash(string password)
    {
        int hash = 7;
        unchecked { foreach (char c in password) hash = hash * 31 + c; }
        return hash;
    }
    static string ReadPassword(string prompt)
    {
        Console.Write(prompt); string password = "";
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return password; }
            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0) { password = password.Substring(0, password.Length - 1); Console.Write("\b \b"); }
            }
            else if (!char.IsControl(key.KeyChar)) { password += key.KeyChar; Console.Write("*"); }
        }
    }
    static void StoreUser(string login, string name, string password, string role)
    {
        userIds[userCount] = nextUserId++; logins[userCount] = login; fullNames[userCount] = name;
        hashes[userCount] = PasswordHash(password); roles[userCount] = role; userActive[userCount++] = true; dirty = true;
    }
    static bool InitUsers()
    {
        if (userCount != 0) return true;
        if (usersLoadFailed) { Console.WriteLine("Відновіть файл users.txt перед запуском."); return false; }
        Console.WriteLine("Перший запуск: створення адміністратора (логін admin).");
        string password;
        do { password = ReadPassword("Задайте навчальний пароль (мін. 4): "); } while (password.Length < 4);
        StoreUser("admin", "Адміністратор", password, "адміністратор");
        return true;
    }

    static bool ValidLogin(string login)
    {
        if (login.Length < 3 || login.Length > 20) return false;
        foreach (char c in login) if (!char.IsLetterOrDigit(c) && c != '_' && c != '-') return false;
        return true;
    }
    static bool Register()
    {
        if (userCount >= UserCapacity) { Console.WriteLine("Сховище заповнене."); return false; }
        string login = ReadChecked("Логін: ", ValidLogin);
        for (int i = 0; i < userCount; i++) if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)) { Console.WriteLine("Логін зайнятий."); return false; }
        string password = ReadPassword("Пароль: ");
        if (password.Length < 4) { Console.WriteLine("Пароль закороткий."); return false; }
        StoreUser(login, ReadChecked("Прізвище та ім’я: ", ValidName), password, "користувач");
        Console.WriteLine("Користувача створено."); return true;
    }

    static int Login()
    {
        string login = ReadText("Логін: "); int hash = PasswordHash(ReadPassword("Пароль: "));
        for (int i = 0; i < userCount; i++)
            if (userActive[i] && hashes[i] == hash && string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)) return i;
        Console.WriteLine("Неправильний логін або пароль."); return -1;
    }
    static bool Authenticate()
    {
        while (currentUser < 0)
        {
            int choice = ReadInt("1 — вхід, 2 — реєстрація, 0 — вихід: ", 0, 2);
            if (choice == 0) return false;
            if (choice == 2) Register(); else currentUser = Login();
        }
        return true;
    }

    static bool IsAdmin() => currentUser >= 0 && userActive[currentUser] && roles[currentUser] == "адміністратор";
    static bool RequireAdmin()
    {
        if (IsAdmin()) return true;
        Console.WriteLine("Доступ заборонено."); return false;
    }
    static void ChangePassword()
    {
        if (currentUser < 0 || !userActive[currentUser]) return;
        if (PasswordHash(ReadPassword("Поточний пароль: ")) != hashes[currentUser]) { Console.WriteLine("Неправильний пароль."); return; }
        string first = ReadPassword("Новий пароль: "), second = ReadPassword("Повторіть: ");
        if (first.Length < 4 || first != second) { Console.WriteLine("Паролі не збігаються або закороткі."); return; }
        hashes[currentUser] = PasswordHash(first); dirty = true; Console.WriteLine("Пароль змінено.");
    }

    static string PathTo(string name) => Path.Combine(AppContext.BaseDirectory, name);
    static string[] RecordFields(int i) => new string[] { ids[i].ToString(), brands[i], plates[i], workCodes[i].ToString(), accepted[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture), workCosts[i].ToString(CultureInfo.InvariantCulture), partCosts[i].ToString(CultureInfo.InvariantCulture), statuses[i] };
    static bool WriteLines(string name, string[] lines)
    {
        try { File.WriteAllLines(PathTo(name), lines, Encoding.UTF8); Console.WriteLine("Збережено: " + PathTo(name)); return true; }
        catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав доступу."); }
        catch (DirectoryNotFoundException) { Console.WriteLine("Папку не знайдено."); }
        catch (IOException e) { Console.WriteLine("Помилка запису (можливо, файл відкритий в Excel): " + e.Message); }
        return false;
    }
    static bool SaveRecords()
    {
        string[] lines = new string[count];
        for (int i = 0; i < count; i++) lines[i] = string.Join(";", RecordFields(i));
        return WriteLines("records.txt", lines);
    }

    static string[] ReadLines(string name)
    {
        try { return File.ReadAllLines(PathTo(name), Encoding.UTF8); }
        catch (FileNotFoundException) { Console.WriteLine("Файл ще не існує: " + name); }
        catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав доступу: " + name); }
        catch (DirectoryNotFoundException) { Console.WriteLine("Папку не знайдено."); }
        catch (IOException e) { Console.WriteLine("Помилка читання (можливо, файл зайнятий): " + e.Message); }
        return null;
    }
    static bool ParseRecord(string[] p, out string reason)
    {
        reason = "";
        if (p.Length != 8) { reason = "очікується 8 полів"; return false; }
        if (!int.TryParse(p[0], out int id) || id < 1 || id == int.MaxValue) { reason = "некоректний номер"; return false; }
        if (FindIndexById(ids, count, id) >= 0) { reason = "повторний номер"; return false; }
        if (!ValidName(p[1]) || !ValidPlate(p[2]) || !ValidName(p[7])) { reason = "некоректний текст"; return false; }
        if (!int.TryParse(p[3], out int code) || FindIndexById(catIds, catCount, code) < 0) { reason = "невідомий вид робіт"; return false; }
        if (!DateTime.TryParseExact(p[4], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date) || date.Year < 2000 || date > DateTime.Today) { reason = "некоректна дата"; return false; }
        if (!double.TryParse(p[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double work) || !double.TryParse(p[6], NumberStyles.Float, CultureInfo.InvariantCulture, out double part) || !(work >= 0 && work <= 1000000 && part >= 0 && part <= 1000000)) { reason = "некоректна вартість"; return false; }
        if (count == Capacity) { reason = "сховище заповнене"; return false; }
        ids[count] = id; brands[count] = p[1]; plates[count] = p[2]; workCodes[count] = code; accepted[count] = date; workCosts[count] = work; partCosts[count] = part; statuses[count] = p[7]; count++; nextId = Math.Max(nextId, id + 1); return true;
    }
    static bool recordsLoadFailed;
    static void LoadRecords()
    {
        recordsLoadFailed=false;
        string[] lines = ReadLines("records.txt");
        if (lines == null) { recordsLoadFailed=File.Exists(PathTo("records.txt")); return; }
        int nonEmpty = 0;
        foreach (string line in lines) if (!string.IsNullOrWhiteSpace(line)) nonEmpty++;
        if (nonEmpty > Capacity) { recordsLoadFailed=true; Console.WriteLine("Файл перевищує місткість; замовлення не замінено."); return; }
        count = 0; nextId = 1;
        for (int i = 0; i < lines.Length; i++) { if (string.IsNullOrWhiteSpace(lines[i])) continue; if (count == Capacity) break; if (!ParseRecord(lines[i].Split(';'), out string reason)) Console.WriteLine($"Рядок {i+1}: {reason}"); }
        Console.WriteLine($"Завантажено замовлень: {count}");
    }

    static bool SaveAll()
    {
        if (recordsLoadFailed || usersLoadFailed) { Console.WriteLine("Збереження заблоковано: спочатку відновіть файли та повторіть завантаження."); return false; }
        string[] categories = new string[catCount], users = new string[userCount];
        for (int i = 0; i < catCount; i++) categories[i] = $"{catIds[i]};{catNames[i]};{catActive[i]}";
        for (int i = 0; i < userCount; i++) users[i] = $"{userIds[i]};{logins[i]};{fullNames[i]};{hashes[i]};{roles[i]};{userActive[i]}";
        bool a = WriteLines("categories.txt", categories), b = SaveRecords(), c = WriteLines("users.txt", users); if (a && b && c) dirty = false; return a && b && c;
    }
    static void LoadCategories()
    {
        string[] lines = ReadLines("categories.txt"); if (lines == null) return;
        catCount = 0; nextCatId = 1;
        foreach (string line in lines) { string[] p = line.Split(';'); if (catCount == CatCapacity) break; if (p.Length != 3 || !int.TryParse(p[0], out int id) || id != nextCatId || !ValidName(p[1]) || !bool.TryParse(p[2], out bool active)) continue; bool duplicate = false; for (int j=0;j<catCount;j++) if (string.Equals(catNames[j],p[1],StringComparison.OrdinalIgnoreCase)) duplicate=true; if (duplicate) continue; catIds[catCount]=id; catNames[catCount]=p[1]; catActive[catCount++]=active; nextCatId++; }
    }
    static bool usersLoadFailed;
    static void LoadUsers()
    {
        usersLoadFailed = false;
        string[] lines;
        try { lines = File.ReadAllLines(PathTo("users.txt"), Encoding.UTF8); }
        catch (FileNotFoundException) { return; }
        catch (UnauthorizedAccessException) { usersLoadFailed=true; Console.WriteLine("Немає доступу до users.txt."); return; }
        catch (IOException) { usersLoadFailed=true; Console.WriteLine("Не вдалося прочитати users.txt."); return; }
        // Preserve existing accounts if file contains no valid administrator.
        int[] newIds = new int[UserCapacity], newHashes = new int[UserCapacity]; string[] newLogins = new string[UserCapacity], newNames = new string[UserCapacity], newRoles = new string[UserCapacity]; bool[] newActive = new bool[UserCapacity]; int n=0, next=1; bool admin=false;
        foreach (string line in lines) { if (n==UserCapacity) break; string[] p=line.Split(';'); if (p.Length!=6 || !int.TryParse(p[0],out int id) || id<1 || id==int.MaxValue || !ValidLogin(p[1]) || !ValidName(p[2]) || !int.TryParse(p[3],out int hash) || (p[4]!="адміністратор" && p[4]!="користувач") || !bool.TryParse(p[5],out bool active)) continue; bool duplicate=false; for(int j=0;j<n;j++) if(newIds[j]==id || string.Equals(newLogins[j],p[1],StringComparison.OrdinalIgnoreCase)) duplicate=true; if(duplicate) continue; newIds[n]=id; newLogins[n]=p[1]; newNames[n]=p[2]; newHashes[n]=hash; newRoles[n]=p[4]; newActive[n++]=active; next=Math.Max(next,id+1); if(active && p[4]=="адміністратор") admin=true; }
        if (!admin) { usersLoadFailed=true; Console.WriteLine("Немає активного адміністратора; користувачів не замінено."); return; }
        userIds=newIds; hashes=newHashes; logins=newLogins; fullNames=newNames; roles=newRoles; userActive=newActive; userCount=n; nextUserId=next; currentUser=-1;
    }
    static void LoadAll() { LoadCategories(); LoadRecords(); LoadUsers(); }

    static bool dirty;
    static void AskSave() { if (dirty && ReadInt("Є незбережені зміни. Зберегти? 1 — так, 0 — ні: ",0,1)==1) SaveAll(); }

    const string Separator = ";";
    static string Escape(string value)
    {
        if (value.Contains(Separator) || value.Contains("\"") || value.Contains("\n") || value.Contains("\r")) return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }
    static void ExportCsv()
    {
        string[] lines = new string[count+1]; lines[0] = "Номер;Марка;Держномер;Код виду;Дата;Роботи;Запчастини;Статус";
        for (int i=0;i<count;i++) { string[] p=RecordFields(i); for(int j=0;j<p.Length;j++) p[j]=Escape(p[j]); lines[i+1]=string.Join(Separator,p); }
        WriteLines("records.csv",lines);
    }

    // Розбір одного рядка CSV з подвоєними лапками.
    static string[] SplitCsv(string line)
    {
        string[] fields = new string[8]; int n=0; bool quoted=false, closed=false; StringBuilder field=new StringBuilder();
        for(int i=0;i<line.Length;i++) { char c=line[i]; if(quoted) { if(c=='"') { if(i+1<line.Length && line[i+1]=='"') { field.Append('"'); i++; } else { quoted=false; closed=true; } } else field.Append(c); }
            else if(c==Separator[0]) { if(n>=7) return new string[0]; fields[n++]=field.ToString(); field.Clear(); closed=false; }
            else if(c=='"' && field.Length==0 && !closed) quoted=true;
            else if(closed || c=='"') return new string[0]; else field.Append(c); }
        if(quoted || n!=7) return new string[0]; fields[n]=field.ToString(); return fields;
    }
    static void ImportCsv()
    {
        string[] lines=ReadLines("records.csv"); if(lines==null) return;
        bool replace = ReadInt("1 — додати, 2 — замінити: ",1,2)==2;
        int oldCount=count, oldNext=nextId; bool oldDirty=dirty;
        int[] oldIds=(int[])ids.Clone(), oldCodes=(int[])workCodes.Clone();
        string[] oldBrands=(string[])brands.Clone(), oldPlates=(string[])plates.Clone(), oldStatuses=(string[])statuses.Clone();
        DateTime[] oldDates=(DateTime[])accepted.Clone();
        double[] oldWorks=(double[])workCosts.Clone(), oldParts=(double[])partCosts.Clone();
        if (replace) { count=0; nextId=1; }
        int read=0, good=0, bad=0, overflow=0;
        for(int i=0;i<lines.Length;i++) { if(string.IsNullOrWhiteSpace(lines[i])) continue; string[] p=SplitCsv(lines[i]); if(i==0 && p.Length==8 && p[0]=="Номер") continue; read++; if(count==Capacity) { overflow++; bad++; Console.WriteLine($"Рядок {i+1}: сховище заповнене"); continue; } if(ParseRecord(p,out string reason)) { good++; dirty=true; } else { bad++; Console.WriteLine($"Рядок {i+1}: {reason}"); } }
        Console.WriteLine($"Прочитано: {read}; прийнято: {good}; відкинуто: {bad}; понад місткість: {overflow}");
        if (replace && (good == 0 || bad > 0))
        {
            ids=oldIds; workCodes=oldCodes; brands=oldBrands; plates=oldPlates; statuses=oldStatuses;
            accepted=oldDates; workCosts=oldWorks; partCosts=oldParts;
            count=oldCount; nextId=oldNext; dirty=oldDirty;
            Console.WriteLine("Заміну скасовано; попередні замовлення збережено.");
        }
    }

}
