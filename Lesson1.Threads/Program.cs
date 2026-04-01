using System.Diagnostics;
using System.Runtime.InteropServices;

Console.WriteLine($"Process ID : {Environment.ProcessId}");
Console.WriteLine($"Process name : {Process.GetCurrentProcess().ProcessName}");
Console.WriteLine($"Main thread : {Thread.CurrentThread.ManagedThreadId}");
Console.WriteLine($"CPU cores : {Environment.ProcessorCount}");

[DllImport("kernel32.dll")]
static extern int GetCurrentProcessorNumber();

var threads = new List<Thread>();

for (int i = 0; i < 5; i++)
{
    var threadNumber = i + 1;
    var thread = new Thread(() =>
    {
       var id = Thread.CurrentThread.ManagedThreadId;
       Console.WriteLine($"Thread {threadNumber} starting - OS thread ID: {id} - Processor Number: {GetCurrentProcessorNumber()}");
       Thread.Sleep(Random.Shared.Next(500, 2000));
       Console.WriteLine($"Thread {threadNumber} finishing - OS thread ID: {id} - Processor Number: {GetCurrentProcessorNumber()}"); 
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