namespace UnityEngine.UIElements;

internal class SetValueVisitor`1 : PathVisitor
{
	private class ScrollerSlider : Slider
	{

		public ScrollerSlider(float start, float end, SliderDirection direction, float pageSize) { }

		internal override float SliderNormalizeValue(float currentValue, float lowerValue, float higherValue) { }

	}

	public static readonly ObjectPool<SetValueVisitor<TValue>> Pool; //Field offset: 0x0
	public TValue Value; //Field offset: 0x0
	private ConverterGroup <group>k__BackingField; //Field offset: 0x0

	public ConverterGroup group
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static SetValueVisitor`1() { }

	public SetValueVisitor`1() { }

	public ConverterGroup get_group() { }

	public override void Reset() { }

	public void set_group(ConverterGroup value) { }

	protected override void VisitPath(Property<T, T> property, ref T container, ref T value) { }

}

