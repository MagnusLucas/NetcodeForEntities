using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;

partial struct PlayerVisualsSystem : ISystem {

    [BurstCompile]
    public void OnUpdate(ref SystemState state) {

        EntityCommandBuffer entityCommandBuffer = new EntityCommandBuffer(Allocator.Temp);
        EntitiesReferences entitiesReferences = SystemAPI.GetSingleton<EntitiesReferences>();

        foreach ((RefRW<PlayerVisuals> playerVisuals, Entity playerEntity) in SystemAPI.Query<RefRW<PlayerVisuals>>().WithAll<Player, GhostOwnerIsLocal>().WithEntityAccess()) {

            entityCommandBuffer.SetComponentEnabled<PlayerVisuals>(playerEntity, false);

            Entity visualsEntity = entityCommandBuffer.Instantiate(entitiesReferences.bluePlayerVisualEntity);

            entityCommandBuffer.AddComponent<Parent>(visualsEntity, new Parent { Value = playerEntity});

            entityCommandBuffer.SetComponent(visualsEntity, LocalTransform.FromPosition(new float3(0, 0.5f, 0)));

        }

        foreach ((RefRW<PlayerVisuals> playerVisuals, Entity playerEntity) in SystemAPI.Query<RefRW<PlayerVisuals>>().WithAll<Player>().WithNone<GhostOwnerIsLocal>().WithEntityAccess()) {
            entityCommandBuffer.SetComponentEnabled<PlayerVisuals>(playerEntity, false);

            Entity visualsEntity = entityCommandBuffer.Instantiate(entitiesReferences.redPlayerVisualEntity);

            entityCommandBuffer.AddComponent<Parent>(visualsEntity, new Parent { Value = playerEntity });

            entityCommandBuffer.SetComponent(visualsEntity, LocalTransform.FromPosition(new float3(0, 0.5f, 0)));

        }

        entityCommandBuffer.Playback(state.EntityManager);
    }

}
