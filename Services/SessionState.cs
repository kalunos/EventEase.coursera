namespace EventEase.Services;

public class SessionState
{
    private readonly Dictionary<string, int> _attendanceByEvent = new(StringComparer.OrdinalIgnoreCase);

    public int RegisteredCount { get; private set; }
    public string? LastRegisteredName { get; private set; }
    public string? LastRegisteredEvent { get; private set; }

    public IReadOnlyDictionary<string, int> AttendanceByEvent => _attendanceByEvent;

    public void Register(string fullName, string eventName)
    {
        var normalizedName = string.IsNullOrWhiteSpace(fullName) ? "Guest" : fullName.Trim();
        var normalizedEvent = string.IsNullOrWhiteSpace(eventName) ? "General" : eventName.Trim();

        RegisteredCount++;
        LastRegisteredName = normalizedName;
        LastRegisteredEvent = normalizedEvent;

        if (_attendanceByEvent.ContainsKey(normalizedEvent))
        {
            _attendanceByEvent[normalizedEvent]++;
        }
        else
        {
            _attendanceByEvent[normalizedEvent] = 1;
        }
    }
}
