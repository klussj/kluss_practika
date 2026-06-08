using System;
using System.Linq;

namespace Pozdravlyator
{
    public class Menu
    {
        private BirthdayManager _manager;

        public Menu(BirthdayManager manager)
        {
            _manager = manager;
        }

        public void Run()
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                ShowUpcoming(); // сразу показываем ближайшие при запуске или после каждого действия

                Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
                Console.WriteLine("1. Показать весь список");
                Console.WriteLine("2. Добавить запись");
                Console.WriteLine("3. Удалить запись");
                Console.WriteLine("4. Редактировать запись");
                Console.WriteLine("5. Сохранить (автосохранение всегда активно)");
                Console.WriteLine("0. Выход");
                Console.Write("Ваш выбор: ");
                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1": ShowAll(); break;
                    case "2": AddBirthday(); break;
                    case "3": DeleteBirthday(); break;
                    case "4": EditBirthday(); break;
                    case "5": Console.WriteLine("Данные уже сохранены автоматически."); PressAnyKey(); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Неверный ввод."); PressAnyKey(); break;
                }
            }
        }

        private void ShowUpcoming()
        {
            Console.WriteLine("=== БЛИЖАЙШИЕ ДНИ РОЖДЕНИЯ (7 дней) ===\n");
            var upcoming = _manager.GetUpcoming(7);
            if (upcoming.Count == 0)
                Console.WriteLine("Нет ближайших дней рождения.");
            else
                foreach (var b in upcoming)
                    Console.WriteLine(b);
        }

        private void ShowAll()
        {
            Console.Clear();
            Console.WriteLine("=== ВЕСЬ СПИСОК ДНЕЙ РОЖДЕНИЯ ===\n");
            Console.WriteLine("Сортировать по: 1 - дате, 2 - имени");
            string? sort = Console.ReadLine();
            bool sortByDate = sort != "2";
            var all = _manager.GetAll(sortByDate);
            if (all.Count == 0)
                Console.WriteLine("Список пуст.");
            else
                foreach (var b in all)
                    Console.WriteLine(b);
            PressAnyKey();
        }

        private void AddBirthday()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ НОВОЙ ЗАПИСИ ===");
            Console.Write("Имя: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Имя не может быть пустым.");
                PressAnyKey();
                return;
            }
            Console.Write("Дата рождения (дд.мм.гггг): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
                Console.WriteLine("Неверный формат даты.");
                PressAnyKey();
                return;
            }
            _manager.Add(name, date);
            Console.WriteLine("Запись добавлена.");
            PressAnyKey();
        }

        private void DeleteBirthday()
        {
            Console.Clear();
            Console.WriteLine("=== УДАЛЕНИЕ ЗАПИСИ ===");
            Console.Write("Введите ID записи для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID.");
                PressAnyKey();
                return;
            }
            if (_manager.Delete(id))
                Console.WriteLine("Запись удалена.");
            else
                Console.WriteLine("Запись с таким ID не найдена.");
            PressAnyKey();
        }

        private void EditBirthday()
        {
            Console.Clear();
            Console.WriteLine("=== РЕДАКТИРОВАНИЕ ЗАПИСИ ===");
            Console.Write("Введите ID записи: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID.");
                PressAnyKey();
                return;
            }
            var all = _manager.GetAll();
            var target = all.FirstOrDefault(b => b.Id == id);
            if (target == null)
            {
                Console.WriteLine("Запись не найдена.");
                PressAnyKey();
                return;
            }
            Console.WriteLine($"Текущие данные: {target}");
            Console.Write("Новое имя (оставьте пустым, чтобы не менять): ");
            string? newName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newName)) newName = target.Name;
            Console.Write("Новая дата (дд.мм.гггг, оставьте пустым, чтобы не менять): ");
            string? dateStr = Console.ReadLine();
            DateTime newDate = target.Date;
            if (!string.IsNullOrWhiteSpace(dateStr) && DateTime.TryParse(dateStr, out DateTime parsed))
                newDate = parsed;
            if (_manager.Edit(id, newName, newDate))
                Console.WriteLine("Запись обновлена.");
            else
                Console.WriteLine("Ошибка обновления.");
            PressAnyKey();
        }

        private void PressAnyKey()
        {
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}