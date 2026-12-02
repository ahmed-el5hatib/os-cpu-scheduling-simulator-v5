using System.Collections.Generic;
using SchedulerSim.Core;
using Xunit;

// Tests with small examples whose answers were worked out by hand.
// v5 tests the four algorithms of this version: SJF, Priority (non-preemptive),
// Round Robin and Priority (preemptive).
public class SchedulerTests
{
    // Builds a list from (pid, arrival, burst, priority) tuples.
    static List<Process> Make(params (string, int, int, int)[] items)
    {
        var list = new List<Process>();
        foreach (var t in items) list.Add(new Process(t.Item1, t.Item2, t.Item3, t.Item4));
        return list;
    }

    // Gantt as text, e.g. "P1:0-5 P2:5-8"
    static string G(ScheduleResult r)
    {
        var parts = new List<string>();
        foreach (var s in r.Gantt) parts.Add(s.Pid + ":" + s.Start + "-" + s.End);
        return string.Join(" ", parts);
    }

    static Process Get(ScheduleResult r, string pid) { return r.Processes.Find(p => p.Pid == pid)!; }

    // ---------------- SJF (non-preemptive) ----------------

    [Fact]
    public void Sjf_Classic()
    {
        // AT: P1 0, P2 2, P3 4, P4 5   BT: 7, 4, 1, 4   (textbook example)
        var r = new Sjf().Run(Make(("P1", 0, 7, 0), ("P2", 2, 4, 0), ("P3", 4, 1, 0), ("P4", 5, 4, 0)), 0);
        Assert.Equal("P1:0-7 P3:7-8 P2:8-12 P4:12-16", G(r));
        Assert.Equal(0, Get(r, "P1").Waiting);
        Assert.Equal(6, Get(r, "P2").Waiting);
        Assert.Equal(3, Get(r, "P3").Waiting);
        Assert.Equal(7, Get(r, "P4").Waiting);
        Assert.Equal(4, r.AverageWaiting);
    }

    [Fact]
    public void Sjf_TieGoesToEarlierArrival()
    {
        // P2 and P3 have the same burst; P3 arrived earlier, so it runs first.
        var r = new Sjf().Run(Make(("P1", 0, 5, 0), ("P2", 2, 3, 0), ("P3", 1, 3, 0)), 0);
        Assert.Equal("P1:0-5 P3:5-8 P2:8-11", G(r));
    }

    [Fact]
    public void Sjf_IdleGap()
    {
        // P1 runs 0-2, CPU idle 2-5, P2 runs 5-8. Utilization = 5/8
        var r = new Sjf().Run(Make(("P1", 0, 2, 0), ("P2", 5, 3, 0)), 0);
        Assert.Equal("P1:0-2 Idle:2-5 P2:5-8", G(r));
        Assert.Equal(62.5, r.CpuUtilization);
    }

    // ---------------- Priority (non-preemptive) ----------------

    [Fact]
    public void PriorityNonPreemptive_Classic()
    {
        // All arrive at 0. Lower number = higher priority.
        var r = new PriorityNonPreemptive().Run(
            Make(("P1", 0, 10, 3), ("P2", 0, 1, 1), ("P3", 0, 2, 4), ("P4", 0, 1, 5), ("P5", 0, 5, 2)), 0);
        Assert.Equal("P2:0-1 P5:1-6 P1:6-16 P3:16-18 P4:18-19", G(r));
        Assert.Equal(8.2, r.AverageWaiting);
        Assert.Equal(12, r.AverageTurnaround);
    }

    [Fact]
    public void PriorityNonPreemptive_DoesNotInterruptRunningProcess()
    {
        // P2 has better priority but arrives while P1 is running: P1 must finish first.
        var r = new PriorityNonPreemptive().Run(Make(("P1", 0, 5, 3), ("P2", 1, 2, 1)), 0);
        Assert.Equal("P1:0-5 P2:5-7", G(r));
    }

    [Fact]
    public void PriorityNonPreemptive_TieGoesToEarlierArrival()
    {
        // P2 and P3 have the same priority; P2 arrived earlier.
        var r = new PriorityNonPreemptive().Run(Make(("P1", 0, 2, 1), ("P3", 2, 3, 2), ("P2", 1, 3, 2)), 0);
        Assert.Equal("P1:0-2 P2:2-5 P3:5-8", G(r));
    }

    // ---------------- Priority (preemptive) ----------------

