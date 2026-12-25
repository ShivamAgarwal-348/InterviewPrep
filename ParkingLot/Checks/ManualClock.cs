// A clock the checks can move by hand, so nobody has to wait two hours.
public sealed class ManualClock : TimeProvider
{
    private DateTimeOffset now = new(2026, 12, 25, 10, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => now;

    public void MoveForward(TimeSpan duration) => now += duration;
}
