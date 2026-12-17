#If NET
using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.AIIntegration.Agents.Workflows;

namespace DevExpress.AI.Demos {
    public enum WorkflowStepKind { Agent, Code, Human }

    public enum WorkflowStepState { Upcoming, Running, Input, Paused, Done, Failed, Skipped }

    public enum WorkflowLineKind { Ok, Warning, Error }

    public sealed class WorkflowStepLine {
        public WorkflowStepLine(string text, WorkflowLineKind kind) {
            Text = text;
            Kind = kind;
        }
        public string Text { get; }
        public WorkflowLineKind Kind { get; }
    }

    public sealed class WorkflowSubStep {
        public WorkflowSubStep(string name, string text, bool isDone) {
            Name = name;
            Text = text;
            IsDone = isDone;
        }
        public string Name { get; }
        public string Text { get; }
        public bool IsDone { get; }
    }

    // A workflow does not know how to show itself: its executors are an implementation detail.
    // A presentation lists the steps the user sees and the executors of each step.
    // The chat shows the steps the run took, in order: when the workflow loops back, a step appears again.
    public sealed class WorkflowPresentation {
        readonly List<WorkflowStepDefinition> definitions = new List<WorkflowStepDefinition>();

        // describe: sets the texts of the step.
        // isFailed: the step finished without an error but stopped the process, for example a failed check.
        // isSkipped: the run passes this step by, for example an approval that is not needed.
        // isLoopBack: the step runs only when the workflow loops back, so it is not shown in advance.
        public WorkflowPresentation Step(string title, WorkflowStepKind kind, string[] executorIds, Action<WorkflowDisplayStep> describe,
            Func<WorkflowDisplayStep, bool> isFailed = null, Func<WorkflowDisplayStep, bool> isSkipped = null, bool isLoopBack = false) {
            definitions.Add(new WorkflowStepDefinition(definitions.Count, title, kind, executorIds, describe, isFailed, isSkipped, isLoopBack));
            return this;
        }

        public IReadOnlyList<WorkflowDisplayStep> GetSteps(WorkflowRun run) {
            var steps = new List<WorkflowDisplayStep>();
            // The number of the executor's run: the N-th run of an executor returned the N-th output of this executor.
            var runNumbers = new Dictionary<string, int>();
            foreach(WorkflowSuperStepExecutor executor in run.Steps.SelectMany(step => step.Executors)) {
                runNumbers.TryGetValue(executor.Id, out int number);
                runNumbers[executor.Id] = number + 1;
                WorkflowStepDefinition definition = definitions.FirstOrDefault(item => item.ExecutorIds.Contains(executor.Id));
                if(definition == null)
                    continue;
                // Consecutive executors of one step form the step. When the workflow comes back to a step, the step starts again.
                if(steps.Count == 0 || steps[steps.Count - 1].Definition != definition)
                    steps.Add(new WorkflowDisplayStep(definition, run));
                steps[steps.Count - 1].AddExecutor(executor, number);
            }
            for(int i = 0; i < steps.Count; i++)
                steps[i].Complete(i == steps.Count - 1);
            AddStepsNotReached(steps, run);
            return steps;
        }

        // A step the run has not reached is shown as skipped when the run passes it by,
        // and as upcoming while the run goes on and has not yet passed its place.
        void AddStepsNotReached(List<WorkflowDisplayStep> steps, WorkflowRun run) {
            bool isActive = run.Status == WorkflowStatus.Running || run.Status == WorkflowStatus.WaitingForInput;
            int reached = steps.Where(step => !step.Definition.IsLoopBack).Select(step => step.Definition.Index).DefaultIfEmpty(-1).Max();
            foreach(WorkflowStepDefinition definition in definitions) {
                if(definition.IsLoopBack || steps.Any(step => step.Definition == definition))
                    continue;
                var step = new WorkflowDisplayStep(definition, run);
                if(definition.IsSkipped(step))
                    step.Complete(WorkflowStepState.Skipped);
                else if(isActive && definition.Index > reached)
                    step.Complete(WorkflowStepState.Upcoming);
                else
                    continue;
                int position = steps.FindIndex(item => item.Definition.Index > definition.Index);
                steps.Insert(position >= 0 ? position : steps.Count, step);
            }
        }

        public static string GetPendingPortId(WorkflowRun run) =>
            run.Steps.SelectMany(step => step.Executors).LastOrDefault(executor => executor.Requests.Any(request => request.IsPending))?.Id;

        // The output of the N-th run of an executor. The outputs are stored with the chat history, unlike executor results.
        internal static T GetOutput<T>(WorkflowRun run, string executorId, int number) where T : class =>
            run.Outputs.Where(output => output.ExecutorId == executorId && output.Data != null).ElementAtOrDefault(number)?.Data.As<T>();