    [Fact]
    public void PriorityPreemptive_Classic()
    {
        // P1(0,7,prio 3) P2(2,4,1) P3(4,1,4) P4(5,4,2)
        // P1 0-2; P2 (prio 1) preempts 2-6; P4 (prio 2) 6-10; P1 10-15; P3 15-16
        var r = new PriorityPreemptive().Run(Make(("P1", 0, 7, 3), ("P2", 2, 4, 1), ("P3", 4, 1, 4), ("P4", 5, 4, 2)), 0);
        Assert.Equal("P1:0-2 P2:2-6 P4:6-10 P1:10-15 P3:15-16", G(r));
        Assert.Equal(15, Get(r, "P1").Completion);
        Assert.Equal(6, Get(r, "P2").Completion);
        Assert.Equal(16, Get(r, "P3").Completion);
        Assert.Equal(10, Get(r, "P4").Completion);
        Assert.Equal(9, r.AverageTurnaround);   // (15+4+12+5)/4
        Assert.Equal(5, r.AverageWaiting);      // (8+0+11+1)/4
    }

    [Fact]
    public void PriorityPreemptive_HigherPriorityArrivalInterrupts()
    {
        // P1 (prio 3) is interrupted at time 1 by P2 (prio 1), then continues.
        var r = new PriorityPreemptive().Run(Make(("P1", 0, 4, 3), ("P2", 1, 2, 1)), 0);
        Assert.Equal("P1:0-1 P2:1-3 P1:3-6", G(r));
        Assert.Equal(2, Get(r, "P1").Waiting);
    }

    [Fact]
    public void PriorityPreemptive_EqualPriority_DoesNotPreempt()
    {
        var r = new PriorityPreemptive().Run(Make(("P1", 0, 4, 2), ("P2", 1, 2, 2)), 0);
        Assert.Equal("P1:0-4 P2:4-6", G(r));
    }

    [Fact]
    public void PriorityPreemptive_EqualPriorityWaiting_EarlierArrivalFirst()
    {
        // P1 (prio 1) runs 0-3. P2 and P3 (both prio 2) wait; P2 arrived first.
        var r = new PriorityPreemptive().Run(Make(("P1", 0, 3, 1), ("P3", 2, 1, 2), ("P2", 1, 1, 2)), 0);
        Assert.Equal("P1:0-3 P2:3-4 P3:4-5", G(r));
    }

    [Fact]
    public void PriorityPreemptive_LowerPriorityArrivalDoesNotInterrupt_AndIdleAtStart()
    {
        var r = new PriorityPreemptive().Run(Make(("P1", 2, 3, 1), ("P2", 3, 1, 5)), 0);
        Assert.Equal("Idle:0-2 P1:2-5 P2:5-6", G(r));
    }

    // ---------------- Round Robin ----------------

    [Fact]
    public void RoundRobin_Classic()
    {
        // P1 BT24, P2 BT3, P3 BT3, quantum 4 (textbook example)
        var r = new RoundRobin().Run(Make(("P1", 0, 24, 0), ("P2", 0, 3, 0), ("P3", 0, 3, 0)), 4);
        Assert.Equal("P1:0-4 P2:4-7 P3:7-10 P1:10-30", G(r));
        Assert.Equal(6, Get(r, "P1").Waiting);
        Assert.Equal(4, Get(r, "P2").Waiting);
        Assert.Equal(7, Get(r, "P3").Waiting);
        Assert.Equal(17.0 / 3, r.AverageWaiting, 6);
    }

    [Fact]
    public void RoundRobin_ArrivalsEnterQueueBeforePreemptedProcess()
    {
        // P1 AT0 BT5, P2 AT1 BT3, P3 AT2 BT1, quantum 2
        // 0-2 P1 | 2-4 P2 | 4-5 P3 | 5-7 P1 | 7-8 P2 | 8-9 P1
        var r = new RoundRobin().Run(Make(("P1", 0, 5, 0), ("P2", 1, 3, 0), ("P3", 2, 1, 0)), 2);
        Assert.Equal("P1:0-2 P2:2-4 P3:4-5 P1:5-7 P2:7-8 P1:8-9", G(r));
        Assert.Equal(9, Get(r, "P1").Completion);
        Assert.Equal(8, Get(r, "P2").Completion);
        Assert.Equal(5, Get(r, "P3").Completion);
    }

    [Fact]
    public void RoundRobin_IdleAtStart_And_MergesSameProcessSlices()
    {
        // Only one process, quantum 2, BT 5: slices merge into one block. Starts at 3 -> idle 0-3.
        var r = new RoundRobin().Run(Make(("P1", 3, 5, 0)), 2);
        Assert.Equal("Idle:0-3 P1:3-8", G(r));
    }

    // ---------------- General ----------------

    [Fact]
    public void Input_IsNotModified()
    {
        var input = Make(("P1", 0, 3, 0));
        new Sjf().Run(input, 0);
        Assert.Equal(0, input[0].Completion);
    }

    [Fact]
    public void Catalog_HasFourAlgorithms_SjfPriorityRrPriorityPreemptive()
    {
        var names = AlgorithmCatalog.GetAlgorithms().ConvertAll(a => a.Name);
        Assert.Equal(4, names.Count);
        Assert.Contains(names, n => n.Contains("Round Robin"));
    }
}
