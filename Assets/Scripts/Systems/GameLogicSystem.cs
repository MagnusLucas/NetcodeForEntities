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


    private void PrintScore(ref SystemState state) {
        string result = "";
        DynamicBuffer<EntityFall> entityFallBuffer = SystemAPI.GetSingletonBuffer<EntityFall>();

        foreach ((_, Entity entity) in SystemAPI.Query<Player>().WithAll<Blue>().WithEntityAccess()){

            result += entity + "(blue): ";

            // The score of each player is how many times other players have fallen off the map.
            // entityFallBuffer stores entity falls, so if the fallen entity is not this entity - this entity should get a point
            int entityScore = 0;

            foreach(EntityFall entityFall in entityFallBuffer) {
                if (entity != entityFall.entity) {
                    entityScore++;
                }
            }

            result += entityScore + ", ";
        }

        foreach ((_, Entity entity) in SystemAPI.Query<Player>().WithAll<Red>().WithEntityAccess()) {

            result += entity + "(red): ";

            // The score of each player is how many times other players have fallen off the map.
            // entityFallBuffer stores entity falls, so if the fallen entity is not this entity - this entity should get a point
            int entityScore = 0;

            foreach (EntityFall entityFall in entityFallBuffer) {
                if (entity != entityFall.entity) {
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

                DynamicBuffer<EntityFall> entityFallBuffer = SystemAPI.GetSingletonBuffer<EntityFall>();
                entityFallBuffer.Add(new EntityFall { entity = entity});


                PrintScore(ref state);
            }

        }

        entityCommandBuffer.Playback(state.EntityManager);
    }

}
