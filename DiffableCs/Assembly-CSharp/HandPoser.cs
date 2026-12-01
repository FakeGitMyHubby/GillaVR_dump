//Type is in global namespace

public class HandPoser : MonoBehaviour
{
	private sealed class <SawnFleshSkins>d__108 : T, Func<string, bool>, T, Func<string, InternedString>, T
	{
		private int <>1__state; //Field offset: 0x10
		private SkinnedMeshRenderer <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public GillaWounds <>4__this; //Field offset: 0x28
		private Enumerator<ValueTuple<GameObject, SkinnedMeshRenderer>> <>7__wrap1; //Field offset: 0x30

		private SkinnedMeshRenderer System.Collections.Generic.IEnumerator<UnityEngine.SkinnedMeshRenderer>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <SawnFleshSkins>d__108(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<SkinnedMeshRenderer> System.Collections.Generic.IEnumerable<UnityEngine.SkinnedMeshRenderer>.GetEnumerator() { }

		private SkinnedMeshRenderer System.Collections.Generic.IEnumerator<UnityEngine.SkinnedMeshRenderer>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private class Curler
	{
		public Transform[] bones; //Field offset: 0x10
		public Quaternion[] rest; //Field offset: 0x18
		public Vector3[] axis; //Field offset: 0x20
		public float value; //Field offset: 0x28
		public float vel; //Field offset: 0x2C

		public Curler() { }

	}

	public class Finger
	{
		public Transform[] bones; //Field offset: 0x10

		public Finger() { }

	}

	public XRNode node; //Field offset: 0x20
	public Transform hand; //Field offset: 0x28
	public Finger thumb; //Field offset: 0x30
	public Finger index; //Field offset: 0x38
	public Finger[] gripFingers; //Field offset: 0x40
	public float fingerCurl; //Field offset: 0x48
	public float thumbCurl; //Field offset: 0x4C
	public float responsiveness; //Field offset: 0x50
	public float overshoot; //Field offset: 0x54
	public float knuckleWeight; //Field offset: 0x58
	public bool invertCurl; //Field offset: 0x5C
	public Vector3 palmNormalLocal; //Field offset: 0x60
	public float[] fingerJointWeights; //Field offset: 0x70
	public float[] thumbJointWeights; //Field offset: 0x78
	public float gripOverride; //Field offset: 0x80
	public float toyGrip; //Field offset: 0x84
	public float toyTwirl; //Field offset: 0x88
	public bool desktopFallback; //Field offset: 0x8C
	public bool remote; //Field offset: 0x8D
	public float trigger; //Field offset: 0x90
	public float grip; //Field offset: 0x94
	public float thumbPress; //Field offset: 0x98
	private Curler _thumb; //Field offset: 0xA0
	private Curler _index; //Field offset: 0xA8
	private Curler[] _grip; //Field offset: 0xB0
	private Vector3 _palmCentre; //Field offset: 0xB8
	private Vector3 _palmN; //Field offset: 0xC4
	private Vector3 _palmFace; //Field offset: 0xD0
	private bool _ready; //Field offset: 0xDC

	public HandPoser() { }

	internal static void <PalmCentre>g__Add|34_0(Finger f, ref <>c__DisplayClass34_0 unnamed_param_1) { }

	private void Apply(Curler c, float target, float degrees, float dt, float[] weights) { }

	private Curler Build(Finger f, bool isThumb, Vector3 across) { }

	private Vector3 KnuckleAxis() { }

	private Vector3 KnuckleCentre() { }

	private void LateUpdate() { }

	private Vector3 PalmCentre() { }

	private void ReadInput(out float trigger, out float grip, out float thumbPress) { }

	public void ReadNow(out float trigger, out float grip, out float thumbPress) { }

	private void Start() { }

}

