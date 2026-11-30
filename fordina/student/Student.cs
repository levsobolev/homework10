namespace fordina.student
{
    public class Student
    {
        public string Name { get; }
        public int NumberGroup { get; }
        public int MissedStreak { get; }

        public Student(string name, int numberGroup)
        {
            Name = name;
            NumberGroup = numberGroup;
        }

        public static Dictionary<int, int> GetGroups(List<Student> students)
        {
            Dictionary<int, int> groups = new Dictionary<int, int>();

            foreach (Student student in students)
            {
                if (!groups.ContainsKey(student.NumberGroup))
                {
                    groups.Add(student.NumberGroup, 1);
                }
                else
                {
                    groups[student.NumberGroup]++;
                }
            }
            return groups;
        }

        public static int SortByMissedStreak(Student student1, Student student2)
        {
            if (student1 == null || student2 == null) return 0;
            if (student1.MissedStreak > student2.MissedStreak) return -1;
            if (student1.MissedStreak == student2.MissedStreak) return 0;
            return 1;
        }

        public override string ToString()
        {
            return $"{Name}, группа - {NumberGroup}";
        }
        public override bool Equals(object? obj)
        {
            if (obj is Student other)
            {
                return this.Name == other.Name && this.NumberGroup == other.NumberGroup;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, NumberGroup);
        }

    }
}
