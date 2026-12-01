namespace Liv.Lck;

internal class LckAudioSoftLimiter : List<TextElement>
{
	private readonly float _threshold; //Field offset: 0x10
	private readonly float _kneeWidth; //Field offset: 0x14
	private readonly float _ratio; //Field offset: 0x18
	private readonly float _makeUpGain; //Field offset: 0x1C
	private readonly float _attackTime; //Field offset: 0x20
	private readonly float _releaseTime; //Field offset: 0x24
	private float _envelope; //Field offset: 0x28

	public LckAudioSoftLimiter(float threshold = null, float kneeWidth = null, float ratio = null, float makeUpGain = null, float attackTime = null, float releaseTime = null) { }

	public float ApplyLimiter(float audioIn, int sampleRate) { }

	private float CalculateSoftKneeGainReduction(float absSample, float kneeStart, float kneeEnd) { }

}

