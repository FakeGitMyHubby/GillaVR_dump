//Type is in global namespace

public class GillaDarkness : MonoBehaviour
{
	[CompilerGenerated]
	private static float <Amount>k__BackingField; //Field offset: 0x0
	private const float Dim = null; //Field offset: 0x0
	private const float BackSeconds = null; //Field offset: 0x0
	private const float LightComesOnAt = null; //Field offset: 0x0
	private const float FlickerSeconds = null; //Field offset: 0x0
	private static readonly int DarkId; //Field offset: 0x4
	private static readonly int BeamId; //Field offset: 0x8
	public float Level; //Field offset: 0x20
	public bool Lamp; //Field offset: 0x24
	public Shader shader; //Field offset: 0x28
	public AudioClip sound; //Field offset: 0x30
	private Renderer shell; //Field offset: 0x38
	private Material mat; //Field offset: 0x40
	private bool on; //Field offset: 0x48
	private bool wasLit; //Field offset: 0x49
	private bool lampDone; //Field offset: 0x4A
	private float since; //Field offset: 0x4C
	private float beam; //Field offset: 0x50
	private float target; //Field offset: 0x54
	private float from; //Field offset: 0x58

	public static float Amount
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 100
	}

	private static GillaDarkness() { }

	public GillaDarkness() { }

	private bool Build() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	[CompilerGenerated]
	public static float get_Amount() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	[CompilerGenerated]
	private static void set_Amount(float value) { }

	private void Show() { }

	private void Update() { }

}

