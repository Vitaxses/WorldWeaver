using TeamCherry.SharedUtils;
using WorldWeaver.Managers;

namespace WorldWeaver.Data.MonoBehaviours;

public class WeaverDeactivateIfPlayerdataTrue : MonoBehaviour, GameMapPinLayout.IEvaluateHook
{
	public string boolName;
	public GameObject objectToDeactivate;
	private bool hasStarted;

    [SerializeField]
    private string ModId;

	private void Start()
	{
		hasStarted = true;
		ForceEvaluate();
	}

	private void OnEnable()
	{
		if (!hasStarted)
			return;

		ForceEvaluate();
    }

	public void ForceEvaluate()
	{
        if (Plugin.Instance == null || !WeaverDataManager.TryGetWorldWeaverPlugin(ModId, out var plugin) || !plugin.GetVariable<bool>(boolName))
            return;
        
		if (objectToDeactivate)
			objectToDeactivate.SetActive(false);
		else
        	gameObject.SetActive(false);
	}
}
