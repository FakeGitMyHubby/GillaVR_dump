//Type is in global namespace

public class GillaLampDust : MonoBehaviour
{
	private static readonly int Pos; //Field offset: 0x0
	private static readonly int Dir; //Field offset: 0x4
	private static readonly int Cone; //Field offset: 0x8
	private static readonly int Colour; //Field offset: 0xC
	public Bounds[] where; //Field offset: 0x20
	private ParticleSystem dust; //Field offset: 0x28
	private Transform frame; //Field offset: 0x30
	private Transform head; //Field offset: 0x38
	private Light lamp; //Field offset: 0x40
	private float lookAgain; //Field offset: 0x48

	private static GillaLampDust() { }

	public GillaLampDust() { }

	private void Awake() { }

	private static void Dark() { }

	private void LateUpdate() { }

	private void OnDisable() { }

}

