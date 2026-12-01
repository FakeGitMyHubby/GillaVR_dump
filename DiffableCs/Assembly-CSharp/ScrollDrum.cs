//Type is in global namespace

public class ScrollDrum : MonoBehaviour
{
	private sealed class <>c__DisplayClass134_0
	{
		public GillaSkinCrate <>4__this; //Field offset: 0x10
		public bool on; //Field offset: 0x18

		public <>c__DisplayClass134_0() { }

		internal void <Wear>b__0(string why) { }

	}

	public Transform[] fingertips; //Field offset: 0x20
	public Transform wheel; //Field offset: 0x28
	public float radius; //Field offset: 0x30
	public float length; //Field offset: 0x34
	public int stepsPerTurn; //Field offset: 0x38
	public float min; //Field offset: 0x3C
	public float max; //Field offset: 0x40
	public AudioClip tick; //Field offset: 0x48
	public float arc; //Field offset: 0x50
	public float wrapDegrees; //Field offset: 0x54
	public float hoverGrow; //Field offset: 0x58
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
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public ScrollDrum() { }

	internal static float <WheelMesh>g__R|37_0(int i, ref <>c__DisplayClass37_0 unnamed_param_1) { }

	private float Angle(Vector3 world) { }

	public int get_Step() { }

	public float get_Turned() { }

	public float get_Value() { }

	private bool Near(int i, float slack) { }

	public void Set(float v) { }

	private void set_Value(float value) { }

	private int Touching() { }

	private void Update() { }

	public static Mesh WheelMesh(float radius, float length, int ribs) { }

}

