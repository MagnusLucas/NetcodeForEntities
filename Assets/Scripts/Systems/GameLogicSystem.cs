using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
partial struct GameLogicSystem : ISystem {

    //I could rework this to use position of game object set in editor, but this is simpler
    private const float Y_COORDINATE_RESPAWN_CUTOFF = -1;

    private const float SPAWN_HEIGHT = 2;
    private const float MAX_SPAWN_DISTANCE = 5;

    [BurstCompile]
    private float3 RandomSpawnPosition() {

        //I could rework this to use size of ground and spawn over it, but this is simpler
        float x = UnityEngine.Random.Range(-MAX_SPAWN_DISTANCE, MAX_SPAWN_DISTANCE);
        float z = UnityEngine.Random.Range(-MAX_SPAWN_DISTANCE, MAX_SPAWN_DISTANCE);
        return new float3(x, SPAWN_HEIGHT, z);
    }

    private DynamicBuffer<EntityFall> GetScoreBuffer(ref SystemState state) {
        foreach ((_, Entity scoreEntity) in SystemAPI.Query<RefRW<Score>>().WithEntityAccess()) {

            return state.EntityManager.GetBuffer<EntityFall>(scoreEntity);
        }

        throw new System.Exception("No score entity fall buffer");
    }

    private void PrintScore(ref SystemState state) {
        string result = "";
        DynamicBuffer<EntityFall> dynamicBuffer = GetScoreBuffer(ref state);

        foreach ((_, Entity entity) in SystemAPI.Query<Player>().WithEntityAccess()){

            result += entity + ": ";
            int entityScore = 0;

            foreach(EntityFall fallenEntity in dynamicBuffer) {
                if (entity != fallenEntity.entity) {
                    entityScore++;
                }
            }
            result += entityScore + ", ";
        }

        Debug.Log(result);
    }


    //[BurstCompile]
    public void OnUpdate(ref SystemState state) {
        EntityCommandBuffer entityCommandBuffer = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach ((RefRW<LocalTransform> localTransform,
            Entity entity) 
            in SystemAPI.Query<RefRW<LocalTransform>>().WithAll<Player>().WithEntityAccess()){

            if (localTransform.ValueRO.Position.y < Y_COORDINATE_RESPAWN_CUTOFF) {
                entityCommandBuffer.SetComponent(entity, LocalTransform.FromPosition(RandomSpawnPosition()));

                foreach ((_,
                    Entity scoreEntity)
                    in SystemAPI.Query<RefRW<Score>>().WithEntityAccess()) {

                    DynamicBuffer<EntityFall> dynamicBuffer = state.EntityManager.GetBuffer<EntityFall>(scoreEntity);
                    dynamicBuffer.Add(new EntityFall { entity = entity});
                }

                PrintScore(ref state);
            }

        }

        entityCommandBuffer.Playback(state.EntityManager);
    }

}
