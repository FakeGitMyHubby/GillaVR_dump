namespace UnityEngine.Experimental.Audio;

[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioSampleProvider.bindings.h")]
[StaticAccessor("AudioSampleProviderBindings", 2)]
public class AudioSampleProvider
{
	public delegate PCMSetPositionCallback
	{

		public PCMSetPositionCallback(object object, nint method) { }

		public virtual void Invoke(int position) { }

	}

	[CompilerGenerated]
	private SampleFramesHandler sampleFramesAvailable; //Field offset: 0x10
	[CompilerGenerated]
	private SampleFramesHandler sampleFramesOverflow; //Field offset: 0x18

	[RequiredByNativeCode]
	private void InvokeSampleFramesAvailable(int sampleFrameCount) { }

	[RequiredByNativeCode]
	private void InvokeSampleFramesOverflow(int droppedSampleFrameCount) { }

}

