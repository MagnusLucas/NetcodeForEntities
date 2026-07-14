using Unity.Entities;
using UnityEngine;

public class EntitiesReferencesAuthoring : MonoBehaviour {

    public GameObject redPlayerPrefabGameObject;
    public GameObject bluePlayerPrefabGameObject;

    public class Baker : Baker<EntitiesReferencesAuthoring> {
        public override void Bake(EntitiesReferencesAuthoring authoring) {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new EntitiesReferences {
                redPlayerPrefabEntity = GetEntity(authoring.redPlayerPrefabGameObject, TransformUsageFlags.Dynamic),
                bluePlayerPrefabEntity = GetEntity(authoring.bluePlayerPrefabGameObject, TransformUsageFlags.Dynamic),
            });
        }
    }

}

public struct EntitiesReferences : IComponentData {
    public Entity redPlayerPrefabEntity;
    public Entity bluePlayerPrefabEntity;
}