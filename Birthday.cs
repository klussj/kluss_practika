using System;

namespace Pozdravlyator
{
    public class Birthday
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateTime Date { get; set; }

        public override string ToString()
        {
            return $"{Id}. {Name} - {Date:dd.MM.yyyy}";
        }
    }
}
