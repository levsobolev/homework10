namespace fordina.events
{
    public class EventsTracker
    {
        public event Action<string> Event;

        public void TriggerEvent(string eventName)
        {
            Console.WriteLine($"Произощло событие: {eventName}");
            Event?.Invoke(eventName);
        }
    }
}
