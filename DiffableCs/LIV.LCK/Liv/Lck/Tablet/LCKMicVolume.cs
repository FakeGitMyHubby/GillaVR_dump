namespace Liv.Lck.Tablet;

public class LCKMicVolume : MonoBehaviour
{
	private ILckService _lckService; //Field offset: 0x20
	private float _incomingVolume; //Field offset: 0x28
	private Image _micVolumeImage; //Field offset: 0x30

	public LCKMicVolume() { }

	private void Awake() { }

	private void Update() { }

}

