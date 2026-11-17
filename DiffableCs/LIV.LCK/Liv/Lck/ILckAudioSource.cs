namespace Liv.Lck;

public interface ILckAudioSource
{
	public struct BufferCopyInfo
	{
		public static EventType eventType; //Field offset: 0x0
		private nint m_context; //Field offset: 0x0
		private uint m_src; //Field offset: 0x0
		private uint m_dst; //Field offset: 0x0
		private uint m_size; //Field offset: 0x0

		private static BufferCopyInfo() { }

		public BufferCopyInfo(nint ctx, uint src, uint dst, uint size) { }

	}


	public void DisableCapture() { }

	public void EnableCapture() { }

	public void GetAudioData(AudioDataCallbackDelegate callback) { }

	public bool IsCapturing() { }

}

