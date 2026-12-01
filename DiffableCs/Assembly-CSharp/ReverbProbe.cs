//Type is in global namespace

public class ReverbProbe : MonoBehaviour
{
	public class SurfaceSet
	{
		public SurfaceKind kind; //Field offset: 0x10
		public AudioClip[] clips; //Field offset: 0x18
		public float volume; //Field offset: 0x20

		public SurfaceSet() { }

	}

	private static readonly Vector3[] Dirs; //Field offset: 0x0
	public float range; //Field offset: 0x20
	public float blend; //Field offset: 0x24
	private AudioReverbZone zone; //Field offset: 0x28
	private float enclosed; //Field offset: 0x30
	private float size; //Field offset: 0x34
	private float nextProbe; //Field offset: 0x38

	private static ReverbProbe() { }

	public ReverbProbe() { }

	internal static float <Update>g__Mix|13_0(float h, float c, float g, ref <>c__DisplayClass13_0 unnamed_param_3) { }

	private static void AddToListener() { }

	private static void Boot() { }

	private static Vector3[] MakeDirs() { }

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	private void Start() { }

	private void Update() { }

}

