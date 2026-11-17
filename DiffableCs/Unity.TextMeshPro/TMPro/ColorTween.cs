namespace TMPro;

internal struct ColorTween : Func<StyleSelector, string>
{
	public enum AnchorPositions : int
	{
		TopLeft = null,
		Top = null,
		TopRight = null,
		Left = null,
		Center = null,
		Right = null,
		BottomLeft = null,
		Bottom = null,
		BottomRight = null,
		BaseLine = null,
		None = null,
	}

	public enum ColorTweenMode : int
	{
		All = null,
		RGB = null,
		Alpha = null,
	}

	private ColorTweenCallback m_Target; //Field offset: 0x0
	private Color m_StartColor; //Field offset: 0x8
	private Color m_TargetColor; //Field offset: 0x18
	private ColorTweenMode m_TweenMode; //Field offset: 0x28
	private float m_Duration; //Field offset: 0x2C
	private bool m_IgnoreTimeScale; //Field offset: 0x30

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

	public Color startColor
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Color targetColor
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public ColorTweenMode tweenMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public void AddOnChangedCallback(UnityAction<Color> callback) { }

	public float get_duration() { }

	public bool get_ignoreTimeScale() { }

	public Color get_startColor() { }

	public Color get_targetColor() { }

	public ColorTweenMode get_tweenMode() { }

	public float GetDuration() { }

	public bool GetIgnoreTimescale() { }

	public void set_duration(float value) { }

	public void set_ignoreTimeScale(bool value) { }

	public void set_startColor(Color value) { }

	public void set_targetColor(Color value) { }

	public void set_tweenMode(ColorTweenMode value) { }

	public void TweenValue(float floatPercentage) { }

	public bool ValidTarget() { }

}

