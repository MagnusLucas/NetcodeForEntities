using Unity.Entities;
using UnityEngine;

public class EntitiesReferencesAuthoring : MonoBehaviour {

    public GameObject playerBluePrefabGameObjects;
    public GameObject playerRedPrefabGameObjects;


    public class Baker : Baker<EntitiesReferencesAuthoring> {
        public override void Bake(EntitiesReferencesAuthoring authoring) {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new EntitiesReferences {
                playerBluePrefabEntity = GetEntity(authoring.playerBluePrefabGameObjects, TransformUsageFlags.Dynamic),
                playerRedPrefabEntity = GetEntity(authoring.playerRedPrefabGameObjects, TransformUsageFlags.Dynamic),
            });
        }
    }

}

public struct EntitiesReferences : IComponentData {

    public Entity playerBluePrefabEntity;
    public Entity playerRedPrefabEntity;

}