using System.Diagnostics;

Console.WriteLine($"Process ID : {Environment.ProcessId}");
Console.WriteLine($"Process name : {Process.GetCurrentProcess().ProcessName}");
Console.WriteLine($"Main thread : {Thread.CurrentThread.ManagedThreadId}");
Console.WriteLine($"CPU cores : {Environment.ProcessorCount}");

var threads = new List<Thread>();

for (int i = 0; i < 5; i++)
{
    var threadNumber = i + 1;
    var thread = new Thread(() =>
    {
       var id = Thread.CurrentThread.ManagedThreadId;
       Console.WriteLine($"Thread {threadNumber} starting - OS thread ID: {id}");
       Thread.Sleep(Random.Shared.Next(500, 2000));
       Console.WriteLine($"Thread {threadNumber} finishing - OS thread ID: {id}"); 
    });

    threads.Add(thread);
}

Console.WriteLine("Starting all threads...");
Console.WriteLine();

foreach (var thread in threads)
{
    thread.Start();
}

foreach(var thread in threads)
{
    thread.Join(); // wait for each to finish
}

Console.WriteLine("All threads finished.");