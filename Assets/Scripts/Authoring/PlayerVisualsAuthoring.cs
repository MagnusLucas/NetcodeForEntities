using Unity.Entities;
using UnityEngine;

public class PlayerVisualsAuthoring : MonoBehaviour {

    public class Baker : Baker<PlayerVisualsAuthoring> {
        public override void Bake(PlayerVisualsAuthoring authoring) {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new PlayerVisuals());
            
        }
    }

}

public struct PlayerVisuals : IComponentData, IEnableableComponent {

}