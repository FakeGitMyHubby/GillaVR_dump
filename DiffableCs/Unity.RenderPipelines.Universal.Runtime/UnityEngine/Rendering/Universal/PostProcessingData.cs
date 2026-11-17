namespace UnityEngine.Rendering.Universal;

public struct PostProcessingData
{
	private ContextContainer frameData; //Field offset: 0x0

	public ColorGradingMode gradingMode
	{
		 get { } //Length: 92
	}

	public int lutSize
	{
		 get { } //Length: 92
	}

	public bool supportDataDrivenLensFlare
	{
		 get { } //Length: 92
	}

	public bool supportScreenSpaceLensFlare
	{
		 get { } //Length: 92
	}

	internal UniversalPostProcessingData universalPostProcessingData
	{
		 get { } //Length: 80
	}

	public bool useFastSRGBLinearConversion
	{
		 get { } //Length: 92
	}

	internal PostProcessingData(ContextContainer frameData) { }

	public ColorGradingMode get_gradingMode() { }

	public int get_lutSize() { }

	public bool get_supportDataDrivenLensFlare() { }

	public bool get_supportScreenSpaceLensFlare() { }

	internal UniversalPostProcessingData get_universalPostProcessingData() { }

	public bool get_useFastSRGBLinearConversion() { }

}

