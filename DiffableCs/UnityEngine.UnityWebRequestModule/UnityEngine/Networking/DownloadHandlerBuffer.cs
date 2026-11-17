namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/DownloadHandler/DownloadHandlerBuffer.h")]
public sealed class DownloadHandlerBuffer : DownloadHandler
{
	private NativeArray<byte> m_NativeData; //Field offset: 0x18

	public DownloadHandlerBuffer() { }

	private static nint Create(DownloadHandlerBuffer obj) { }

	public override void Dispose() { }

	protected override NativeArray<byte> GetNativeData() { }

	private void InternalCreateBuffer() { }

}

