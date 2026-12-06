using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FindNearestSafePoint", story: "Find Nearest Safe Point in [SafePoints]", category: "Action", id: "59cead43586f64c3c0dc813b6e2603e5")]
public partial class FindNearestSafePointAction : Action
{
    [SerializeReference] public BlackboardVariable<List<GameObject>> SafePoints;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        if (SafePoints.Value == null || SafePoints.Value.Count == 0)
        {
            return Status.Failure;
        }

        GameObject nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject point in SafePoints.Value)
        {
            float d = Vector3.Distance(point.transform.position, Agent.Value.transform.position);
            if (d < minDistance)
            {
                minDistance = d;
                nearest = point;
            }
        }

        Target.Value = nearest;
        return Status.Success;
    }
}

