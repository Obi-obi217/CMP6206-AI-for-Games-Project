using UnityEngine;
using System.Collections.Generic;

public class GoapAction: MonoBehaviour
{
    public string actionName;
    public float cost = 1f;
    public float moveSpeed = 4f;
    public float noiseRange = 1f;

    // Must match current world state for this action to be usable
    public Dictionary<string, bool> preconditions = new Dictionary<string, bool>();

    // Simulated changes to world state if this action runs
    public Dictionary<string, bool> effects = new Dictionary<string, bool>();

    public GoapAction(string name, float cost, float moveSpeed, float noiseRange)
    {
        actionName = name;
        this.cost = cost;
        this.moveSpeed = moveSpeed;
        this.noiseRange = noiseRange;
    }

    public GoapAction WithPrecondition(string key, bool value)
    {
        preconditions[key] = value;
        return this;
    }

    public GoapAction WithEffect(string key, bool value)
    {
        effects[key] = value;
        return this;
    }
}