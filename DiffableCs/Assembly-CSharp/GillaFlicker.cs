//Type is in global namespace

public class GillaFlicker : MonoBehaviour
{
	public Light lamp; //Field offset: 0x20
	public Renderer tube; //Field offset: 0x28
	public int tubeSlot; //Field offset: 0x30
	public Color glow; //Field offset: 0x34
	public float steadiness; //Field offset: 0x44
	public int seed; //Field offset: 0x48
	private Random rng; //Field offset: 0x50
	private MaterialPropertyBlock block; //Field offset: 0x58
	private float level; //Field offset: 0x60
	private float baseIntensity; //Field offset: 0x64
	private float nextChange; //Field offset: 0x68

	public GillaFlicker() { }

	private void Hold(float to, float min, float max) { }

	private void Start() { }

	private void Update() { }

}

