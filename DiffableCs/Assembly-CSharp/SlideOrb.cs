//Type is in global namespace

public class SlideOrb : MonoBehaviour
{
	private static readonly List<SlideOrb> all; //Field offset: 0x0
	private static readonly bool[] gripWas; //Field offset: 0x8
	private static int gripFrame; //Field offset: 0x10
	private static readonly bool[] gripNow; //Field offset: 0x18
	private static readonly bool[] gripDown; //Field offset: 0x20
	public Transform frame; //Field offset: 0x20
	public Vector3 from; //Field offset: 0x28
	public Vector3 to; //Field offset: 0x34
	public float reach; //Field offset: 0x40
	public float lean; //Field offset: 0x44
	public AudioClip grabSound; //Field offset: 0x48
	public AudioClip tickSound; //Field offset: 0x50
	public Action<int> Dropped; //Field offset: 0x58
	public bool Locked; //Field offset: 0x60
	private Vector3 rest; //Field offset: 0x64
	private int hand; //Field offset: 0x70
	private float x; //Field offset: 0x74
	private float v; //Field offset: 0x78
	private float swell; //Field offset: 0x7C
	private float swellV; //Field offset: 0x80
	private Vector3 off; //Field offset: 0x84
	private Vector3 offV; //Field offset: 0x90
	private float ticked; //Field offset: 0x9C
	private float shake; //Field offset: 0xA0
	private float popT; //Field offset: 0xA4
	private float appear; //Field offset: 0xA8
	private float appearV; //Field offset: 0xAC
	private bool snapped; //Field offset: 0xB0
	private Transform ring; //Field offset: 0xB8
	private float ringShow; //Field offset: 0xC0

	public float Along
	{
		 get { } //Length: 8
	}

	public bool AtEnd
	{
		 get { } //Length: 32
	}

	public int Hand
	{
		 get { } //Length: 8
	}

	private static SlideOrb() { }

	public SlideOrb() { }

	private void Buzz(float amplitude, float seconds) { }

	public float get_Along() { }

	public bool get_AtEnd() { }

	public int get_Hand() { }

	private void Grab(int h) { }

	private Vector3 HandAt(Player gt, bool mouse) { }

	private void MakeRing() { }

	private static SlideOrb Nearest(Vector3 at, int h) { }

	public static SlideOrb On(Transform orb, Transform frame, Vector3 from, Vector3 to, AudioClip grab, AudioClip tick) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Pop() { }

	private void Popping(float dt) { }

	private static void ReadGrips() { }

	public void Reject() { }

	private void Release() { }

	private void ShowRing(float dt) { }

	private static float Smooth(float a, float b, float t) { }

	private void Snap(bool on) { }

	private static void Spring(ref float p, ref float vel, float target, float w, float z, float dt) { }

	private static void Spring3(ref Vector3 p, ref Vector3 vel, Vector3 target, float w, float z, float dt) { }

	private void Update() { }

}

