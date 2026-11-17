namespace UnityEngine.UIElements;

public class DropdownMenuAction : DropdownMenuItem
{
	internal class PropertyBag
	{
		[CompilerGenerated]
		[UnsafeValueType]
		public struct <m_Counters>e__FixedBuffer
		{
			public byte FixedElementField; //Field offset: 0x0

		}

		private class HotspotProperty
		{
			[CompilerGenerated]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public override bool IsReadOnly
			{
				[CompilerGenerated]
				 get { } //Length: 8
			}

			public override string Name
			{
				[CompilerGenerated]
				 get { } //Length: 8
			}

			public HotspotProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Vector2 GetValue(ref Cursor container) { }

			public override void SetValue(ref Cursor container, Vector2 value) { }

		}

		private class TextureProperty
		{
			[CompilerGenerated]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public override bool IsReadOnly
			{
				[CompilerGenerated]
				 get { } //Length: 8
			}

			public override string Name
			{
				[CompilerGenerated]
				 get { } //Length: 8
			}

			public TextureProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Texture2D GetValue(ref Cursor container) { }

			public override void SetValue(ref Cursor container, Texture2D value) { }

		}


		public PropertyBag() { }

	}

	[CompilerGenerated]
	private readonly string <name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Status <status>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private DropdownMenuEventInfo <eventInfo>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private object <userData>k__BackingField; //Field offset: 0x28
	private readonly Action<DropdownMenuAction> actionCallback; //Field offset: 0x30
	private readonly Func<DropdownMenuAction, Status> actionStatusCallback; //Field offset: 0x38

	private DropdownMenuEventInfo eventInfo
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private Status status
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private object userData
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DropdownMenuAction(string actionName, Action<DropdownMenuAction> actionCallback, Func<DropdownMenuAction, Status> actionStatusCallback, object userData = null) { }

	[CompilerGenerated]
	private void set_eventInfo(DropdownMenuEventInfo value) { }

	[CompilerGenerated]
	private void set_status(Status value) { }

	[CompilerGenerated]
	private void set_userData(object value) { }

	public void UpdateActionStatus(DropdownMenuEventInfo eventInfo) { }

}

