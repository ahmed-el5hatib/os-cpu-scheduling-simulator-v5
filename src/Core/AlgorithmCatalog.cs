using System.Collections.Generic;

namespace SchedulerSim.Core
{
    // The list of algorithms shown in the drop-down menu.
    //
    // v5 has FOUR algorithms: SJF (non-preemptive), Priority (non-preemptive),
    // Round Robin and Priority (preemptive). To make another version of
    // the app, just change this list. Nothing else needs to change.
    //
    // The other two algorithms (FCFS, SRTF) are kept in this folder as
    // ready-made classes, but are not part of v5.
    public static class AlgorithmCatalog
    {
        public static List<Scheduler> GetAlgorithms()
        {
            List<Scheduler> list = new List<Scheduler>();
            list.Add(new Sjf());
            list.Add(new PriorityNonPreemptive());
            list.Add(new RoundRobin());
            list.Add(new PriorityPreemptive());
            return list;
        }
    }
}
