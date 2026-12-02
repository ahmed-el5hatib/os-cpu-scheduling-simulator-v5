namespace SchedulerSim.Core
{
    // Priority Scheduling (non-preemptive): the smallest priority NUMBER runs first
    // (1 = highest priority).
    public class PriorityNonPreemptive : NonPreemptiveScheduler
    {
        public override string Name { get { return "Priority (Non-Preemptive)"; } }
        public override bool NeedsPriority { get { return true; } }

        protected override bool IsBetter(Process a, Process b)
        {
            if (a.Priority != b.Priority) return a.Priority < b.Priority;
            return a.Arrival < b.Arrival;   // tie: earlier arrival first
        }
    }
}
