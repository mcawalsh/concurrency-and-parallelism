# Lesson 1: Threads

Accompanying article: [Remembering Concurrency - Lesson 1: Processes and Threads](https://www.michaelwalsh.co.uk/posts/remembering-concurrency/)

## Overview

This lesson introduces the fundamental building blocks of concurrency: **processes** and **threads**. It demonstrates how the .NET runtime and the OS scheduler work together to run multiple threads concurrently across available CPU cores.

## Concepts Covered

- **Processes** — an isolated container holding program code, memory, file handles, and at least one thread; crashes are contained within the process boundary
- **Threads** — the unit of execution that runs on a CPU core; threads within a process share the heap but each has its own independent stack (~1MB by default in .NET)
- **CPU scheduling** — the OS rapidly context-switches threads across cores, incurring overhead that grows with thread count
- **Thread creation costs** — each thread allocates ~1MB of stack memory and takes microseconds to create at the OS level
- **Thread lifecycle** — `new Thread()` to create, `.Start()` to begin execution, `.Join()` to block until the thread finishes
- **Thread identifiers** — managed thread ID (CLR-assigned) vs OS thread ID; a thread can migrate between processor cores mid-execution
- **Processor affinity** — using P/Invoke (`GetCurrentProcessorNumber` from `kernel32.dll`) to observe which core a thread is currently running on

## How to Run

```bash
dotnet run
```

## Sample Output

Because the OS scheduler assigns threads to cores non-deterministically, the order and processor numbers will vary between runs.

```
Process ID : 12345
Process name : Lesson1.Threads
Main thread : 1
CPU cores : 12
Starting all threads...

Thread 1 starting - OS thread ID: 7 - Processor Number: 3
Thread 3 starting - OS thread ID: 9 - Processor Number: 0
Thread 2 starting - OS thread ID: 8 - Processor Number: 5
Thread 5 starting - OS thread ID: 11 - Processor Number: 7
Thread 4 starting - OS thread ID: 10 - Processor Number: 2
Thread 3 finishing - OS thread ID: 9 - Processor Number: 1
Thread 1 finishing - OS thread ID: 7 - Processor Number: 4
Thread 5 finishing - OS thread ID: 11 - Processor Number: 6
Thread 2 finishing - OS thread ID: 8 - Processor Number: 0
Thread 4 finishing - OS thread ID: 10 - Processor Number: 3
All threads finished.
```
