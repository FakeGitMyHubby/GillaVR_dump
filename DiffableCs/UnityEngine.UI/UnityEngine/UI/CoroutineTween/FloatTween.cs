namespace UnityEngine.UI.CoroutineTween;

internal struct FloatTween : IEnumerable<TSource>
{
	public class ColorTweenCallback
	{

		public ColorTweenCallback() { }

	}

	private FloatTweenCallback m_Target; //Field offset: 0x0
	private float m_StartValue; //Field offset: 0x8
	private float m_TargetValue; //Field offset: 0xC
	private float m_Duration; //Field offset: 0x10
	private bool m_IgnoreTimeScale; //Field offset: 0x14

	public float duration
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool ignoreTimeScale
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float startValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float targetValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public void AddOnChangedCallback(UnityAction<float> callback) { }

	public float get_duration() { }

	public bool get_ignoreTimeScale() { }

	public float get_startValue() { }

	public float get_targetValue() { }

	public float GetDuration() { }

	public bool GetIgnoreTimescale() { }

	public void set_duration(float value) { }

	public void set_ignoreTimeScale(bool value) { }

	public void set_startValue(float value) { }

	public void set_targetValue(float value) { }

	public void TweenValue(float floatPercentage) { }

	public bool ValidTarget() { }

}

