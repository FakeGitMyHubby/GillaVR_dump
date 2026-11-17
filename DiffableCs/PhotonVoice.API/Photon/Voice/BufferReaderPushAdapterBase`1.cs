namespace Photon.Voice;

public abstract class BufferReaderPushAdapterBase`1 : IEnumerator<IThreadPoolWorkItem>
{
	protected IDataReader<T> reader; //Field offset: 0x0

	public BufferReaderPushAdapterBase`1(IDataReader<T> reader) { }

	public void Dispose() { }

	public abstract void Service(LocalVoice localVoice) { }

}

