namespace UnityEngine.UIElements;

internal static class UIElementsInitialization
{
	internal class PropertyBag
	{
		private class BlurRadiusProperty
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

			public BlurRadiusProperty() { }

			public override bool get_IsReadOnly() { }

			public override string get_Name() { }

			public override float GetValue(ref TextShadow container) { }

			public override void SetValue(ref TextShadow container, float value) { }

		}

		private class OffsetProperty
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

			public OffsetProperty() { }

			public override bool get_IsReadOnly() { }

			public override string get_Name() { }

			public override Vector2 GetValue(ref TextShadow container) { }

			public override void SetValue(ref TextShadow container, Vector2 value) { }

		}

		internal class PropertyBag
		{
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

				internal ManagedJobData <.cctor>b__25_0() { }

				internal void <.cctor>b__25_1(ManagedJobData inst) { }

				internal List<Material> <.cctor>b__25_2() { }

				internal void <.cctor>b__25_3(List<Material> list) { }

				internal List<GlyphRenderMode> <.cctor>b__25_4() { }

				internal void <.cctor>b__25_5(List<GlyphRenderMode> list) { }

				internal List<NativeSlice<Vertex>> <.cctor>b__25_6() { }

				internal void <.cctor>b__25_7(List<NativeSlice<Vertex>> list) { }

				internal List<NativeSlice<ushort>> <.cctor>b__25_8() { }

				internal void <.cctor>b__25_9(List<NativeSlice<ushort>> list) { }

			}

			private class MinSizeProperty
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

				public MinSizeProperty() { }

				public override bool get_IsReadOnly() { }

				public override string get_Name() { }

				public override Length GetValue(ref TextAutoSize container) { }

				public override void SetValue(ref TextAutoSize container, Length value) { }

			}

			private class ModeProperty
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

				public ModeProperty() { }

				public override bool get_IsReadOnly() { }

				public override string get_Name() { }

				public override TextAutoSizeMode GetValue(ref TextAutoSize container) { }

				public override void SetValue(ref TextAutoSize container, TextAutoSizeMode value) { }

			}


			public PropertyBag() { }

		}


		public PropertyBag() { }

	}

	private static readonly ProfilerMarker s_InitializeUIElementsManagedMarker; //Field offset: 0x0

	private static UIElementsInitialization() { }

	public static void InitializeUIElementsManaged() { }

	internal static void RegisterBuiltInPropertyBags() { }

	private static void RegisterConverters() { }

}

