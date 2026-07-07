using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.Scripting;

public partial struct MovingCubeSystem : ISystem {

    [RequiredMember]
    void OnCreate(ref SystemState state) {
        state.RequireForUpdate<MoveSpeed>();
    }

    [BurstCompile]
    void OnUpdate(ref SystemState state) {
        foreach((RefRW < LocalTransform >  localTransform, RefRO <MoveSpeed> moveSpeed)
            in SystemAPI.Query<RefRW<LocalTransform>, RefRO<MoveSpeed>>()) {
            localTransform.ValueRW = localTransform.ValueRO.Translate(new float3(moveSpeed.ValueRO.value * SystemAPI.Time.DeltaTime, 0, 0));
        }
    }
}
