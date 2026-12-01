//Type is in global namespace

public class GillaOre : MonoBehaviour
{
	private sealed class <Look>d__25 : T, Func<OpenWriteCompletedEventArgs, Stream>, T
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
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Look>d__25(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public enum Kind : byte
	{
		None = null,
		Copper = null,
		Silver = null,
		Gold = null,
		Amethyst = null,
		Cyanite = null,
		Emerald = null,
	}

	public static readonly Look[] Kinds; //Field offset: 0x0
	public static readonly string[] Sizes; //Field offset: 0x8
	public static readonly float[] SizeChance; //Field offset: 0x10
	private static readonly int HealthId; //Field offset: 0x18
	private static readonly int FlashId; //Field offset: 0x1C
	private static readonly int CrackAtId; //Field offset: 0x20
	public int node; //Field offset: 0x20
	public MeshRenderer mineralView; //Field offset: 0x28
	public MeshRenderer crystalView; //Field offset: 0x30
	public bool giant; //Field offset: 0x38
	public GillaOreVeins veinsOf; //Field offset: 0x40
	private Kind <Shown>k__BackingField; //Field offset: 0x48
	private bool <BrokeHere>k__BackingField; //Field offset: 0x49
	private int <HitsTaken>k__BackingField; //Field offset: 0x4C
	private GillaOreVeins veins; //Field offset: 0x50
	private Collider solid; //Field offset: 0x58
	private MaterialPropertyBlock block; //Field offset: 0x60
	private Vector3 size; //Field offset: 0x68
	private Vector3 tipAxis; //Field offset: 0x74
	private Vector3 crackAt; //Field offset: 0x80
	private Quaternion rest; //Field offset: 0x8C
	private float lastHit; //Field offset: 0x9C
	private float flash; //Field offset: 0xA0
	private float grow; //Field offset: 0xA4
	private float squash; //Field offset: 0xA8
	private float squashSpeed; //Field offset: 0xAC
	private float tip; //Field offset: 0xB0
	private float tipSpeed; //Field offset: 0xB4
	private float brokeAt; //Field offset: 0xB8
	private float health; //Field offset: 0xBC
	private float cracked; //Field offset: 0xC0
	private bool crackFrom; //Field offset: 0xC4
	private int hereDamage; //Field offset: 0xC8
	private Vector3 middle; //Field offset: 0xCC
	private float reach; //Field offset: 0xD8

	public bool BrokeHere
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int HitsTaken
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Vector3 Middle
	{
		 get { } //Length: 148
	}

	public float Reach
	{
		 get { } //Length: 24
	}

	public Kind Shown
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private MeshRenderer View
	{
		 get { } //Length: 176
	}

	public int Worth
	{
		 get { } //Length: 140
	}

	private static GillaOre() { }

	public GillaOre() { }

	private void Appear(Kind kind, bool fresh) { }

	private void Awake() { }

	public bool get_BrokeHere() { }

	public int get_HitsTaken() { }

	public Vector3 get_Middle() { }

	public float get_Reach() { }

	public Kind get_Shown() { }

	private MeshRenderer get_View() { }

	public int get_Worth() { }

	public int HealthOf(Kind kind) { }

	private static Color Hex(int rgb) { }

	private void Hide() { }

	public void Knocked(Vector3 at, Vector3 normal) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Paint() { }

	private void set_BrokeHere(bool value) { }

	private void set_HitsTaken(int value) { }

	private void set_Shown(Kind value) { }

	public void Show(Kind kind, int damage, bool fresh) { }

	public bool Struck(Vector3 at, Vector3 normal, int damage) { }

	public void Unsolid() { }

	private void Update() { }

}

