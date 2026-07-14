using Unity.Entities;
using UnityEngine;

public class ColourAuthoring : MonoBehaviour
{
    public enum Colour {
        RED,
        BLUE,
    }

    public Colour colour;


    public class Baker : Baker<ColourAuthoring> {
        public override void Bake(ColourAuthoring authoring) {
            Entity entity = GetEntity(authoring, TransformUsageFlags.Dynamic);
            switch (authoring.colour) {
                case Colour.RED:
                    AddComponent(entity, new Red());
                    break;
                case Colour.BLUE:
                    AddComponent(entity, new Blue());
                    break;
            }
        }
    }

}


public struct Red : IComponentData { }
public struct Blue : IComponentData { }