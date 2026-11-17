namespace UnityEngine.UIElements;

internal class SetValueVisitor`1 : PathVisitor
{
	private class ScrollerSlider : Slider
	{

		public ScrollerSlider(float start, float end, SliderDirection direction, float pageSize) { }

		internal override float SliderNormalizeValue(float currentValue, float lowerValue, float higherValue) { }

	}

	public static readonly ObjectPool<SetValueVisitor<TSrcValue>> Pool; //Field offset: 0x0
	public TSrcValue Value; //Field offset: 0x0
	[CompilerGenerated]
	private ConverterGroup <group>k__BackingField; //Field offset: 0x0

	public ConverterGroup group
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static SetValueVisitor`1() { }

	public SetValueVisitor`1() { }

	[CompilerGenerated]
	public ConverterGroup get_group() { }

	public override void Reset() { }

	[CompilerGenerated]
	public void set_group(ConverterGroup value) { }

	protected override void VisitPath(Property<TContainer, TValue> property, ref TContainer container, ref TValue value) { }

}

