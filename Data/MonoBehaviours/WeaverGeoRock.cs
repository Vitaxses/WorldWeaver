using UnityEngine;
using WorldWeaver.Editor;

namespace WorldWeaver.Data.MonoBehaviours
{
    [AddComponentMenu("WorldWeaver/Weaver Geo Rock")]
    public class WeaverGeoRock : GeoRock
    {
        [Space(2)]
        [Header("WorldWeaver")]
        [SerializeField]
        public string ModId = "";

        void Reset()
        {
            if (string.IsNullOrEmpty(ModId))
                ModId = WorldWeaverSettings.Instance.ModIdDefault;
                
            if (geoRockData == null)
                geoRockData = new();

            if (string.IsNullOrEmpty(geoRockData.id))
                geoRockData.id = name;
                
            if (string.IsNullOrEmpty(geoRockData.sceneName))
                geoRockData.id = gameObject.scene.name;
        }
    }
}
