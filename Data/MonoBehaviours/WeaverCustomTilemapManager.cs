using UnityEngine;
using UnityEngine.Tilemaps;

namespace WorldWeaver.Data.MonoBehaviours
{
    [DisallowMultipleComponent]
    [ExecuteAlways]
    public class WeaverCustomTilemapManager : MonoBehaviour
    {
        public bool autoBounds = true;
        public int bakedWidth;
        public int bakedHeight;

        public void Bake()
        {
            Tilemap map = GetComponentInChildren<Tilemap>(true);
            if (map == null) return;
            map.CompressBounds();
            bakedWidth = map.cellBounds.size.x;
            bakedHeight = map.cellBounds.size.y;
            autoBounds = false;
        }
    }
}
