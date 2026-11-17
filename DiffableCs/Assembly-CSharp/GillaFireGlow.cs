//Type is in global namespace

public class GillaFireGlow : MonoBehaviour
{
	public Light lamp; //Field offset: 0x20
	public Renderer embers; //Field offset: 0x28
	[ColorUsage(False, True)]
	public Color glow; //Field offset: 0x30
	public float seed; //Field offset: 0x40
	private MaterialPropertyBlock block; //Field offset: 0x48
	private float baseIntensity; //Field offset: 0x50

	public GillaFireGlow() { }

	private void Start() { }

	private void Update() { }

}

