using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "OpenDoor", story: "Open [DoorBlocker] using [HasKey] or [HasTool] and set [DoorOpen]", category: "Action", id: "55f773fb474ac8f1c484edac33a1841d")]
public partial class OpenDoorAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> DoorBlocker;
    [SerializeReference] public BlackboardVariable<bool> HasKey;
    [SerializeReference] public BlackboardVariable<bool> HasTool;
    [SerializeReference] public BlackboardVariable<bool> DoorOpen;

    protected override Status OnStart()
    {
        if(DoorOpen.Value == true)
        {
            return Status.Success;
        }

        if(DoorBlocker.Value == null || (!HasKey.Value && !HasTool.Value))
        {
            return Status.Failure;
        }

        DoorBlocker.Value.SetActive(false);
        DoorOpen.Value = true;
        return Status.Success;
    }
}

