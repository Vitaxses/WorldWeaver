using System.Collections;
using TeamCherry.Localization;
using TeamCherry.NestedFadeGroup;
using MenuStyle = MenuStyles.MenuStyle;

namespace WorldWeaver.Managers;

public static class WeaverMenuStylesManager
{
    public static readonly List<WeaverMenuStyle> customMenuStyles = new();
    private static readonly List<Func<int, int>> currentMenuStylePredicates = new();

    /*public static void RegisterMenuStyle(LocalisedString displayName, int order, GameObject style, NestedFadeGroupBase? foreground, Color ambientColor, float ambientIntensity = 1f, float blurPlaneVibranceOffset = 0.5f, MenuStyle.CameraCurves cameraColorCorrection = null!, string unlockKey = "")
    {
        RegisterMenuStyle(new WeaverGOMenuStyle(unlockKey, displayName, style, ambientColor, foreground, ambientIntensity, blurPlaneVibranceOffset, cameraColorCorrection, order));
    }*/

    public static WeaverMenuStyle RegisterMenuStyle(LocalisedString displayName, int order, string addressablesKey, Color ambientColor, string foregroundPath = "FG Art Container", float ambientIntensity = 1f, float blurPlaneVibranceOffset = 0.5f, MenuStyle.CameraCurves cameraColorCorrection = null!, string unlockKey = "")
    {
        var style = new WeaverAddressablesMenuStyle(unlockKey, displayName, addressablesKey, foregroundPath, ambientColor, ambientIntensity, blurPlaneVibranceOffset, cameraColorCorrection, order);
        RegisterMenuStyle(style);
        return style;
    }

    public static void RegisterMenuStyle(WeaverMenuStyle style)
    {
        if (style.UnlockKey == "COMPLETED_STEEL" || style.UnlockKey == "Ending_C" || style.UnlockKey == "Ending_A"
        || style.UnlockKey == "Ending_B" || style.UnlockKey == "Ending_D" || style.UnlockKey == "Ending_E" 
        || customMenuStyles.Any(s => s.UnlockKey == style.UnlockKey))
        {
            Plugin.Instance.Logger.LogWarning($"Could not register menu style '{style.UnlockKey}'. A menu style with the same unlock key already exists");
            return;
        }

        style.Init();
        customMenuStyles.Add(style);
    }

    public static void AddCurrentMenuStyleIndexPredicate(Func<int, int> predicate)
    {
        currentMenuStylePredicates.Add(predicate);
    }

    public static int GetCurrentMenuStyleIndex()
    {
        int index = Platform.Current.LocalSharedData.GetInt("menuStyle", 0);

        foreach (var predicate in currentMenuStylePredicates)
            index = predicate(index);

        return index;
    }

    public abstract class WeaverMenuStyle
    {
        public int Index;
        public abstract string UnlockKey { get; }
        public abstract LocalisedString DisplayName { get; }
        public virtual int Order { get; } = -1;
        public virtual MenuStyle.CameraCurves CameraColorCorrection { get; } = new();
        public virtual Color AmbientColor  { get; }
        public virtual float AmbientIntensity  { get; } = 1;
		public virtual float BlurPlaneVibranceOffset { get; } = 0.5f;

        public virtual void Init()
        {
            
        }
        
        public abstract GameObject GetStyleObject();
        public abstract NestedFadeGroupBase GetForeground(GameObject? style = null);
    }

    public class WeaverGOMenuStyle(string unlockKey, LocalisedString displayName, GameObject style, Color ambientColor, NestedFadeGroupBase? foreground = null, float ambientIntensity = 1f, float blurPlaneVibranceOffset = 0.5f, MenuStyle.CameraCurves cameraColorCorrection = null!, int order = -1) : WeaverMenuStyle
    {
        public override string UnlockKey => unlockKey;
        public override LocalisedString DisplayName => displayName;
        public override int Order => order;
        public override Color AmbientColor => ambientColor;
        public override float AmbientIntensity => ambientIntensity;
        public override float BlurPlaneVibranceOffset => blurPlaneVibranceOffset;
        public override MenuStyle.CameraCurves CameraColorCorrection => cameraColorCorrection ?? base.CameraColorCorrection;

        public override NestedFadeGroupBase GetForeground(GameObject? style) => foreground != null ? foreground : style!.GetComponentInChildren<NestedFadeGroupBase>();
        public override GameObject GetStyleObject() => style;
    }
    
    public class WeaverAddressablesMenuStyle(string unlockKey, LocalisedString displayName, string addressablesKey, string foregroundPath, Color ambientColor, float ambientIntensity = 1f, float blurPlaneVibranceOffset = 0.5f, MenuStyle.CameraCurves cameraColorCorrection = null!, int order = -1) : WeaverMenuStyle
    {
        public override string UnlockKey => unlockKey;
        public override LocalisedString DisplayName => displayName;
        public override int Order => order;
        public override Color AmbientColor => ambientColor;
        public override float AmbientIntensity => ambientIntensity;
        public override float BlurPlaneVibranceOffset => blurPlaneVibranceOffset;
        public override MenuStyle.CameraCurves CameraColorCorrection => cameraColorCorrection ?? base.CameraColorCorrection;
        
        private GameObject style = null!;

        private IEnumerator LoadStyle()
        {
            yield return new WaitUntil(() => WeaverAddressablesManager.RegisteredCatalogs);

            var handle = Addressables.LoadAssetAsync<GameObject>(addressablesKey);
            yield return handle;

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Plugin.Instance.Logger.LogWarning($"Failed to load menu style '{UnlockKey}' | " + handle.OperationException);
                yield break;
            }

            style = handle.Result;
        }

        public override void Init()
        {
            Plugin.Instance.StartCoroutine(LoadStyle());
        }

        public override NestedFadeGroupBase GetForeground(GameObject? style = null)
        {
            return (style == null ? this.style : style).transform.Find(foregroundPath).GetComponent<NestedFadeGroupBase>();
        }
        
        public override GameObject GetStyleObject() => style;
    }
}