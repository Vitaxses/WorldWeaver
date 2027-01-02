using tk2dRuntime.TileMap;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using WorldWeaver.Compatibility;
using WorldWeaver.Data.MonoBehaviours;

namespace WorldWeaver.Managers;

public static class WeaverTilemapManager 
{
    private static readonly List<Func<string, bool>> TilemapScenePredicates = [];

    public static bool IsCustomTilemapScene(string sceneName)
    {
        bool result = false;
        foreach (var func in TilemapScenePredicates)
        {
            if (func.Invoke(sceneName))
                result = true;
        }

        return result;
    }
    
    public static bool IsCustomTilemapScene()
    {
        var scene = SceneManager.GetActiveScene();
        foreach (var root in scene.GetRootGameObjects())
            foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
                if (component != null && component.GetType().Name == "WeaverCustomTilemapManager")
                    return true;

        bool result = false;
        foreach (var func in TilemapScenePredicates)
        {
            if (func.Invoke(scene.name))
                result = true;
        }

        return result;
    }

    public static void AddCustomTilemapScenePredicate(Func<string, bool> predicate)
    {
        TilemapScenePredicates.Add(predicate);
    }
    
    public static void UpdateSceneDimensions()
    {
        var scene = SceneManager.GetActiveScene();

        Bounds? combinedBounds = null;

        var unityTilemaps = scene.GetRootGameObjects()
            .SelectMany(go => go.GetComponentsInChildren<Tilemap>(true));

        var tk2dMaps = scene.GetRootGameObjects()
            .SelectMany(go => go.GetComponentsInChildren<tk2dTileMap>(true))
            .Where(t => t.gameObject.name != "_TileMap (Not used.)");

        foreach (var ut in unityTilemaps)
        {
            ut.CompressBounds();
            var b = ut.cellBounds;

            var bounds = new Bounds();
            bounds.SetMinMax(ut.CellToWorld(b.min), ut.CellToWorld(b.max));

            combinedBounds = combinedBounds == null ? bounds : Combine(combinedBounds.Value, bounds);

            DebugModCompatibility.UpdateHitbox(ut.gameObject);
        }

        foreach (var tm in tk2dMaps) // Maybe at some point convert all the unity tilemaps to tk2d ones
        {
            var bounds = new Bounds();
            bounds.SetMinMax(tm.transform.position, tm.transform.position + new Vector3(tm.width, tm.height, 0f));

            combinedBounds = combinedBounds == null ? bounds : Combine(combinedBounds.Value, bounds);

            foreach (var layer in tm.Layers)
                foreach (var chunk in layer.spriteChannel.chunks)
                    if (chunk.gameObject != null && chunk.gameObject.activeSelf && (chunk.mesh == null || chunk.mesh.vertexCount == 0))
                        chunk.Dirty = true;

            RenderMeshBuilder.Build(tm, false, false); // Fix tilemap disappearing when reloading a scene
        }

        if (combinedBounds != null)
        {
            var min = combinedBounds.Value.min;
            var max = combinedBounds.Value.max;

            GameManager.instance.sceneWidth = Mathf.RoundToInt(max.x - min.x);
            GameManager.instance.sceneHeight = Mathf.RoundToInt(max.y - min.y);
        }

        ApplyBakedBounds(GameManager.instance);
    }

    private static Bounds Combine(Bounds a, Bounds b)
    {
        a.Encapsulate(b);
        return a;
    }

    private static void ApplyBakedBounds(GameManager gameManager)
    {
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            foreach (var manager in root.GetComponentsInChildren<WeaverCustomTilemapManager>(true))
            {
                if (manager.autoBounds)
                    continue;

                gameManager.sceneWidth = manager.bakedWidth;
                gameManager.sceneHeight = manager.bakedHeight;
                return;
            }
        }
    }

    public static void UpdateCameraController(CameraController cc)
    {
        cc.sceneWidth = cc.gm.sceneWidth;
        cc.sceneHeight = cc.gm.sceneHeight;

        CustomSceneManager sm = cc.gm.sm;
        cc.xLimit.Start = sm.IsSceneEdgeClamped(CustomSceneManager.SceneBorderPositions.Left) ? 14.6f : float.MinValue;
        cc.xLimit.End = sm.IsSceneEdgeClamped(CustomSceneManager.SceneBorderPositions.Right) ? (cc.sceneWidth - 14.6f) : float.MaxValue;
        cc.yLimit.Start = sm.IsSceneEdgeClamped(CustomSceneManager.SceneBorderPositions.Bottom) ? 8.3f : float.MinValue;
        cc.yLimit.End = sm.IsSceneEdgeClamped(CustomSceneManager.SceneBorderPositions.Top) ? (cc.sceneHeight - 8.3f) : float.MaxValue;
    }

}
