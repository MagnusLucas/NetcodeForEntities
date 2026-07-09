using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;

[UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
partial struct NetcodePlayerMovementSystem : ISystem {

    [BurstCompile]
    public void OnUpdate(ref SystemState state) {
        foreach((
            RefRO < NetcodePlayerInput> netcodePlayerInput,
            RefRW<LocalTransform> localTransform,
            RefRO<MoveSpeed> moveSpeed)
            in SystemAPI.Query<RefRO<NetcodePlayerInput>, RefRW<LocalTransform>, RefRO<MoveSpeed>>().WithAll<Simulate>()) {

            float3 moveDirection = new float3(netcodePlayerInput.ValueRO.inputVector.x, 0, netcodePlayerInput.ValueRO.inputVector.y);

            localTransform.ValueRW = localTransform.ValueRO.Translate(moveDirection * SystemAPI.Time.DeltaTime * moveSpeed.ValueRO.value);
        }
    }

}
