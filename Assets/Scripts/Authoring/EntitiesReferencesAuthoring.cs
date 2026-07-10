using Unity.Entities;
using UnityEngine;

public class EntitiesReferencesAuthoring : MonoBehaviour {

    public GameObject playerPrefabGameObject;

    public MeshRenderer redPlayerVisualPrefab;
    public MeshRenderer bluePlayerVisualPrefab;

    public class Baker : Baker<EntitiesReferencesAuthoring> {
        public override void Bake(EntitiesReferencesAuthoring authoring) {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new EntitiesReferences {
                playerPrefabEntity = GetEntity(authoring.playerPrefabGameObject, TransformUsageFlags.Dynamic),
                redPlayerVisualEntity = GetEntity(authoring.redPlayerVisualPrefab, TransformUsageFlags.Dynamic),
                bluePlayerVisualEntity = GetEntity(authoring.bluePlayerVisualPrefab, TransformUsageFlags.Dynamic),
            });
        }
    }

}

public struct EntitiesReferences : IComponentData {

    public Entity playerPrefabEntity;

    public Entity redPlayerVisualEntity;
    public Entity bluePlayerVisualEntity;
}