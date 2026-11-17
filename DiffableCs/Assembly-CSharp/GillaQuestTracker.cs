//Type is in global namespace

public class GillaQuestTracker : MonoBehaviour
{
	private Transform head; //Field offset: 0x20
	private Vector3 last; //Field offset: 0x28
	private float metres; //Field offset: 0x34
	private float lit; //Field offset: 0x38
	private int roundSeen; //Field offset: 0x3C
	private int raceSeen; //Field offset: 0x40

	public GillaQuestTracker() { }

	private static void Attach() { }

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot() { }

	private void OnApplicationPause(bool paused) { }

	private void OnApplicationQuit() { }

	private void OnDied() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	private void Start() { }

	private void Update() { }

}

