namespace UnityEngine.UIElements;

public class Slider
{
	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x8
	public static readonly string inputUssClassName; //Field offset: 0x10

	private static Slider() { }

	public Slider(float start, float end, SliderDirection direction = null, float pageSize = null) { }

	public Slider(string label, float start = null, float end = null, SliderDirection direction = null, float pageSize = null) { }

	public override void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, float startValue) { }

	internal override void ComputeValueFromKey(SliderKey<float> sliderKey, bool isShift) { }

	internal override float ParseStringToValue(string previousValue, string newValue) { }

	internal override float SliderLerpUnclamped(float a, float b, float interpolant) { }

	internal override float SliderNormalizeValue(float currentValue, float lowerValue, float higherValue) { }

	internal override float SliderRange() { }

}

