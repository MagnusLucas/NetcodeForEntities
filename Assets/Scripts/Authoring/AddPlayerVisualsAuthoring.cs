using Unity.Entities;
using UnityEngine;

public class AddPlayerVisualsAuthoring : MonoBehaviour {

    public class Baker : Baker<AddPlayerVisualsAuthoring> {
        public override void Bake(AddPlayerVisualsAuthoring authoring) {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new AddPlayerVisuals());
            
        }
    }

}

public struct AddPlayerVisuals : IComponentData, IEnableableComponent {

}