//Type is in global namespace

public class GillaWaterSim : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Prefabs>d__59 : T, T, T, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private GameObject <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private GillaSpawnables <spawnables>5__2; //Field offset: 0x28
		private Entry[] <>7__wrap2; //Field offset: 0x30
		private int <>7__wrap3; //Field offset: 0x38
		private Entry[] <>7__wrap4; //Field offset: 0x40
		private MonsterDirector[] <>7__wrap5; //Field offset: 0x48
		private Spawn[] <>7__wrap6; //Field offset: 0x50
		private int <>7__wrap7; //Field offset: 0x58
		private GillaItemDirector[] <>7__wrap8; //Field offset: 0x60
		private Kind[] <>7__wrap9; //Field offset: 0x68
		private GillaSplashDirector[] <>7__wrap10; //Field offset: 0x70
		private NetworkBootstrap[] <>7__wrap11; //Field offset: 0x78

		private GameObject System.Collections.Generic.IEnumerator<UnityEngine.GameObject>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Prefabs>d__59(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<GameObject> System.Collections.Generic.IEnumerable<UnityEngine.GameObject>.GetEnumerator() { }

		[DebuggerHidden]
		private GameObject System.Collections.Generic.IEnumerator<UnityEngine.GameObject>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static GillaWaterSim instance; //Field offset: 0x0
	public const int Size = null; //Field offset: 0x0
	public const float Cell = null; //Field offset: 0x0
	private const float StepEvery = null; //Field offset: 0x0
	private const int MaxDrops = null; //Field offset: 0x0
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
	[Tooltip("How quick the waves spread (2 m/s or so at 0.22).")]
	public float spread; //Field offset: 0x28
	[Tooltip("How much of its speed and its height a wave keeps each step.")]
	public float damp; //Field offset: 0x2C
	[Tooltip("How much of its speed and its height a wave keeps each step.")]
	public float keep; //Field offset: 0x30
	private RenderTexture front; //Field offset: 0x38
	private RenderTexture back; //Field offset: 0x40
	private Material mat; //Field offset: 0x48
	private int cornerX; //Field offset: 0x50
	private int cornerZ; //Field offset: 0x54
	private bool placed; //Field offset: 0x58
	private bool broken; //Field offset: 0x59
	private float budget; //Field offset: 0x5C

	private static GillaWaterSim() { }

	public GillaWaterSim() { }

	[CompilerGenerated]
	internal static RenderTexture <Ready>g__Make|34_0(string name, ref <>c__DisplayClass34_0 unnamed_param_1) { }

	public static void Drop(Vector3 at, float strength) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private bool Ready() { }

	private void Step(GillaSplashPool pool, int x, int z) { }

}

