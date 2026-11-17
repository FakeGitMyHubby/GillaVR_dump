namespace Liv.Lck;

public class LckMonitorWithRawImage : LckMonitor
{
	[SerializeField]
	private RawImage _monitorImage; //Field offset: 0x30
	[SerializeField]
	private bool _correctImageSize; //Field offset: 0x38

	public LckMonitorWithRawImage() { }

	private void OnDisable() { }

	public override void SetRenderTexture(RenderTexture renderTexture) { }

}

