using System;
using System.Collections.Generic;
using System.Text;

namespace Lab8_Variant2_Iterator
{
    // ==========================================
    // 1. ЕЛЕМЕНТ ДЕРЕВА (Node)
    // ==========================================
    public class GeoNode
    {
        public string Name { get; set; }
        public List<GeoNode> Children { get; set; } = new List<GeoNode>();

        public GeoNode(string name)
        {
            Name = name;
        }

        public void AddChild(GeoNode child)
        {
            Children.Add(child);
        }
    }

    // ==========================================
    // 2. ІНТЕРФЕЙС ІТЕРАТОРА
    // ==========================================
    public interface IIterator
    {
        GeoNode Next();
        bool HasNext();
    }

    // ==========================================
    // 3. КОНКРЕТНИЙ ІТЕРАТОР (Обхід в ширину - BFS)
    // ==========================================
    public class BreadthFirstIterator : IIterator
    {
        private Queue<GeoNode> _queue = new Queue<GeoNode>();

        public BreadthFirstIterator(GeoNode root)
        {
            if (root != null)
            {
                _queue.Enqueue(root);
            }
        }

        public bool HasNext()
        {
            return _queue.Count > 0;
        }

        public GeoNode Next()
        {
            if (!HasNext()) return null;

            // Дістаємо поточний вузол з черги
            GeoNode current = _queue.Dequeue();

            // Додаємо всіх його нащадків у кінець черги (для обходу рівень за рівнем)
            foreach (var child in current.Children)
            {
                _queue.Enqueue(child);
            }

            return current;
        }
    }

    // ==========================================
    // 4. КЛІЄНТ ТА ПОБУДОВА ДЕРЕВА
    // ==========================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Лабораторна робота №8. Варіант 2 (Iterator - BFS)\n");

            // Побудова дерева (мінімум 10 вузлів)
            // Рівень 0: Країна
            GeoNode root = new GeoNode("Україна (Країна)");

            // Рівень 1: Області
            GeoNode lvivOblast = new GeoNode("Львівська область");
            GeoNode kyivOblast = new GeoNode("Київська область");
            root.AddChild(lvivOblast);
            root.AddChild(kyivOblast);

            // Рівень 2: Райони
            GeoNode lvivRaion = new GeoNode("Львівський район");
            GeoNode stryiRaion = new GeoNode("Стрийський район");
            lvivOblast.AddChild(lvivRaion);
            lvivOblast.AddChild(stryiRaion);

            GeoNode kyivCity = new GeoNode("м. Київ (Місто-регіон)");
            kyivOblast.AddChild(kyivCity);

            // Рівень 3: Населені пункти
            GeoNode lvivCity = new GeoNode("м. Львів");
            lvivRaion.AddChild(lvivCity);

            // Рівень 4: Вулиці
            lvivCity.AddChild(new GeoNode("вул. Степана Бандери"));
            lvivCity.AddChild(new GeoNode("вул. Івана Франка"));
            kyivCity.AddChild(new GeoNode("вул. Хрещатик"));
            kyivCity.AddChild(new GeoNode("вул. Володимирська"));

            // Всього вузлів: 1 (Україна) + 2 (області) + 3 (райони/місто) + 1 (місто) + 4 (вулиці) = 11 вузлів.

            Console.WriteLine("Розпочинаємо обхід дерева В ШИРИНУ (BFS):");
            Console.WriteLine("-------------------------------------------");

            IIterator iterator = new BreadthFirstIterator(root);

            int count = 1;
            while (iterator.HasNext())
            {
                GeoNode current = iterator.Next();
                Console.WriteLine($"{count}. {current.Name}");
                count++;
            }

            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("Обхід завершено.");
            Console.ReadKey();
        }
    }
}
