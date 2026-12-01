namespace UnityEngine.Experimental.Audio;

public class AudioSampleProvider
{
	public delegate PCMSetPositionCallback
	{

		public PCMSetPositionCallback(object object, nint method) { }

		public virtual void Invoke(int position) { }

	}

	private SampleFramesHandler sampleFramesAvailable; //Field offset: 0x10
	private SampleFramesHandler sampleFramesOverflow; //Field offset: 0x18

	private void InvokeSampleFramesAvailable(int sampleFrameCount) { }

	private void InvokeSampleFramesOverflow(int droppedSampleFrameCount) { }

}

