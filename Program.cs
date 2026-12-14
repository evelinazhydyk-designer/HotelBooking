using System;
using System.Globalization;
using System.Text;

namespace HotelBooking
{
    internal class Program
    {
        // Місткість сховища: більше за Capacity бронювань програма не прийме
        const int Capacity = 100;

        // Формат дати заїзду
        const string DateFormat = "dd.MM.yyyy";

        // Паралельні масиви: комірки з однаковим індексом описують одне бронювання.
        // Сума до сплати (ночі x ціна) обчислюється під час виведення, а не зберігається.
        static int[] bookingIds = new int[Capacity];            // номер броні
        static string[] guests = new string[Capacity];          // прізвище гостя
        static int[] rooms = new int[Capacity];                 // номер кімнати
        static string[] categories = new string[Capacity];      // категорія номера
        static DateTime[] checkIns = new DateTime[Capacity];    // дата заїзду
        static int[] nights = new int[Capacity];                // кількість ночей
        static decimal[] prices = new decimal[Capacity];        // ціна за ніч, грн
        static bool[] isPaid = new bool[Capacity];              // чи сплачено

        static int count = 0;    // скільки перших комірок зайнято
        static int nextId = 1;   // номер, який отримає наступна бронь

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            AddDemoBookings();

            bool working = true;
            while (working)
            {
                PrintMenu();
                string choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1": AddBooking(); break;
                    case "2": ShowAll(); break;
                    case "3": FindBooking(); break;
                    case "4": DeleteBooking(); break;
                    case "0": working = false; break;
                    default:
                        Console.WriteLine("Такого пункту в меню немає, спробуйте ще раз.");
                        break;
                }
            }
            Console.WriteLine("До побачення!");
        }

        static void PrintMenu()
        {
            Console.WriteLine();
            Console.WriteLine("====== Готель: бронювання номерів ======");
            Console.WriteLine("1. Додати бронювання");
            Console.WriteLine("2. Показати всі бронювання");
            Console.WriteLine("3. Знайти бронювання за номером");
            Console.WriteLine("4. Видалити бронювання за номером");
            Console.WriteLine("0. Вихід");
            Console.Write("> ");
        }

        // ---------- Запис бронювання в першу вільну комірку всіх восьми масивів ----------
        static void Save(string guest, int room, string category, DateTime checkIn,
                         int nightCount, decimal price, bool paid)
        {
            bookingIds[count] = nextId;
            guests[count] = guest;
            rooms[count] = room;
            categories[count] = category;
            checkIns[count] = checkIn;
            nights[count] = nightCount;
            prices[count] = price;
            isPaid[count] = paid;
            count++;
            nextId++;
        }

        // ---------- Три демонстраційні бронювання ----------
        static void AddDemoBookings()
        {
            Save("Ковач М.", 101, "стандарт", new DateTime(2026, 12, 20), 3, 1200m, true);
            Save("Гаврилюк Н.", 205, "люкс", new DateTime(2026, 12, 21), 2, 3500m, false);
            Save("Попович Д.", 102, "напівлюкс", new DateTime(2026, 12, 22), 4, 2100m, false);
        }

        // ---------- Пошук позиції броні за номером: індекс або -1 ----------
        static int FindIndex(int id)
        {
            int index = 0;
            while (index < count)          // перебираємо лише заповнену частину
            {
                if (bookingIds[index] == id)
                {
                    return index;
                }
                index++;
            }
            return -1;
        }

        // ---------- Сума до сплати за бронювання - обчислюване значення ----------
        static decimal Total(int index)
        {
            return nights[index] * prices[index];
        }

        // ---------- Чи вільна кімната на проміжок [from; to) ----------
        // Повертає індекс броні, що заважає, або -1, якщо кімната вільна
        static int Conflict(int room, DateTime from, DateTime to)
        {
            for (int i = 0; i < count; i++)
            {
                DateTime busyFrom = checkIns[i];
                DateTime busyTo = checkIns[i].AddDays(nights[i]);   // день виїзду
                // Два проміжки перетинаються, якщо кожен починається раніше,
                // ніж закінчується інший
                if (rooms[i] == room && from < busyTo && busyFrom < to)
                {
                    return i;
                }
            }
            return -1;
        }

        // ---------- Дія 1: додати бронювання ----------
        static void AddBooking()
        {
            if (count == Capacity)
            {
                Console.WriteLine($"Неможливо додати: усі {Capacity} комірок зайняті.");
                return;
            }

            Console.WriteLine("-- Нове бронювання --");

            Console.Write("Прізвище гостя: ");
            string guest = (Console.ReadLine() ?? "").Trim();
            if (guest == "")
            {
                Console.WriteLine("Прізвище гостя не введено. Бронювання скасовано.");
                return;
            }

            Console.Write("Номер кімнати (1-999): ");
            if (!int.TryParse(Console.ReadLine(), out int room) || room < 1 || room > 999)
            {
                Console.WriteLine("Номер кімнати - ціле число від 1 до 999. " +
                                  "Бронювання скасовано.");
                return;
            }

            Console.Write("Категорія (стандарт / напівлюкс / люкс): ");
            string category = (Console.ReadLine() ?? "").Trim().ToLower();
            if (category != "стандарт" && category != "напівлюкс" && category != "люкс")
            {
                Console.WriteLine("Невідома категорія. Бронювання скасовано.");
                return;
            }

            Console.Write("Дата заїзду (дд.мм.рррр): ");
            string dateText = (Console.ReadLine() ?? "").Trim();
            if (!DateTime.TryParseExact(dateText, DateFormat, CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateTime checkIn))
            {
                Console.WriteLine("Дату не розпізнано, приклад: 20.12.2026. " +
                                  "Бронювання скасовано.");
                return;
            }

            Console.Write("Кількість ночей (1-30): ");
            if (!int.TryParse(Console.ReadLine(), out int nightCount) ||
                nightCount < 1 || nightCount > 30)
            {
                Console.WriteLine("Кількість ночей - ціле число від 1 до 30. " +
                                  "Бронювання скасовано.");
                return;
            }

            Console.Write("Ціна за ніч, грн: ");
            string priceText = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            bool priceOk = decimal.TryParse(priceText, NumberStyles.Number,
                                            CultureInfo.InvariantCulture, out decimal price);
            if (!priceOk || price <= 0)
            {
                Console.WriteLine("Ціна має бути додатним числом. Бронювання скасовано.");
                return;
            }

            Console.Write("Сплачено? (т/н): ");
            string paidText = (Console.ReadLine() ?? "").Trim().ToLower();
            if (paidText != "т" && paidText != "н")
            {
                Console.WriteLine("Відповідь має бути «т» або «н». Бронювання скасовано.");
                return;
            }
            bool paid = paidText == "т";

            // Кімнату не можна віддати двом гостям на ті самі ночі
            int busy = Conflict(room, checkIn, checkIn.AddDays(nightCount));
            if (busy != -1)
            {
                string busyFrom = checkIns[busy].ToString(DateFormat);
                string busyTo = checkIns[busy].AddDays(nights[busy]).ToString(DateFormat);
                Console.WriteLine($"Кімната {room} зайнята з {busyFrom} до {busyTo} " +
                                  $"(бронь №{bookingIds[busy]}). Бронювання скасовано.");
                return;
            }

            Save(guest, room, category, checkIn, nightCount, price, paid);
            Console.WriteLine($"Бронь №{bookingIds[count - 1]} збережено " +
                              $"в комірці {count - 1}. Зайнято {count} з {Capacity}.");
        }

        // ---------- Дія 2: таблиця всіх бронювань і підсумки ----------
        static void ShowAll()
        {
            if (count == 0)
            {
                Console.WriteLine("Список бронювань порожній.");
                return;
            }

            string head = $"{"№",3} | {"Гість",-12} | {"Кімн.",5} | {"Категорія",-9} | " +
                          $"{"Заїзд",-10} | {"Ночей",5} | {"Ціна/ніч",8} | " +
                          $"{"Сума",9} | {"Оплата",-11}";
            string rule = new string('=', head.Length);
            Console.WriteLine();
            Console.WriteLine(head);
            Console.WriteLine(rule);

            decimal all = 0;    // накопичувач загальної вартості
            decimal paid = 0;   // накопичувач уже сплаченого
            for (int i = 0; i < count; i++)
            {
                decimal total = Total(i);
                string payText = isPaid[i] ? "сплачено" : "не сплачено";
                string date = checkIns[i].ToString(DateFormat);
                Console.WriteLine($"{bookingIds[i],3} | {guests[i],-12} | {rooms[i],5} | " +
                                  $"{categories[i],-9} | {date,-10} | {nights[i],5} | " +
                                  $"{prices[i],8:F2} | {total,9:F2} | {payText}");
                all += total;
                if (isPaid[i])
                {
                    paid += total;
                }
            }
            Console.WriteLine(rule);
            Console.WriteLine($"Бронювань: {count}. Вартість: {all:F2} грн, " +
                              $"сплачено: {paid:F2} грн, до сплати: {all - paid:F2} грн.");

            ShowOccupancy();
        }

        // ---------- Завантаженість готелю по днях ----------
        static void ShowOccupancy()
        {
            // Межі періоду: найраніший заїзд і найпізніший виїзд
            DateTime first = checkIns[0];
            DateTime last = checkIns[0].AddDays(nights[0]);
            for (int i = 1; i < count; i++)
            {
                if (checkIns[i] < first)
                {
                    first = checkIns[i];
                }
                DateTime leave = checkIns[i].AddDays(nights[i]);
                if (leave > last)
                {
                    last = leave;
                }
            }

            Console.WriteLine("Завантаженість по днях (зайнятих номерів у ніч на дату):");
            int shown = 0;
            for (DateTime day = first; day < last; day = day.AddDays(1))
            {
                if (shown == 31)   // занадто довгий період не виводимо повністю
                {
                    Console.WriteLine("  ... (показано перші 31 день)");
                    break;
                }

                int occupied = 0;   // лічильник номерів, зайнятих у цю ніч
                for (int i = 0; i < count; i++)
                {
                    if (checkIns[i] <= day && day < checkIns[i].AddDays(nights[i]))
                    {
                        occupied++;
                    }
                }
                string bar = new string('#', occupied);   // наочна смужка завантаженості
                Console.WriteLine($"  {day.ToString(DateFormat)}  {bar,-6} {occupied}");
                shown++;
            }
        }

        // ---------- Дія 3: знайти бронювання за номером ----------
        static void FindBooking()
        {
            Console.Write("Номер броні: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Номер броні має бути цілим числом.");
                return;
            }

            int i = FindIndex(id);
            if (i == -1)
            {
                Console.WriteLine($"Бронь №{id} не знайдено.");
                return;
            }

            DateTime leave = checkIns[i].AddDays(nights[i]);
            Console.WriteLine($"Бронь №{bookingIds[i]} (комірка {i}):");
            Console.WriteLine($"  гість:      {guests[i]}");
            Console.WriteLine($"  кімната:    {rooms[i]}, {categories[i]}");
            Console.WriteLine($"  проживання: {checkIns[i].ToString(DateFormat)} - " +
                              $"{leave.ToString(DateFormat)}, ночей: {nights[i]}");
            Console.WriteLine($"  ціна:       {prices[i]:F2} грн за ніч, " +
                              $"разом {Total(i):F2} грн");
            Console.WriteLine($"  оплата:     {(isPaid[i] ? "сплачено" : "не сплачено")}");
        }

        // ---------- Дія 4: видалити бронювання (зсув уліво) ----------
        static void DeleteBooking()
        {
            Console.Write("Номер броні для видалення: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Номер броні має бути цілим числом.");
                return;
            }

            int index = FindIndex(id);
            if (index == -1)
            {
                Console.WriteLine($"Бронь №{id} не знайдено, нічого не видалено.");
                return;
            }

            string who = guests[index];
            int room = rooms[index];

            // Кожен наступний запис переїжджає на одну комірку вліво - у всіх восьми масивах
            for (int i = index + 1; i < count; i++)
            {
                bookingIds[i - 1] = bookingIds[i];
                guests[i - 1] = guests[i];
                rooms[i - 1] = rooms[i];
                categories[i - 1] = categories[i];
                checkIns[i - 1] = checkIns[i];
                nights[i - 1] = nights[i];
                prices[i - 1] = prices[i];
                isPaid[i - 1] = isPaid[i];
            }
            count--;

            // Очищуємо звільнену останню комірку
            bookingIds[count] = 0;
            guests[count] = "";
            rooms[count] = 0;
            categories[count] = "";
            checkIns[count] = default;
            nights[count] = 0;
            prices[count] = 0m;
            isPaid[count] = false;

            Console.WriteLine($"Бронь №{id} ({who}, кімната {room}) видалено. " +
                              $"Зайнято {count} з {Capacity}.");
        }
    }
}
