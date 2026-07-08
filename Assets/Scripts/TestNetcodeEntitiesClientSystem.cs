using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
partial struct TestNetcodeEntitiesClientSystem : ISystem {

    [BurstCompile]
    public void OnCreate(ref SystemState state) {

    }

    //[BurstCompile]
    public void OnUpdate(ref SystemState state) {

        if (GameInput.Instance && GameInput.Instance.GetMovementVectorNormalised().y > 0) {
            Entity entity = state.EntityManager.CreateEntity();
            state.EntityManager.AddComponentData(entity, new SimpleRpc { value = 1 });
            state.EntityManager.AddComponentData(entity, new SendRpcCommandRequest());
            Debug.Log("Sending rpc!");
        }
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state) {

    }
}
