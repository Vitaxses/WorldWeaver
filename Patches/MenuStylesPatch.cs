using WorldWeaver.Managers;

namespace WorldWeaver.Patches;

[HarmonyPatch(typeof(MenuStyles), nameof(MenuStyles.Start))]
static class MenuStylesPatch
{
    [HarmonyPrefix]
    static bool Prefix(MenuStyles __instance)
    {
        if (WeaverMenuStylesManager.customMenuStyles.Count < 1)
            return true;

        var styles = __instance.Styles.ToList();

        foreach (var style in WeaverMenuStylesManager.customMenuStyles.OrderBy(s => s.Order))
        {
            var styleObject = style.GetStyleObject();
            styleObject.SetActive(false);
            styleObject = UObject.Instantiate(styleObject, __instance.transform);

            var newStyle = new MenuStyles.MenuStyle()
            {
                DisplayName = style.DisplayName.Key,
                UnlockKey = style.UnlockKey,

                StyleObject = styleObject,
                Foreground = style.GetForeground(styleObject),
                
                CameraColorCorrection = style.CameraColorCorrection,
                AmbientColor = style.AmbientColor,
                AmbientIntensity = style.AmbientIntensity,
                BlurPlaneVibranceOffset = style.BlurPlaneVibranceOffset
            };

            if (style.Order < 0 || style.Order > styles.Count)
                styles.Add(newStyle);
            else
                styles.Insert(style.Order, newStyle);
            
            Plugin.Instance.Logger.LogDebug("Added menu style: " + style.DisplayName);
        }

        foreach (var style in WeaverMenuStylesManager.customMenuStyles)
        {
            style.Index = styles.FindIndex(0, s => s.StyleObject.name.Replace("(Clone)", "") == style.GetStyleObject().name); // Cursed thing
        }

        __instance.Styles = styles.ToArray();

        __instance.started = true;
        __instance.SetStyle(WeaverMenuStylesManager.GetCurrentMenuStyleIndex(), fade: false, save: true);
        return false;
    }
}