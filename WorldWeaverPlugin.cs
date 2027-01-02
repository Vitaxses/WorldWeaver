using BepInEx.Logging;
using WorldWeaver.Compatibility;
using WorldWeaver.Managers;

namespace WorldWeaver;

[BepInDependency("io.github.hk-speedrunning.debugmod", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("io.github.hk-speedrunning.quickwarp", BepInDependency.DependencyFlags.SoftDependency)]
[BepInAutoPlugin(id: "io.github.vitaxses.worldweaver")]
public partial class WorldWeaverPlugin : BaseUnityPlugin
{
    internal static Plugin Instance { get; private set; }

    internal new ManualLogSource Logger { get; private set; }

    void Awake()
    {
        Instance = this;
        Logger = base.Logger;
        
        Logger.LogInfo($"Plugin {Name} ({Id}) v{Version} has loaded!");
        
        // WeaverFastTravel.Setup();

        new Harmony(Id).PatchAll();

        // Prevent everything from possibly crashing
        try { ModCompatibility.Init(); } catch (Exception e) { Logger.LogError($"{e.Message}"); }

        WeaverDataManager.Init();
    }

    void Start()
    {
        WeaverAddressablesManager.Init();
    }
}
