//Type is in global namespace

public class GillaWaterSim : MonoBehaviour
{
	private sealed class <>c__DisplayClass43_0
	{
		public int player; //Field offset: 0x10

		public <>c__DisplayClass43_0() { }

		internal bool <RPC_Burst>b__0(NetworkApe a) { }

	}

	private static GillaWaterSim running; //Field offset: 0x0
	private static readonly List<Vector4> pending; //Field offset: 0x8
	private static readonly Vector4[] drops; //Field offset: 0x10
	private static readonly int WaveTex; //Field offset: 0x18
	private static readonly int WaveRect; //Field offset: 0x1C
	private static readonly int SolidTex; //Field offset: 0x20
	private static readonly int SolidRect; //Field offset: 0x24
	private static readonly int SimRect; //Field offset: 0x28
	private static readonly int Shift; //Field offset: 0x2C
	private static readonly int C; //Field offset: 0x30
	private static readonly int Damp; //Field offset: 0x34
	private static readonly int Keep; //Field offset: 0x38
	private static readonly int DropCount; //Field offset: 0x3C
	private static readonly int Drops; //Field offset: 0x40
	public Shader simShader; //Field offset: 0x20
	public GillaCaveWater cave; //Field offset: 0x28
	public float spread; //Field offset: 0x30
	public float damp; //Field offset: 0x34
	public float keep; //Field offset: 0x38
	private RenderTexture front; //Field offset: 0x40
	private RenderTexture back; //Field offset: 0x48
	private Material mat; //Field offset: 0x50
	private int cornerX; //Field offset: 0x58
	private int cornerZ; //Field offset: 0x5C
	private bool placed; //Field offset: 0x60
	private bool broken; //Field offset: 0x61
	private float budget; //Field offset: 0x64

	public static bool Running
	{
		 get { } //Length: 140
	}

	private static GillaWaterSim() { }

	public GillaWaterSim() { }

	internal static RenderTexture <Ready>g__Make|38_0(string name, ref <>c__DisplayClass38_0 unnamed_param_1) { }

	public static void Drop(Vector3 at, float strength) { }

	private static void Forget() { }

	public static bool get_Running() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private bool Ready() { }

	private void Step(Texture solid, Vector4 solidRect, int x, int z) { }

	private void Stop() { }

}

