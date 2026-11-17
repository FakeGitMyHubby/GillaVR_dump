namespace UnityEngine.Rendering.Universal;

internal sealed class StpHistory : CameraHistoryItem
{
	private HistoryContext[] m_historyContexts; //Field offset: 0x20

	public StpHistory() { }

	internal HistoryContext GetHistoryContext(int eyeIndex) { }

	public override void OnCreate(BufferedRTHandleSystem owner, uint typeId) { }

	public override void Reset() { }

	internal bool Update(UniversalCameraData cameraData) { }

}

