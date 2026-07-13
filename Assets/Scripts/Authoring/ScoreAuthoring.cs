using Unity.Entities;
using UnityEngine;

public class ScoreAuthoring : MonoBehaviour {

    public class Baker : Baker<ScoreAuthoring> {
        public override void Bake(ScoreAuthoring authoring) {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new Score());

            AddBuffer<EntityFall>(entity);

        }
    }

}

public struct Score : IComponentData {
}


public struct EntityFall : IBufferElementData {
    public Entity entity;
}