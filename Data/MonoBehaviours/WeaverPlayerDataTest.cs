using WorldWeaver.Managers;

namespace WorldWeaver.Data.MonoBehaviours;

public class WeaverPlayerDataTest : PlayerDataTest
{
    [SerializeField]
    private string ModId = string.Empty;

    public WeaverPlayerDataTest()
    {
        if (Plugin.Instance == null || !WeaverDataManager.TryGetWorldWeaverPlugin(ModId, out var plugin))
            return;

        AccessTools.Field(typeof(WeaverPlayerDataTest), nameof(playerDataOverride)).SetValue(this, plugin);
    }
}
