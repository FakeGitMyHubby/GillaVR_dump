namespace Photon.Voice;

public class LocalVoiceFramed`1 : LocalVoice
{
	private Framer<T> framer; //Field offset: 0x0
	private int preProcessorsCnt; //Field offset: 0x0
	private List<IProcessor<T>> processors; //Field offset: 0x0
	private bool dataEncodeThreadStarted; //Field offset: 0x0
	private Queue<T[]> pushDataQueue; //Field offset: 0x0
	private AutoResetEvent pushDataQueueReady; //Field offset: 0x0
	[CompilerGenerated]
	private int <OptimalSourceFrameSize>k__BackingField; //Field offset: 0x0
	private ObjectFactory<T[], int> bufferFactory; //Field offset: 0x0
	private int framesSkippedNextLog; //Field offset: 0x0
	private int framesSkipped; //Field offset: 0x0
	private bool exitThread; //Field offset: 0x0
	private int processNullFramesCnt; //Field offset: 0x0

	public ObjectFactory<T[], int> BufferFactory
	{
		 get { } //Length: 8
	}

	public int OptimalSourceFrameSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool PushDataAsyncReady
	{
		 get { } //Length: 256
	}

	internal LocalVoiceFramed`1(VoiceClient voiceClient, byte id, VoiceInfo voiceInfo, int inSampleRate, int channelId, VoiceCreateOptions opt) { }

	public void AddPostProcessor(IProcessor<T>[] processors) { }

	public void AddPreProcessor(IProcessor<T>[] processors) { }

	public void ClearProcessors() { }

	public override void Dispose() { }

	public ObjectFactory<T[], int> get_BufferFactory() { }

	[CompilerGenerated]
	public int get_OptimalSourceFrameSize() { }

	public bool get_PushDataAsyncReady() { }

	protected T[] processFrame(T[] buf, int p0, int p1) { }

	public void PushData(T[] buf) { }

	public void PushDataAsync(T[] buf) { }

	private void PushDataAsyncThread() { }

	public void RemoveProcessor(IProcessor<T>[] processors) { }

	[CompilerGenerated]
	private void set_OptimalSourceFrameSize(int value) { }

}

