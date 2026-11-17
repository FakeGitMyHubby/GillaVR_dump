//Type is in global namespace

public class ScrollDrum : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public string sku; //Field offset: 0x10
		public Action<Result> done; //Field offset: 0x18

		public <>c__DisplayClass29_0() { }

		internal void <Buy>b__0(Message<Purchase> message) { }

	}

	private const float CarryDies = null; //Field offset: 0x0
	private const float KeptOver = null; //Field offset: 0x0
	private const float HoverOver = null; //Field offset: 0x0
	private const float ReachAcross = null; //Field offset: 0x0
	private const float Reach = null; //Field offset: 0x0
	private const float MostCarry = null; //Field offset: 0x0
	[Tooltip("The points that roll it (the first-person ape's index fingertips), left then right.")]
	public Transform[] fingertips; //Field offset: 0x20
	[Tooltip("The ribbed wheel's mesh, turned as it rolls (about this object's X).")]
	public Transform wheel; //Field offset: 0x28
	public float radius; //Field offset: 0x30
	public float length; //Field offset: 0x34
	[Tooltip("Steps in one turn of the wheel.")]
	public int stepsPerTurn; //Field offset: 0x38
	[Tooltip("The range it rolls over (steps); Max is set by what it scrolls.")]
	public float min; //Field offset: 0x3C
	[Tooltip("The range it rolls over (steps); Max is set by what it scrolls.")]
	public float max; //Field offset: 0x40
	public AudioClip tick; //Field offset: 0x48
	[Tooltip("Degrees either side of its front where a fingertip takes hold (0: all round). For a big wheel that's only its front showing, as the leaderboard's.")]
	public float arc; //Field offset: 0x50
	[Tooltip("The wheel's mesh turned round and round within this many degrees (0: the whole way). For a wheel that's only its front: its slats, one step apart, look as if they go round.")]
	public float wrapDegrees; //Field offset: 0x54
	[Tooltip("How much bigger it gets with a fingertip near it (not one that's only its front, in a bezel).")]
	public float hoverGrow; //Field offset: 0x58
	[CompilerGenerated]
	private float <Value>k__BackingField; //Field offset: 0x5C
	private int finger; //Field offset: 0x60
	private float lastAngle; //Field offset: 0x64
	private float velocity; //Field offset: 0x68
	private float ticked; //Field offset: 0x6C
	private float turned; //Field offset: 0x70
	private float hover; //Field offset: 0x74
	private float hoverGoing; //Field offset: 0x78

	public int Step
	{
		 get { } //Length: 200
	}

	public float Turned
	{
		 get { } //Length: 8
	}

	public float Value
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ScrollDrum() { }

	[CompilerGenerated]
	internal static float <WheelMesh>g__R|37_0(int i, ref <>c__DisplayClass37_0 unnamed_param_1) { }

	private float Angle(Vector3 world) { }

	public int get_Step() { }

	public float get_Turned() { }

	[CompilerGenerated]
	public float get_Value() { }

	private bool Near(int i, float slack) { }

	public void Set(float v) { }

	[CompilerGenerated]
	private void set_Value(float value) { }

	private int Touching() { }

	private void Update() { }

	public static Mesh WheelMesh(float radius, float length, int ribs) { }

}

