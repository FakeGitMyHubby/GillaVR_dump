namespace UnityEngine.UIElements;

public class Scroller : VisualElement
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<VisualElement> <>9__207_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ReadSingleLineHeight>b__207_0(VisualElement x) { }

	}

	internal static readonly BindingId valueProperty; //Field offset: 0x0
	internal static readonly BindingId lowValueProperty; //Field offset: 0x98
	internal static readonly BindingId highValueProperty; //Field offset: 0x130
	internal static readonly BindingId directionProperty; //Field offset: 0x1C8
	public static readonly string ussClassName; //Field offset: 0x260
	public static readonly string horizontalVariantUssClassName; //Field offset: 0x268
	public static readonly string verticalVariantUssClassName; //Field offset: 0x270
	public static readonly string sliderUssClassName; //Field offset: 0x278
	public static readonly string lowButtonUssClassName; //Field offset: 0x280
	public static readonly string highButtonUssClassName; //Field offset: 0x288
	private Action<float> valueChanged; //Field offset: 0x1B0
	private readonly Slider <slider>k__BackingField; //Field offset: 0x1B8
	private readonly RepeatButton <lowButton>k__BackingField; //Field offset: 0x1C0
	private readonly RepeatButton <highButton>k__BackingField; //Field offset: 0x1C8

	public SliderDirection direction
	{
		 get { } //Length: 188
		 set { } //Length: 700
	}

	public RepeatButton highButton
	{
		 get { } //Length: 8
	}

	public float highValue
	{
		 get { } //Length: 72
		 set { } //Length: 296
	}

	public RepeatButton lowButton
	{
		 get { } //Length: 8
	}

	public float lowValue
	{
		 get { } //Length: 72
		 set { } //Length: 296
	}

	public Slider slider
	{
		 get { } //Length: 8
	}

	public float value
	{
		 get { } //Length: 32
		 set { } //Length: 308
	}

	private static Scroller() { }

	public Scroller(float lowValue, float highValue, Action<float> valueChanged, SliderDirection direction = null) { }

	public void Adjust(float factor) { }

	public SliderDirection get_direction() { }

	public RepeatButton get_highButton() { }

	public float get_highValue() { }

	public RepeatButton get_lowButton() { }

	public float get_lowValue() { }

	public Slider get_slider() { }

	public float get_value() { }

	private void OnSliderValueChange(ChangeEvent<float> evt) { }

	public void ScrollPageDown(float factor) { }

	public void ScrollPageDown() { }

	public void ScrollPageUp() { }

	public void ScrollPageUp(float factor) { }

	public void set_direction(SliderDirection value) { }

	public void set_highValue(float value) { }

	public void set_lowValue(float value) { }

	public void set_value(float value) { }

}

