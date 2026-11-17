namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/UploadHandler/UploadHandlerRaw.h")]
public sealed class UploadHandlerRaw : UploadHandler
{
	private NativeArray<byte> m_Payload; //Field offset: 0x18

	public UploadHandlerRaw(byte[] data) { }

	public UploadHandlerRaw(NativeArray<byte> data, bool transferOwnership) { }

	private static nint Create(UploadHandlerRaw self, byte* data, int dataLength) { }

	public override void Dispose() { }

}

