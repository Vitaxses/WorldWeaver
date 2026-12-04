using UnityEngine;
using WorldWeaver.Editor;

namespace WorldWeaver.Data.MonoBehaviours
{
    [AddComponentMenu("WorldWeaver/Weaver Persistent Bool Item")]
    public class WeaverPersistentBoolItem : PersistentBoolItem
    {
        [Space(2)]
        [Header("WorldWeaver")]
        public string ModId = "";

        void Reset()
        {
            if (string.IsNullOrEmpty(ModId))
                ModId = WorldWeaverSettings.Instance.ModIdDefault;
                
            if (itemData == null)
                itemData = new();

            if (string.IsNullOrEmpty(itemData.ID))
                itemData.ID = name;
                
            if (string.IsNullOrEmpty(itemData.SceneName))
                itemData.SceneName = gameObject.scene.name;
        }
    }
}
