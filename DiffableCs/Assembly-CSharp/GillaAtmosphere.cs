//Type is in global namespace

public class GillaAtmosphere : MonoBehaviour
{
	[CompilerGenerated]
	private struct <>c__DisplayClass43_0
	{
		public TornArm arm; //Field offset: 0x0
		public BoxCollider box; //Field offset: 0x8

	}

	private const float DarkDensity = null; //Field offset: 0x0
	public Air indoors; //Field offset: 0x20
	public Air[] zones; //Field offset: 0x88
	[Tooltip("Seconds to ease most of the way into a new space's air.")]
	public float ease; //Field offset: 0x90

	public GillaAtmosphere() { }

	private static void Apply(Air a, float k) { }

	public void ApplyAt(Vector3 p) { }

	public Air At(Vector3 p) { }

	private void LateUpdate() { }

	private void Start() { }

}

