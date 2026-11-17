//Type is in global namespace

public class HandPoser : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <SawnFleshSkins>d__57 : TSrcValue, T, TKey, T, TKey
	{
		private int <>1__state; //Field offset: 0x10
		private SkinnedMeshRenderer <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public GillaWounds <>4__this; //Field offset: 0x28
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"go", "skin"})]
		private Enumerator<ValueTuple<GameObject, SkinnedMeshRenderer>> <>7__wrap1; //Field offset: 0x30

		private SkinnedMeshRenderer System.Collections.Generic.IEnumerator<UnityEngine.SkinnedMeshRenderer>.Current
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
		public <SawnFleshSkins>d__57(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<SkinnedMeshRenderer> System.Collections.Generic.IEnumerable<UnityEngine.SkinnedMeshRenderer>.GetEnumerator() { }

		[DebuggerHidden]
		private SkinnedMeshRenderer System.Collections.Generic.IEnumerator<UnityEngine.SkinnedMeshRenderer>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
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
		[Tooltip("Knuckle first, fingertip last.")]
		public Transform[] bones; //Field offset: 0x10

		public Finger() { }

	}

	public XRNode node; //Field offset: 0x20
	[Header("Bones")]
	[Tooltip("The hand/wrist these fingers hang off - used to work out which way is 'closed'.")]
	public Transform hand; //Field offset: 0x28
	public Finger thumb; //Field offset: 0x30
	public Finger index; //Field offset: 0x38
	[Tooltip("Every finger the grip button closes.")]
	public Finger[] gripFingers; //Field offset: 0x40
	[Header("Feel")]
	public float fingerCurl; //Field offset: 0x48
	public float thumbCurl; //Field offset: 0x4C
	[Tooltip("How hard the finger is pulled to the pressed pose. Higher = faster.")]
	public float responsiveness; //Field offset: 0x50
	[Range(0, 1)]
	[Tooltip("How far past the pose a finger swings before settling. 0 = dead stop.")]
	public float overshoot; //Field offset: 0x54
	[Range(0, 1)]
	[Tooltip("Knuckles bend less than the joints above them, like a real hand.")]
	public float knuckleWeight; //Field offset: 0x58
	[Tooltip("Flip if this hand's fingers bend backwards. The auto-detect gets it right on most rigs but a mirrored hand can fool it.")]
	public bool invertCurl; //Field offset: 0x5C
	[Header("Rig facts (set by the setup pass)")]
	[Tooltip("Which way the palm faces, in the hand bone's own space. When set, every finger curls TOWARD it and the thumb folds toward the middle of the palm - no guessing from knuckle positions (which picked backwards on the Blender hand: its knuckles sit right on the line the guess measured from).")]
	public Vector3 palmNormalLocal; //Field offset: 0x60
	[Tooltip("Share of the curl each joint of a finger takes, knuckle first (empty = the knuckle takes Knuckle Weight, the rest take all). Three-joint fingers need less per joint or they fold through the palm.")]
	public float[] fingerJointWeights; //Field offset: 0x70
	[Tooltip("The same for the thumb.")]
	public float[] thumbJointWeights; //Field offset: 0x78
	[Range(0, 1)]
	[Tooltip("Forced grip while holding an item - the fingers wrap the object no matter what the buttons say. Set by ItemGrabber.")]
	public float gripOverride; //Field offset: 0x80
	[Header("Desktop testing (no headset)")]
	[Tooltip("Left mouse = trigger, right mouse = grip, space = thumb.")]
	public bool desktopFallback; //Field offset: 0x84
	[Header("Another player's ape")]
	[Tooltip("Pose from Trigger, Grip and Thumb Press as NetworkApe sets them from the network, not from this machine's controllers (which would copy your fingers onto everyone).")]
	public bool remote; //Field offset: 0x85
	[HideInInspector]
	public float trigger; //Field offset: 0x88
	[HideInInspector]
	public float grip; //Field offset: 0x8C
	[HideInInspector]
	public float thumbPress; //Field offset: 0x90
	private Curler _thumb; //Field offset: 0x98
	private Curler _index; //Field offset: 0xA0
	private Curler[] _grip; //Field offset: 0xA8
	private Vector3 _palmCentre; //Field offset: 0xB0
	private Vector3 _palmN; //Field offset: 0xBC
	private Vector3 _palmFace; //Field offset: 0xC8
	private bool _ready; //Field offset: 0xD4

	public HandPoser() { }

	[CompilerGenerated]
	internal static void <PalmCentre>g__Add|32_0(Finger f, ref <>c__DisplayClass32_0 unnamed_param_1) { }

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

