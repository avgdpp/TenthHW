using HWLatypova.Students;
using HWLatypova.People;
using System.Diagnostics.Metrics;
namespace HomeWork
{
    class Program
    {
        public static void Main()
        {
            //задача 1
            List<Group> groups = new List<Group>();
            EventCounter event1 = new EventCounter(Events.game, 2);
            EventCounter event2 = new EventCounter(Events.game, 3);
            EventCounter event3 = new EventCounter(Events.theater, 1);
            EventCounter event4 = new EventCounter(Events.hakaton, 2);
            uint counter = 0;
            uint membersCount = 0;
            List<EventCounter> evets = new List<EventCounter> { event1, event2, event3, event4};
            foreach (EventCounter e in evets)
            {
                counter ++;
                foreach(Group group in groups)
                {
                    membersCount = 0;
                    foreach (Students student in group.group)
                    {
                        if (student.Counter < 3 && counter > 3 && membersCount < e.Membercount && e.Members.IndexOf(student) == -1)
                        {
                            e.Members.Add(student);
                            membersCount ++;
                        }
                    }
                    group.group.Sort((e1, e2) => (e1.Counter >= 3 ? e1.Counter * 1.4 * new Random().Next(3, 5): e1.Counter * new Random().Next(3, 5)).CompareTo((e2.Counter >= 3 ? e2.Counter * 1.4 * new Random().Next(3, 5) : e2.Counter * new Random().Next(3, 5))));
                    foreach (Students student in group.group)
                    {
                        if (membersCount < e.Membercount && e.Members.IndexOf(student) == -1)
                        {
                            e.Members.Add(student);
                            membersCount++;
                        }
                    }
                }
            }
            //задача 2
            List<string> events = new List<string> { "сериалы", "скидки на вб", "сломался ноготь", "открылась новая разливайка", "дед выпил пиво один", "месси не забил гол", "макан выпустил новый тречок" };
            People person1 = new People("анна", new List<string> { "сериалы", "скидки на вб", "сломался ноготь" });
            People person2 = new People("максимка", new List<string> { "открылась новая разливайка", "дед позвал на шашлыки", "скидки на вб" });
            People person3 = new People("глеб", new List<string> { "месси не забил гол", "макан выпустил новый тречок" });
            person1.OnEvent += (person, category) => Console.WriteLine($"{person.Name}: звонит подружкам и рассказывает {category}");
            person2.OnEvent += (person, category) => Console.WriteLine($"{person.Name}: собирается пить пиво за {category}");
            person3.OnEvent += (person, category) => Console.WriteLine($"{person.Name}: жалуется маме, что {category}");
            foreach(var e in events)
            {
                Console.WriteLine($"cобытие {e}");
                person1.Cheker(e);
                person2.Cheker(e);
                person3.Cheker(e);
            }
        }
    }
}