using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
partial struct PlayerVisualsSystem : ISystem {

    [BurstCompile]
    public void OnCreate(ref SystemState state) {
        state.RequireForUpdate<EntitiesReferences>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state) {

        EntityCommandBuffer entityCommandBuffer = new EntityCommandBuffer(Allocator.Temp);
        EntitiesReferences entitiesReferences = SystemAPI.GetSingleton<EntitiesReferences>();

        foreach ((_, Entity playerEntity) in SystemAPI.Query<AddPlayerVisuals>().WithAll<GhostOwnerIsLocal>().WithEntityAccess()) {

            entityCommandBuffer.SetComponentEnabled<AddPlayerVisuals>(playerEntity, false);

            Entity visualsEntity = entityCommandBuffer.Instantiate(entitiesReferences.bluePlayerVisualEntity);

            entityCommandBuffer.AddComponent<Parent>(visualsEntity, new Parent { Value = playerEntity});

            entityCommandBuffer.SetComponent(visualsEntity, LocalTransform.FromPosition(new float3(0, 0.5f, 0)));

        }

        foreach ((_, Entity playerEntity) in SystemAPI.Query<AddPlayerVisuals>().WithNone<GhostOwnerIsLocal>().WithEntityAccess()) {
            entityCommandBuffer.SetComponentEnabled<AddPlayerVisuals>(playerEntity, false);

            Entity visualsEntity = entityCommandBuffer.Instantiate(entitiesReferences.redPlayerVisualEntity);

            entityCommandBuffer.AddComponent<Parent>(visualsEntity, new Parent { Value = playerEntity });

            entityCommandBuffer.SetComponent(visualsEntity, LocalTransform.FromPosition(new float3(0, 0.5f, 0)));

        }

        entityCommandBuffer.Playback(state.EntityManager);
    }

}
