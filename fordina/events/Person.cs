namespace fordina.events
{
    public class Person
    {
        public string Name { get; }
        public string HobbyEvent {  get; }
        public string Reaction {  get; }

        public Person(string name, string hobbyEvent, string reaction) 
        {
            Name = name;
            HobbyEvent = hobbyEvent;
            Reaction = reaction;
        }

        public void ReactToEvent(string Event)
        {
            string Hobby = HobbyEvent.ToLower();
            string events = Event.ToLower();
            if (string.Equals(Hobby, events))
            {
                Console.WriteLine($"{Name}: {Reaction}");
            }
        }
    }
}
