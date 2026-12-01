//Type is in global namespace

public class DismemberGroup : MonoBehaviour
{
	public Dismemberment[] copies; //Field offset: 0x20
	public float flingSpeed; //Field offset: 0x28
	public float tearHaptic; //Field offset: 0x2C
	public float tearHapticSeconds; //Field offset: 0x30

	public DismemberGroup() { }

	private void Buzz(XRNode node) { }

	public void Drop(ApePart part) { }

	public bool IsTorn(ApePart part) { }

	public void ResetAll() { }

	public void Saw(ApePart part, Along along) { }

	public bool SawReady(ApePart part, Along along) { }

	public void Tear(ApePart part) { }

}

