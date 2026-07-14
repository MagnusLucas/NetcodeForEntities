using System.Linq;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
partial struct GoInGameServerSystem : ISystem {

    private EntityQuery redPlayerQuery;
    private EntityQuery bluePlayerQuery;

    [BurstCompile]
    public void OnCreate(ref SystemState state) {
        state.RequireForUpdate<EntitiesReferences>();
        state.RequireForUpdate<NetworkId>();
        redPlayerQuery = new EntityQueryBuilder(Allocator.Temp).WithAll<Player, Red>().Build(ref state);
        bluePlayerQuery = new EntityQueryBuilder(Allocator.Temp).WithAll<Player, Blue>().Build(ref state);
    }

    private Entity ColouredPlayerPrefab(ref SystemState state) {
        EntitiesReferences entitiesReferences = SystemAPI.GetSingleton<EntitiesReferences>();

        int redCount = redPlayerQuery.CalculateEntityCount();
        int blueCount = bluePlayerQuery.CalculateEntityCount();


        return redCount > blueCount ? entitiesReferences.bluePlayerPrefabEntity : entitiesReferences.redPlayerPrefabEntity;
    }

    //[BurstCompile]
    public void OnUpdate(ref SystemState state) {
        EntityCommandBuffer entityCommandBuffer = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach ((
            RefRO <ReceiveRpcCommandRequest> receiveRpcCommandRequest,
            Entity entity) 
            in SystemAPI.Query<RefRO<ReceiveRpcCommandRequest>>().WithAll<GoInGameRequestRpc>().WithEntityAccess()) {
            Debug.Log("Client connected to server!");

            entityCommandBuffer.AddComponent(receiveRpcCommandRequest.ValueRO.SourceConnection, new NetworkStreamInGame());

            Entity playerEntity = entityCommandBuffer.Instantiate(ColouredPlayerPrefab(ref state));

            entityCommandBuffer.SetComponent(playerEntity, LocalTransform.FromPosition(new float3(UnityEngine.Random.Range(-5, 5), 0, 0)));

            NetworkId networkId = SystemAPI.GetComponent<NetworkId>(receiveRpcCommandRequest.ValueRO.SourceConnection);

            entityCommandBuffer.AddComponent(playerEntity, new GhostOwner { NetworkId = networkId.Value });

            entityCommandBuffer.AppendToBuffer(receiveRpcCommandRequest.ValueRO.SourceConnection, new LinkedEntityGroup {
                Value = playerEntity
            });

            entityCommandBuffer.DestroyEntity(entity);
        }

        entityCommandBuffer.Playback(state.EntityManager);
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state) {

    }
}
