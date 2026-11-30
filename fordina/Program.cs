using fordina.events;
using fordina.student;

namespace fordina
{
    public class Program
    {
        const string filepath = "..\\..\\..\\Students.txt";
        const string eventpath = "EventArray.txt";
        const int minStudent = 3;

        public static void Task2()
        {
            Console.WriteLine("У каждого есть хобби. Написать программу для слежения за интересующим вас\r\n" +
                "событием (выход сериала, концерт и т.д.)\r\nСоздать не менее трех человек с разными увлечениями." +
                " Пользователь вводит (можно из\r\nзаранее определенного списка) событие. Если событие совпало с увлечением\r\n" +
                "кого-либо, вывести его реакцию на событие.");

            List<string> eventsList = new List<string>
            {
                "Выход нового сезона сериала",
                "Рок-концерт",
                "Финал чемпионата по киберспорту",
                "Выставка современного искусства"
            };

            EventsTracker tracker = new EventsTracker();

            Person person1 = new Person("Алексей", "Выход нового сезона сериала", "Ура! Покупаю попкорн и иду смотреть!");
            Person person2 = new Person("Мария", "Рок-концерт", "Отлично! Я уже давно купила билеты в фан-зону!");
            Person person3 = new Person("Дмитрий", "Финал чемпионата по киберспорту", "Буду болеть за любимую команду до самого утра!");
            Person person4 = new Person("Елена", "Рок-концерт", "Зову друзей, будет крутой вечер!");

            tracker.Event += person1.ReactToEvent;
            tracker.Event += person2.ReactToEvent;
            tracker.Event += person3.ReactToEvent;
            tracker.Event += person4.ReactToEvent;

            Console.WriteLine("Доступные события:");
            for (int i = 0; i < eventsList.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {eventsList[i]}");
            }

            Console.Write("\nВведите номер события: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= eventsList.Count)
            {
                string selectedEvent = eventsList[choice - 1];
                tracker.TriggerEvent(selectedEvent);
            }
            else
            {
                Console.WriteLine("Ошибка: введите корректный номер из списка.");
            }
        }

        public static void Task1()
        {
            List<Student> students = new List<Student>();
            List<Student> participants = new List<Student>();

            using(var s = new StreamReader(filepath))
            {
                string? line;

                while ((line = s.ReadLine()) != null)
                {
                    string[] student = line.Split(";Группа-");
                    if (student.Length != 2) continue;

                    bool isNumberGroup = int.TryParse(student[1], out int numberGroup);
                    if (isNumberGroup)
                    {
                        students.Add(new Student(student[0], numberGroup));
                    }
                }
            }

            foreach (Student student in students)
            {
                Console.WriteLine($"{student.Name}, {student.NumberGroup}");
            }

            var events = AddEvent();

            if (!events.Item1) return;

            Console.WriteLine("Есть ли желающие участвовать в мероприятии? (да/нет)");
            string? answer = Console.ReadLine();

            if (answer != null && answer.ToLower().Trim() == "да")
            {
                bool isBreak = true;
                while (isBreak)
                {
                    Student studentPart;

                    Console.WriteLine("Введите ФИО и группу через запятую:");

                    string? student = Console.ReadLine();

                    if (!string.IsNullOrEmpty(student))
                    {
                        string[] student1 = student.Split(',');

                        if (student1.Length == 2)
                        {
                            string name = student1[0];
                            bool isNumber = int.TryParse(student1[1].Trim(), out int number);
                            
                            if (isNumber)
                            {
                                studentPart = new Student(name, number);
                            }
                            else
                            {
                                Console.WriteLine("студент введен неправильно, желаете попробовать еще раз:");
                                string? isExit = Console.ReadLine();

                                if (isExit != null && isExit.Trim().ToLower() == "нет")
                                {
                                    isBreak = false;
                                    continue;
                                }
                                else
                                {
                                    continue;
                                }
                            }
                            if (students.Contains(studentPart))
                            {
                                participants.Add(studentPart);
                                students.Remove(studentPart);

                                Console.WriteLine("студент успешно добавлен, желаете добавить еще одного:");
                                string? isExit = Console.ReadLine();

                                if (isExit != null && isExit.Trim().ToLower() == "нет")
                                {
                                    isBreak = false;
                                }
                                else
                                {
                                    continue;
                                }
                            }
                            else
                            {
                                Console.WriteLine("данного студента нет в списке, желаете попробовать еще раз:");
                                string? isExit = Console.ReadLine();

                                if (isExit != null && isExit.Trim().ToLower() == "нет")
                                {
                                    isBreak = false;
                                }
                                else
                                {
                                    continue;
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("студент введен неправильно, желаете попробовать еще раз:");
                            string? isExit = Console.ReadLine();

                            if (isExit != null && isExit.Trim().ToLower() == "нет")
                            { 
                                isBreak = false;
                            }
                            else
                            {
                                continue;
                            }
                        }

                    }
                    else
                    {
                        Console.WriteLine("студент введен неправильно, желаете попробовать еще раз:");
                        string? isExit = Console.ReadLine();

                        if (isExit != null && isExit.Trim().ToLower() == "нет")
                        {
                            isBreak = false;
                        }
                        else
                        {
                            continue;
                        }
                    }
                }

            }
           
            students.Sort(Student.SortByMissedStreak);
            var groups = Student.GetGroups(participants);

            while (true)
            {
                groups = Student.GetGroups(participants);
                bool isOff = false;

                if (groups.Count >= 1)
                {
                    foreach (var group in groups)
                    {
                        if (group.Value < events.Item2)
                        {
                            int index = students.FindIndex(s => s.NumberGroup == group.Key);

                            if (index != -1)
                            {
                                participants.Add(students[index]);
                                students.RemoveAt(index);
                                isOff = true;
                            }
                        }
                    }
                    if (!isOff)
                    {
                        break;
                    }
                }
                else
                {
                    participants.Add(students[0]);
                    students.Remove(students[0]);
                }
            }

            using (var writer = new StreamWriter(eventpath, true))
            {
                writer.WriteLine("Список участников:");
                foreach (var student in participants)
                {
                    writer.WriteLine(student);
                }
                if (groups.Count >= 2)
                {
                    Random random = new Random();

                    int indexWinner = random.Next(participants.Count);

                    Student winner = participants[indexWinner];
                    writer.WriteLine($"Победитель розыгрыша - {winner.Name}");
                }
            }
            
            
        }

        public static (bool, int?) AddEvent()
        {
            DateTime dateTime;

            Console.WriteLine("Какое мероприятие желаете создать?");
            string? type = Console.ReadLine();
            if (type == null) return (false, null);

            Console.WriteLine("Введите дату в формате \"год.месяц.день\":");
            string? date = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(date))
            {
                string[] strdate = date.Split('.');
                if (strdate.Length != 3) return (false, null);
                bool isYear = int.TryParse(strdate[0], out int year);
                bool isMonth = int.TryParse(strdate[1], out int month);
                bool isDay = int.TryParse(strdate[2], out int day);

                if (isYear && isMonth && isDay)
                {
                    dateTime = new DateTime(year, month, day);
                }
                else return (false, null);
            }
            else return (false, null);
            Console.WriteLine("Какое количество людей из одной группы?");
            bool isCount = int.TryParse(Console.ReadLine(),out int count);

            if (!isCount) return (false, null);

            Console.WriteLine("Будет ли розыгрыш на мероприятии?");
            string? Raffle = Console.ReadLine();
            bool isRaffle = false;
            if (Raffle != null && Raffle.ToLower().Trim() == "да")
            {
                isRaffle = true;
            }

            int min  = 0;
            
            if (isRaffle)
            {
                Console.WriteLine("При каком наименьшем количестве групп его проводить?");
                bool isMin = int.TryParse(Console.ReadLine(), out min);

                if (!isMin || min == 0) return (false, null);
            }

            using (var writer =  new StreamWriter(eventpath))
            {
                writer.WriteLine($"Мероприятие \"{type}\" на {dateTime}. От каждой группы минимум по {count} человека. " +
                    $"Провести розыгрыш при наличие как минимум {min} групп.");
            }

            return (true, count);
        }

        public static void Main(string[] args)
        {
            Task2();

            Task1();
        }
    }
}