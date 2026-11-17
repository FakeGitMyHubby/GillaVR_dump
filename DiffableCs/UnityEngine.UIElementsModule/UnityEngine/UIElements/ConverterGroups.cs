namespace UnityEngine.UIElements;

public static class ConverterGroups
{
	private sealed class UIPathVisitor : PathVisitor
	{
		[CompilerGenerated]
		private DataBinding <binding>k__BackingField; //Field offset: 0xB8
		[CompilerGenerated]
		private BindingUpdateStage <direction>k__BackingField; //Field offset: 0xC0
		[CompilerGenerated]
		private BindingContext <bindingContext>k__BackingField; //Field offset: 0xC8
		[CompilerGenerated]
		private BindingResult <result>k__BackingField; //Field offset: 0x200

		public DataBinding binding
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public BindingContext bindingContext
		{
			[CompilerGenerated]
			 get { } //Length: 16
			[CompilerGenerated]
			 set { } //Length: 36
		}

		public BindingUpdateStage direction
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public BindingResult result
		{
			[CompilerGenerated]
			 get { } //Length: 16
			[CompilerGenerated]
			 set { } //Length: 28
		}

		public UIPathVisitor() { }

		[CompilerGenerated]
		public DataBinding get_binding() { }

		[CompilerGenerated]
		public BindingContext get_bindingContext() { }

		[CompilerGenerated]
		public BindingUpdateStage get_direction() { }

		[CompilerGenerated]
		public BindingResult get_result() { }

		public override void Reset() { }

		[CompilerGenerated]
		public void set_binding(DataBinding value) { }

		[CompilerGenerated]
		public void set_bindingContext(BindingContext value) { }

		[CompilerGenerated]
		public void set_direction(BindingUpdateStage value) { }

		[CompilerGenerated]
		public void set_result(BindingResult value) { }

		protected override void VisitPath(Property<TContainer, TValue> property, ref TContainer container, ref TValue value) { }

	}

	private static readonly ConverterGroup s_GlobalConverters; //Field offset: 0x0
	private static readonly Dictionary<string, ConverterGroup> s_BindingConverterGroups; //Field offset: 0x8

	private static ConverterGroups() { }

	public static bool TryConvert(ref TSource source, out TDestination destination) { }

}

