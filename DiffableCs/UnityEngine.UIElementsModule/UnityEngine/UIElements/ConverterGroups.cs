namespace UnityEngine.UIElements;

public static class ConverterGroups
{
	private sealed class UIPathVisitor : PathVisitor
	{
		private DataBinding <binding>k__BackingField; //Field offset: 0xB8
		private BindingUpdateStage <direction>k__BackingField; //Field offset: 0xC0
		private BindingContext <bindingContext>k__BackingField; //Field offset: 0xC8
		private BindingResult <result>k__BackingField; //Field offset: 0x200

		public DataBinding binding
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public BindingContext bindingContext
		{
			 get { } //Length: 16
			 set { } //Length: 36
		}

		public BindingUpdateStage direction
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public BindingResult result
		{
			 get { } //Length: 16
			 set { } //Length: 28
		}

		public UIPathVisitor() { }

		public DataBinding get_binding() { }

		public BindingContext get_bindingContext() { }

		public BindingUpdateStage get_direction() { }

		public BindingResult get_result() { }

		public override void Reset() { }

		public void set_binding(DataBinding value) { }

		public void set_bindingContext(BindingContext value) { }

		public void set_direction(BindingUpdateStage value) { }

		public void set_result(BindingResult value) { }

		protected override void VisitPath(Property<TContainer, TContainer> property, ref TContainer container, ref TContainer value) { }

	}

	private static readonly ConverterGroup s_GlobalConverters; //Field offset: 0x0
	private static readonly Dictionary<string, ConverterGroup> s_BindingConverterGroups; //Field offset: 0x8

	private static ConverterGroups() { }

	public static bool TryConvert(ref TContainer source, out TValue destination) { }

}