        internal static T GetLatestOutput<T>(WorkflowRun run, string executorId) where T : class =>
            run.Outputs.LastOrDefault(output => output.ExecutorId == executorId && output.Data != null)?.Data.As<T>();
    }

    // A step as the user sees it: a run of one step definition.
    public sealed class WorkflowDisplayStep {
        readonly WorkflowRun run;
        readonly List<WorkflowSuperStepExecutor> executors = new List<WorkflowSuperStepExecutor>();
        readonly Dictionary<string, int> runNumbers = new Dictionary<string, int>();

        internal WorkflowDisplayStep(WorkflowStepDefinition definition, WorkflowRun run) {
            Definition = definition;
            this.run = run;
            Title = definition.Title;
            Kind = definition.Kind;
        }

        internal WorkflowStepDefinition Definition { get; }

        public string Title { get; }
        public WorkflowRun Run => run;
        public WorkflowStepKind Kind { get; set; }
        public WorkflowStepState State { get; set; }
        public string Badge { get; set; }
        public string Text { get; set; }
        public List<WorkflowStepLine> Lines { get; } = new List<WorkflowStepLine>();
        public List<WorkflowSubStep> SubSteps { get; } = new List<WorkflowSubStep>();

        // The request the step waits for: the chat shows a card for it under the step.
        public WorkflowRequest PendingRequest => executors.SelectMany(executor => executor.Requests).LastOrDefault(request => request.IsPending);

        public IEnumerable<WorkflowRequest> AnsweredRequests => executors.SelectMany(executor => executor.Requests).Where(request => !request.IsPending);

        public bool HasExecutor(string executorId) => runNumbers.ContainsKey(executorId);

        // What the executor returned in this step, or null when it has not finished yet.
        public T GetResult<T>(string executorId) where T : class =>
            runNumbers.TryGetValue(executorId, out int number) ? WorkflowPresentation.GetOutput<T>(run, executorId, number) : null;

        // What the executor returned the last time, in any step of the run.
        public T GetLatestResult<T>(string executorId) where T : class => WorkflowPresentation.GetLatestOutput<T>(run, executorId);

        internal void AddExecutor(WorkflowSuperStepExecutor executor, int number) {
            executors.Add(executor);
            runNumbers[executor.Id] = number;
        }

        // The step is running while one of its executors runs, and also between its executors while the run goes on.
        internal void Complete(bool isLast) {
            if(executors.Any(executor => executor.Status == WorkflowStatus.Failed) || isLast && run.Status == WorkflowStatus.Failed)
                State = WorkflowStepState.Failed;
            else if(PendingRequest != null)
                State = WorkflowStepState.Input;
            else if(executors.Any(executor => executor.Status == WorkflowStatus.Running || executor.Status == WorkflowStatus.Pending) || isLast && run.Status == WorkflowStatus.Running)
                State = WorkflowStepState.Running;
            else
                State = Definition.IsFailed(this) ? WorkflowStepState.Failed : WorkflowStepState.Done;
            Describe();
        }

        internal void Complete(WorkflowStepState state) {
            State = state;
            Describe();
        }

        void Describe() {
            Definition.Describe(this);
            if(Badge == null)
                Badge = GetDefaultBadge(State);
        }

        static string GetDefaultBadge(WorkflowStepState state) {
            switch(state) {
                case WorkflowStepState.Input:
                    return "Your input";
                case WorkflowStepState.Paused:
                    return "Waiting";
                case WorkflowStepState.Failed:
                    return "Failed";
                case WorkflowStepState.Skipped:
                    return "Skipped";
                default:
                    return null;
            }
        }
    }

    sealed class WorkflowStepDefinition {
        readonly Action<WorkflowDisplayStep> describe;
        readonly Func<WorkflowDisplayStep, bool> isFailed;
        readonly Func<WorkflowDisplayStep, bool> isSkipped;

        public WorkflowStepDefinition(int index, string title, WorkflowStepKind kind, string[] executorIds, Action<WorkflowDisplayStep> describe,
            Func<WorkflowDisplayStep, bool> isFailed, Func<WorkflowDisplayStep, bool> isSkipped, bool isLoopBack) {
            Index = index;
            Title = title;
            Kind = kind;
            ExecutorIds = executorIds;
            IsLoopBack = isLoopBack;
            this.describe = describe;
            this.isFailed = isFailed;
            this.isSkipped = isSkipped;
        }

        public int Index { get; }
        public string Title { get; }
        public WorkflowStepKind Kind { get; }
        public string[] ExecutorIds { get; }
        public bool IsLoopBack { get; }

        public void Describe(WorkflowDisplayStep step) => describe(step);
        public bool IsFailed(WorkflowDisplayStep step) => isFailed != null && isFailed(step);
        public bool IsSkipped(WorkflowDisplayStep step) => isSkipped != null && isSkipped(step);
    }
}
#End If
