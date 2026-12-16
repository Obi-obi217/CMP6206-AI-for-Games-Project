using UnityEngine;
using System.Collections.Generic;

public class GoapPlanner: MonoBehaviour
{
    private class PlanNode
    {
        public PlanNode parent;
        public float runningCost;
        public Dictionary<string, bool> state;
        public GoapAction action;

        public PlanNode(PlanNode parent, float runningCost, Dictionary<string, bool> state, GoapAction action)
        {
            this.parent = parent;
            this.runningCost = runningCost;
            this.state = state;
            this.action = action;
        }
    }

    public Queue<GoapAction> Plan(
        Dictionary<string, bool> currentState,
        List<GoapAction> actions,
        Dictionary<string, bool> goal)
    {
        PlanNode bestGoalNode = null;
        var root = new PlanNode(null, 0f, new Dictionary<string, bool>(currentState), null);

        Expand(root, actions, goal, ref bestGoalNode);

        if (bestGoalNode == null) return null;

        // Walk backwards from the winning node to build the ordered plan
        var orderedActions = new List<GoapAction>();
        PlanNode step = bestGoalNode;
        while (step != null && step.action != null)
        {
            orderedActions.Insert(0, step.action);
            step = step.parent;
        }

        return new Queue<GoapAction>(orderedActions);
    }

    private void Expand(
        PlanNode current,
        List<GoapAction> usableActions,
        Dictionary<string, bool> goal,
        ref PlanNode bestGoalNode)
    {
        foreach (GoapAction action in usableActions)
        {
            if (!Matches(current.state, action.preconditions)) continue;

            // Create a copy of state with this action's effects applied
            var nextState = new Dictionary<string, bool>(current.state);
            foreach (var effect in action.effects)
                nextState[effect.Key] = effect.Value;

            float nextCost = current.runningCost + action.cost;
            var nextNode = new PlanNode(current, nextCost, nextState, action);

            if (Matches(nextState, goal))
            {
                if (bestGoalNode == null || nextNode.runningCost < bestGoalNode.runningCost)
                    bestGoalNode = nextNode;
            }
            else
            {
                var remaining = new List<GoapAction>(usableActions);
                remaining.Remove(action);
                Expand(nextNode, remaining, goal, ref bestGoalNode);
            }
        }
    }

    private bool Matches(Dictionary<string, bool> state, Dictionary<string, bool> requirements)
    {
        foreach (var req in requirements)
        {
            state.TryGetValue(req.Key, out bool value);
            if (value != req.Value) return false;
        }
        return true;
    }
}