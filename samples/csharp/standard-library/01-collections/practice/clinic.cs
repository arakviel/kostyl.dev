// Рівень 2. Черга до лікаря: спочатку невідкладні, далі за порядком приходу
Clinic clinic = new();

clinic.Arrive("Іван", Urgency.Planned);
clinic.Arrive("Марія", Urgency.Urgent);
clinic.Arrive("Петро", Urgency.Planned);
clinic.Next();
clinic.Arrive("Ольга", Urgency.Critical);
clinic.Arrive("Юрій", Urgency.Urgent);

while (clinic.Next())
{
}

enum Urgency { Critical, Urgent, Planned }

class Clinic
{
    private readonly PriorityQueue<string, (Urgency Urgency, int Number)> _queue = new();
    private int _number;

    public void Arrive(string name, Urgency urgency) => _queue.Enqueue(name, (urgency, ++_number));

    public bool Next()
    {
        if (!_queue.TryDequeue(out string? name, out var priority))
        {
            return false;
        }

        Console.WriteLine($"{name} (талон {priority.Number}, {priority.Urgency})");
        return true;
    }
}
