using Unity.Entities;
using UnityEngine;

namespace UnityMMO
{
    // Stub class to mimic legacy GameObjectEntity
    public class GameObjectEntity : MonoBehaviour
    {
        public Entity Entity;
        public EntityManager EntityManager => World.DefaultGameObjectInjectionWorld.EntityManager;

        public void OnEnable()
        {
            // Minimal implementation to allow compilation. 
            // Real conversion logic would be needed for full functionality.
            if (Entity == Entity.Null)
            {
                Entity = EntityManager.CreateEntity();
                #if UNITY_EDITOR
                EntityManager.SetName(Entity, this.name);
                #endif
            }
        }

        public void OnDisable()
        {
            if (Entity != Entity.Null && EntityManager.Exists(Entity))
            {
                EntityManager.DestroyEntity(Entity);
                Entity = Entity.Null;
            }
        }
    }
}
