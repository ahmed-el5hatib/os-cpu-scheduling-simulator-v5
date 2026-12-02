# Forest Lab - CPU Scheduling Simulator v5

A small Windows desktop application (C#, WinForms) that simulates CPU scheduling algorithms.
You choose an algorithm, enter the processes, and the program shows the **Gantt chart**, the
**Completion / Turnaround / Waiting time** of every process, the **averages**, and the **CPU utilization**.

This is a **fifth, separate project** next to [v1](https://github.com/ahmed-el5hatib/os-cpu-scheduling-simulator),
[v2](https://github.com/ahmed-el5hatib/os-cpu-scheduling-simulator-v2) and
[v3](https://github.com/ahmed-el5hatib/os-cpu-scheduling-simulator-v3):
it implements a different set of four algorithms and has a dark green **"Forest" theme**
(deep pine-green background, darker panels, bright emerald accents). The code is written to be **simple and easy to read**:
plain C#, one small class per algorithm, comments on every step.

## Algorithms in this version

| Algorithm | Notes |
|---|---|
| SJF (Non-Preemptive) | The shortest burst among the arrived processes runs to the end |
| Priority (Non-Preemptive) | **Smaller number = higher priority** (1 is the highest). Once a process starts, it runs to the end |
| Round Robin | Every process gets the CPU for at most one **time quantum**, then goes to the back of the queue. The quantum box appears only for Round Robin |
| Priority (Preemptive) | **Smaller number = higher priority**. A new arrival with a higher priority preempts the running process |

Tie rules: for the non-preemptive algorithms, an equal key goes to the earlier arrival, then to the one listed
first in the table. For Priority (preemptive): equal priority -> the running process keeps the CPU
(no preemption); otherwise the earlier arrival goes first; otherwise the one listed first in the table.
For Round Robin: processes that arrive during a time slice enter the queue before the process that was just preempted.

## Download and run (no installation)

1. Go to the **Releases** page of this repository.
2. Download `CpuSchedulerSimulatorV5.exe` and double click it (Windows 10/11, 64-bit).
   It already contains everything it needs, you do not have to install .NET.

> Windows SmartScreen may warn about an unknown publisher because the file is not code-signed.
> Click "More info" then "Run anyway".

## How to use

1. **Select** the algorithm from the drop-down list.
2. **Enter the processes** in the table: PID, Arrival Time (AT), Burst Time (BT) and Priority
   (the Priority column appears only for Priority scheduling; the Time Quantum box only for Round Robin).
   Use *Add Process*, *Remove Selected* or *Load Example*.
3. Press **Run Simulation**. You get the Gantt chart, CT / TAT / WT for each process,
   the average TAT and WT, and the CPU utilization.

## Formulas

- Turnaround Time (TAT) = Completion Time (CT) - Arrival Time (AT)
- Waiting Time (WT) = TAT - Burst Time (BT)
- Average TAT / WT = sum / number of processes
- CPU Utilization = busy time / total time x 100, where total time runs from the first arrival to the last completion.
  Gaps where no process has arrived yet appear as dark green-grey **Idle** blocks in the Gantt chart.

## Project structure

```
src/Core/   The scheduling logic. No user interface code here.
  Process.cs                  One process (input + results)
  ScheduleResult.cs           Gantt slices, averages, CPU utilization
  Scheduler.cs                Base class of every algorithm
  NonPreemptiveScheduler.cs   The shared loop of SJF and Priority (non-preemptive)
  Sjf.cs  PriorityNonPreemptive.cs
  PreemptiveScheduler.cs      The shared one-time-unit-at-a-time loop (Priority preemptive)
  PriorityPreemptive.cs
  RoundRobin.cs               Round Robin (queue + time quantum)
  Fcfs.cs  Srtf.cs            Not part of v5, kept as ready-made classes
  AlgorithmCatalog.cs         The list of algorithms shown in the app
src/App/    The WinForms window
  MainForm.cs                 Controls and events
  GanttPanel.cs               Draws the Gantt chart
  Theme.cs                    All colors and fonts of the Forest theme
tests/      Unit tests (xUnit) with hand-calculated examples (16 tests)
```

Start reading from `Sjf.cs`, then `PriorityNonPreemptive.cs`, `RoundRobin.cs`, and last `PreemptiveScheduler.cs` with `PriorityPreemptive.cs`.

## Adding an algorithm

1. Create a new class that inherits from `Scheduler` in `src/Core` (inherit from `NonPreemptiveScheduler`
   and only write `IsBetter()`, or from `PreemptiveScheduler` and only write `Key()`).
2. Fill in `Name`, `NeedsPriority`, `NeedsQuantum` and `Run()`.
3. Add one line `list.Add(new YourAlgorithm());` in `AlgorithmCatalog.cs`.

## Changing the theme

Everything about the look is in `src/App/Theme.cs` (colors, fonts) plus the Gantt palette in `GanttPanel.cs`.

## Build from source

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download) and Windows.

```
dotnet run --project src/App                 # run the app
dotnet test                                  # run the unit tests
dotnet publish src/App -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:EnableCompressionInSingleFile=true -o publish
```
