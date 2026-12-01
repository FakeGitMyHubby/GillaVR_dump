namespace Photon.Voice;

public class LocalVoiceFramed`1 : LocalVoice
{
	private Framer<B> framer; //Field offset: 0x0
	private int preProcessorsCnt; //Field offset: 0x0
	private List<IProcessor<B>> processors; //Field offset: 0x0
	private bool dataEncodeThreadStarted; //Field offset: 0x0
	private Queue<B[]> pushDataQueue; //Field offset: 0x0
	private AutoResetEvent pushDataQueueReady; //Field offset: 0x0
	private int <OptimalSourceFrameSize>k__BackingField; //Field offset: 0x0
	private ObjectFactory<B[], int> bufferFactory; //Field offset: 0x0
	private int framesSkippedNextLog; //Field offset: 0x0
	private int framesSkipped; //Field offset: 0x0
	private bool exitThread; //Field offset: 0x0
	private int processNullFramesCnt; //Field offset: 0x0

	public ObjectFactory<B[], int> BufferFactory
	{
		 get { } //Length: 8
	}

	public int OptimalSourceFrameSize
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool PushDataAsyncReady
	{
		 get { } //Length: 256
	}

	internal LocalVoiceFramed`1(VoiceClient voiceClient, byte id, VoiceInfo voiceInfo, int inSampleRate, int channelId, VoiceCreateOptions opt) { }

	public void AddPostProcessor(IProcessor<B>[] processors) { }

	public void AddPreProcessor(IProcessor<B>[] processors) { }

	public void ClearProcessors() { }

	public override void Dispose() { }

	public ObjectFactory<B[], int> get_BufferFactory() { }

	public int get_OptimalSourceFrameSize() { }

	public bool get_PushDataAsyncReady() { }

	protected B[] processFrame(B[] buf, int p0, int p1) { }

	public void PushData(B[] buf) { }

	public void PushDataAsync(B[] buf) { }

	private void PushDataAsyncThread() { }

	public void RemoveProcessor(IProcessor<B>[] processors) { }

	private void set_OptimalSourceFrameSize(int value) { }

}

