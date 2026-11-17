//Type is in global namespace

public class GillaOre : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Look>d__25 : T, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GillaOnline <>4__this; //Field offset: 0x20
		private <>c__DisplayClass25_1 <>8__1; //Field offset: 0x28
		private <>c__DisplayClass25_0 <>8__2; //Field offset: 0x30
		public NetworkRunner runner; //Field offset: 0x38
		private float <began>5__2; //Field offset: 0x40
		private float <until>5__3; //Field offset: 0x44
		private float <onMaster>5__4; //Field offset: 0x48
		private bool <asked>5__5; //Field offset: 0x4C
		private DisconnectCause <cause>5__6; //Field offset: 0x50
		private float <bye>5__7; //Field offset: 0x54

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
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
		public <Look>d__25(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum Kind : byte
	{
		None = null,
		Copper = null,
		Silver = null,
		Gold = null,
		Amethyst = null,
	}

	public static readonly Look[] Kinds; //Field offset: 0x0
	private const float GrowFor = null; //Field offset: 0x0
	private const float FlashFor = null; //Field offset: 0x0
	private const float Apart = null; //Field offset: 0x0
	public static readonly string[] Sizes; //Field offset: 0x8
	public static readonly float[] SizeChance; //Field offset: 0x10
	private static readonly int HealthId; //Field offset: 0x18
	private static readonly int FlashId; //Field offset: 0x1C
	[Tooltip("Its place among the veins' (GillaOreVeins.nodes).")]
	public int node; //Field offset: 0x20
	[Tooltip("The metal ores' rock (copper, silver, gold: one of Tools/gilla_ores.py's three, chosen per place).")]
	public MeshRenderer mineralView; //Field offset: 0x28
	[Tooltip("The crystal's.")]
	public MeshRenderer crystalView; //Field offset: 0x30
	[CompilerGenerated]
	private Kind <Shown>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <BrokeHere>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	private int <HitsTaken>k__BackingField; //Field offset: 0x3C
	private GillaOreVeins veins; //Field offset: 0x40
	private Collider solid; //Field offset: 0x48
	private MaterialPropertyBlock block; //Field offset: 0x50
	private Vector3 size; //Field offset: 0x58
	private float lastHit; //Field offset: 0x64
	private float flash; //Field offset: 0x68
	private float grow; //Field offset: 0x6C
	private float kick; //Field offset: 0x70
	private float kickSpeed; //Field offset: 0x74
	private float brokeAt; //Field offset: 0x78
	private float health; //Field offset: 0x7C
	private float painted; //Field offset: 0x80
	private int hereDamage; //Field offset: 0x84

	public bool BrokeHere
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int HitsTaken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Kind Shown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static GillaOre() { }

	public GillaOre() { }

	private void Appear(Kind kind, bool fresh) { }

	private void Awake() { }

	[CompilerGenerated]
	public bool get_BrokeHere() { }

	[CompilerGenerated]
	public int get_HitsTaken() { }

	[CompilerGenerated]
	public Kind get_Shown() { }

	private static Color Hex(int rgb) { }

	private void Hide() { }

	public void Knocked(Vector3 at, Vector3 normal) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Paint() { }

	[CompilerGenerated]
	private void set_BrokeHere(bool value) { }

	[CompilerGenerated]
	private void set_HitsTaken(int value) { }

	[CompilerGenerated]
	private void set_Shown(Kind value) { }

	public void Show(Kind kind, int damage, bool fresh) { }

	public void Struck(Vector3 at, Vector3 normal, int damage) { }

	private void Update() { }

}

