namespace UnityEngine.UIElements;

internal class BindingUpdater
{
	private sealed class CastDataSourceVisitor : ConcreteTypeVisitor
	{
		private DataBinding <Binding>k__BackingField; //Field offset: 0x10
		private BindingContext <bindingContext>k__BackingField; //Field offset: 0x18
		private BindingResult <result>k__BackingField; //Field offset: 0x150

		public DataBinding Binding
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public BindingContext bindingContext
		{
			 get { } //Length: 16
			 set { } //Length: 36
		}

		public BindingResult result
		{
			 get { } //Length: 12
			 set { } //Length: 24
		}

		public CastDataSourceVisitor() { }

		public DataBinding get_Binding() { }

		public BindingContext get_bindingContext() { }

		public BindingResult get_result() { }

		public void Reset() { }

		public void set_Binding(DataBinding value) { }

		public void set_bindingContext(BindingContext value) { }

		public void set_result(BindingResult value) { }

		protected override void VisitContainer(ref TResult container) { }

	}

	internal class PropertyBag
	{
		internal class PropertyBag
		{
			internal class PropertyBag
			{
				private class KeywordProperty
				{
					private readonly string <Name>k__BackingField; //Field offset: 0x18
					private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

					public override bool IsReadOnly
					{
						 get { } //Length: 8
					}

					public override string Name
					{
						 get { } //Length: 8
					}

					public KeywordProperty() { }

					public override bool get_IsReadOnly() { }

					public override string get_Name() { }

					public override BackgroundPositionKeyword GetValue(ref BackgroundPosition container) { }

					public override void SetValue(ref BackgroundPosition container, BackgroundPositionKeyword value) { }

				}

				internal class TextureInfo
				{
					public static readonly LinkedPool<TextureInfo> pool; //Field offset: 0x0
					public DynamicAtlasPage page; //Field offset: 0x18
					public int counter; //Field offset: 0x20
					public Alloc2D alloc; //Field offset: 0x28
					public RectInt rect; //Field offset: 0x58

					private static TextureInfo() { }

					public TextureInfo() { }

					private static TextureInfo Create() { }

					private static void Reset(TextureInfo info) { }

				}


				public PropertyBag() { }

			}

			private class XProperty
			{
				private readonly string <Name>k__BackingField; //Field offset: 0x18
				private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

				public override bool IsReadOnly
				{
					 get { } //Length: 8
				}

				public override string Name
				{
					 get { } //Length: 8
				}

				public XProperty() { }

				public override bool get_IsReadOnly() { }

				public override string get_Name() { }

				public override Repeat GetValue(ref BackgroundRepeat container) { }

				public override void SetValue(ref BackgroundRepeat container, Repeat value) { }

			}


			public PropertyBag() { }

		}

		private class SizeTypeProperty
		{
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public override bool IsReadOnly
			{
				 get { } //Length: 8
			}

			public override string Name
			{
				 get { } //Length: 8
			}

			public SizeTypeProperty() { }

			public override bool get_IsReadOnly() { }

			public override string get_Name() { }

			public override BackgroundSizeType GetValue(ref BackgroundSize container) { }

			public override void SetValue(ref BackgroundSize container, BackgroundSizeType value) { }

		}

		private class XProperty
		{
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public override bool IsReadOnly
			{
				 get { } //Length: 8
			}

			public override string Name
			{
				 get { } //Length: 8
			}

			public XProperty() { }

			public override bool get_IsReadOnly() { }

			public override string get_Name() { }

			public override Length GetValue(ref BackgroundSize container) { }

			public override void SetValue(ref BackgroundSize container, Length value) { }

		}


		public PropertyBag() { }

	}

	private static readonly CastDataSourceVisitor s_VisitDataSourceAsRootVisitor; //Field offset: 0x0
	private static readonly UIPathVisitor s_VisitDataSourceAtPathVisitor; //Field offset: 0x8

	private static BindingUpdater() { }

	public BindingUpdater() { }

	internal static string GetExtractValueErrorString(VisitReturnCode returnCode, object target, in PropertyPath path) { }

	internal static string GetRootDataSourceError(object target) { }

	internal static string GetVisitationErrorString(VisitReturnCode returnCode, in BindingContext context) { }

	public bool ShouldProcessBindingAtStage(Binding bindingObject, BindingUpdateStage stage, bool versionChanged, bool dirty) { }

	private bool ShouldProcessBindingAtStage(CustomBinding customBinding, BindingUpdateStage stage, bool versionChanged, bool dirty) { }

	private static bool ShouldProcessBindingAtStage(DataBinding dataBinding, BindingUpdateStage stage, bool versionChanged, bool dirty) { }

	private static BindingResult TryUpdateUIWithNonContainer(in BindingContext context, DataBinding binding, object value) { }

	private BindingResult UpdateDataSource(in BindingContext context, DataBinding dataBinding) { }

	private BindingResult UpdateDataSource(in BindingContext context, CustomBinding customBinding) { }

	public BindingResult UpdateSource(in BindingContext context, Binding bindingObject) { }

	private BindingResult UpdateUI(in BindingContext context, CustomBinding customBinding) { }

	public BindingResult UpdateUI(in BindingContext context, Binding bindingObject) { }

	private BindingResult UpdateUI(in BindingContext context, DataBinding dataBinding) { }

	private static ValueTuple<bool, VisitReturnCode, VisitReturnCode, BindingResult> VisitAtPath(DataBinding dataBinding, BindingUpdateStage direction, ref TResult container, in PropertyPath path, in BindingContext context) { }

	private static ValueTuple<bool, VisitReturnCode, BindingResult> VisitRoot(DataBinding dataBinding, ref object container, in BindingContext context) { }

}

