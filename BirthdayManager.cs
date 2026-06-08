using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Pozdravlyator
{
    public class BirthdayManager
    {
        private List<Birthday> _birthdays = new();
        private const string DataFile = "birthdays.json";
        private int _nextId = 1;

        public BirthdayManager()
        {
            LoadFromFile();
        }

        // Добавление
        public void Add(string name, DateTime date)
        {
            var birthday = new Birthday { Id = _nextId++, Name = name, Date = date };
            _birthdays.Add(birthday);
            SaveToFile();
        }

        // Удаление по Id
        public bool Delete(int id)
        {
            var item = _birthdays.FirstOrDefault(b => b.Id == id);
            if (item == null) return false;
            _birthdays.Remove(item);
            SaveToFile();
            return true;
        }

        // Редактирование
        public bool Edit(int id, string newName, DateTime newDate)
        {
            var item = _birthdays.FirstOrDefault(b => b.Id == id);
            if (item == null) return false;
            item.Name = newName;
            item.Date = newDate;
            SaveToFile();
            return true;
        }

        // Получить все записи (сортировка по дате)
        public List<Birthday> GetAll(bool sortByDate = true)
        {
            if (sortByDate)
                return _birthdays.OrderBy(b => b.Date).ToList();
            return _birthdays.OrderBy(b => b.Name).ToList();
        }

        // Получить ближайшие ДР (в пределах следующих days дней)
        public List<Birthday> GetUpcoming(int days = 7)
        {
            var today = DateTime.Today;
            return _birthdays
                .Select(b => new { b, NextDate = GetNextBirthday(b.Date, today) })
                .Where(x => x.NextDate >= today && x.NextDate <= today.AddDays(days))
                .OrderBy(x => x.NextDate)
                .Select(x => x.b)
                .ToList();
        }

        // Вспомогательный метод: вычисляет, когда будет следующий ДР (учитывая год)
        private DateTime GetNextBirthday(DateTime birthDate, DateTime today)
        {
            var next = new DateTime(today.Year, birthDate.Month, birthDate.Day);
            if (next < today)
                next = next.AddYears(1);
            return next;
        }

        // Сохранение в JSON
        private void SaveToFile()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(new { NextId = _nextId, Birthdays = _birthdays }, options);
            File.WriteAllText(DataFile, json);
        }

        // Загрузка из JSON
        private void LoadFromFile()
        {
            if (!File.Exists(DataFile)) return;
            string json = File.ReadAllText(DataFile);
            var data = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
            if (data != null && data.ContainsKey("NextId"))
            {
                _nextId = JsonSerializer.Deserialize<int>(data["NextId"].ToString()!);
                var birthdaysJson = data["Birthdays"].ToString();
                _birthdays = JsonSerializer.Deserialize<List<Birthday>>(birthdaysJson!) ?? new List<Birthday>();
            }
        }
    }
}