// Thread safety demo: what happens when several threads use the same object.
// Paste this into Program.cs of a new Console App and press Ctrl+F5.
// The wrong numbers change on every run. The right ones never do.

const int numberOfThreads = 4;
const int paymentsPerThread = 1_000_000;
const int numberOfPayments = 100_000;
const int numberOfRounds = 20;

Console.WriteLine("1. Counting sent payments. Right answer: 4,000,000");
CountPayments("   No lock      ", new UnprotectedCounter());
CountPayments("   No lock again", new UnprotectedCounter());
CountPayments("   With a lock  ", new LockedCounter());

Console.WriteLine();
Console.WriteLine("2. Four threads share 100,000 payments, 20 rounds. Right answer: 0 taken twice");
TakePayments("   No lock           ", () => new UnprotectedRun(numberOfPayments));
TakePayments("   Two separate locks", () => new TwoLocksRun(numberOfPayments));
TakePayments("   One lock          ", () => new PaymentRun(numberOfPayments));

Console.WriteLine();
Console.WriteLine("3. Reading the count and the total together. Right answer: 0 wrong pairs");
ReadReport("   Reading without the lock", useLock: false);
ReadReport("   Reading with the lock   ", useLock: true);

void CountPayments(string name, ISentCounter counter)
{
    RunOnAllThreads(() =>
    {
        for (int payment = 0; payment < paymentsPerThread; payment++)
        {
            counter.RecordSent();
        }
    });

    Console.WriteLine($"{name}: {counter.PaymentsSent:N0}");
}

void TakePayments(string name, Func<IPaymentRun> createPaymentRun)
{
    int takenMoreThanOnce = 0;

    for (int round = 0; round < numberOfRounds; round++)
    {
        IPaymentRun paymentRun = createPaymentRun();
        var timesTaken = new int[numberOfPayments];

        RunOnAllThreads(() =>
        {
            for (int paymentId = 0; paymentId < numberOfPayments; paymentId++)
            {
                if (paymentRun.TryTake(paymentId))
                {
                    Interlocked.Increment(ref timesTaken[paymentId]);
                }
            }
        });

        takenMoreThanOnce += timesTaken.Count(times => times > 1);
    }

    Console.WriteLine($"{name}: {takenMoreThanOnce:N0} taken twice or more");
}

void ReadReport(string name, bool useLock)
{
    var report = new SentReport();
    bool writerIsDone = false;
    int wrongPairs = 0;

    var writer = new Thread(() =>
    {
        for (int payment = 0; payment < 10_000_000; payment++)
        {
            report.RecordSent(500);
        }

        Volatile.Write(ref writerIsDone, true);
    });

    var reader = new Thread(() =>
    {
        while (!Volatile.Read(ref writerIsDone))
        {
            var (count, total) = useLock ? report.ReadWithLock() : report.ReadWithoutLock();

            if (total != count * 500)
            {
                wrongPairs++;
            }
        }
    });

    writer.Start();
    reader.Start();
    writer.Join();
    reader.Join();

    Console.WriteLine($"{name}: {wrongPairs:N0} wrong pairs");
}

// Starts the same work on every thread at the same moment and waits for all of them.
void RunOnAllThreads(Action work)
{
    using var startLine = new Barrier(numberOfThreads);
    var threads = new List<Thread>();

    for (int threadNumber = 0; threadNumber < numberOfThreads; threadNumber++)
    {
        var thread = new Thread(() =>
        {
            startLine.SignalAndWait();
            work();
        });

        threads.Add(thread);
        thread.Start();
    }

    foreach (var thread in threads)
    {
        thread.Join();
    }
}

// ---------- 1. Counting ----------

public interface ISentCounter
{
    int PaymentsSent { get; }
    void RecordSent();
}

public sealed class UnprotectedCounter : ISentCounter
{
    private int paymentsSent;

    public int PaymentsSent => paymentsSent;

    public void RecordSent()
    {
        paymentsSent++;   // read, add 1, write back: three steps
    }
}

public sealed class LockedCounter : ISentCounter
{
    private readonly object counterLock = new();
    private int paymentsSent;

    public int PaymentsSent
    {
        get
        {
            lock (counterLock)
            {
                return paymentsSent;
            }
        }
    }

    public void RecordSent()
    {
        lock (counterLock)
        {
            paymentsSent++;
        }
    }
}

// ---------- 2. Taking payments ----------

public enum PaymentStatus { Pending, Sending }

public interface IPaymentRun
{
    bool TryTake(int paymentId);
}

public sealed class UnprotectedRun : IPaymentRun
{
    private readonly PaymentStatus[] statusByPaymentId;

    public UnprotectedRun(int numberOfPayments)
    {
        statusByPaymentId = new PaymentStatus[numberOfPayments];   // all start as Pending
    }

    public bool TryTake(int paymentId)
    {
        if (statusByPaymentId[paymentId] != PaymentStatus.Pending)
        {
            return false;
        }

        statusByPaymentId[paymentId] = PaymentStatus.Sending;
        return true;
    }
}

public sealed class TwoLocksRun : IPaymentRun
{
    private readonly object runLock = new();
    private readonly PaymentStatus[] statusByPaymentId;

    public TwoLocksRun(int numberOfPayments)
    {
        statusByPaymentId = new PaymentStatus[numberOfPayments];
    }

    public bool TryTake(int paymentId)
    {
        if (!IsPending(paymentId))
        {
            return false;
        }

        // Nothing is locked here, so the other thread can get in.
        MarkAsSending(paymentId);
        return true;
    }

    private bool IsPending(int paymentId)
    {
        lock (runLock)
        {
            return statusByPaymentId[paymentId] == PaymentStatus.Pending;
        }
    }

    private void MarkAsSending(int paymentId)
    {
        lock (runLock)
        {
            statusByPaymentId[paymentId] = PaymentStatus.Sending;
        }
    }
}

public sealed class PaymentRun : IPaymentRun
{
    private readonly object runLock = new();
    private readonly PaymentStatus[] statusByPaymentId;

    public PaymentRun(int numberOfPayments)
    {
        statusByPaymentId = new PaymentStatus[numberOfPayments];
    }

    public bool TryTake(int paymentId)
    {
        lock (runLock)   // the check and the change are in the same lock
        {
            if (statusByPaymentId[paymentId] != PaymentStatus.Pending)
            {
                return false;
            }

            statusByPaymentId[paymentId] = PaymentStatus.Sending;
            return true;
        }
    }
}

// ---------- 3. Reading ----------

public sealed class SentReport
{
    private readonly object reportLock = new();
    private long paymentsSent;
    private long totalSent;

    public void RecordSent(long amount)
    {
        lock (reportLock)
        {
            paymentsSent++;
            totalSent += amount;
        }
    }

    public (long Count, long Total) ReadWithLock()
    {
        lock (reportLock)
        {
            return (paymentsSent, totalSent);
        }
    }

    public (long Count, long Total) ReadWithoutLock()
    {
        return (paymentsSent, totalSent);
    }
}