using Unity.Entities;
using UnityEngine;

public class PlayerAuthoring : MonoBehaviour {

    public enum Team {
        TEAMMATE,
        ENEMY
    }

    [SerializeField] private Material teammateMaterial;
    [SerializeField] private Material enemyMaterial;
    [SerializeField] private MeshRenderer playerVisual;

    public void SetTeam(Team team) {
        if (team == Team.TEAMMATE) {
            playerVisual.material = teammateMaterial;
        } else {
            playerVisual.material = enemyMaterial;
        }
    }

    public class Baker : Baker<PlayerAuthoring> {
        public override void Bake(PlayerAuthoring authoring) {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);

            AddComponent(entity, new Player());
        }
    }

}

public struct Player : IComponentData {
}