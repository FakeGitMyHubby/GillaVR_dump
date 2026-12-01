namespace UnityEngine.UIElements;

public class DropdownMenuAction : DropdownMenuItem
{
	internal class PropertyBag
	{
		public struct <m_Counters>e__FixedBuffer
		{
			public byte FixedElementField; //Field offset: 0x0

		}

		private class HotspotProperty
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

			public HotspotProperty() { }

			public override bool get_IsReadOnly() { }

			public override string get_Name() { }

			public override Vector2 GetValue(ref Cursor container) { }

			public override void SetValue(ref Cursor container, Vector2 value) { }

		}

		private class TextureProperty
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

			public TextureProperty() { }

			public override bool get_IsReadOnly() { }

			public override string get_Name() { }

			public override Texture2D GetValue(ref Cursor container) { }

			public override void SetValue(ref Cursor container, Texture2D value) { }

		}


		public PropertyBag() { }

	}

	private readonly string <name>k__BackingField; //Field offset: 0x10
	private Status <status>k__BackingField; //Field offset: 0x18
	private DropdownMenuEventInfo <eventInfo>k__BackingField; //Field offset: 0x20
	private object <userData>k__BackingField; //Field offset: 0x28
	private readonly Action<DropdownMenuAction> actionCallback; //Field offset: 0x30
	private readonly Func<DropdownMenuAction, Status> actionStatusCallback; //Field offset: 0x38

	private DropdownMenuEventInfo eventInfo
	{
		 set { } //Length: 8
	}

	private Status status
	{
		 set { } //Length: 8
	}

	private object userData
	{
		 set { } //Length: 8
	}

	public DropdownMenuAction(string actionName, Action<DropdownMenuAction> actionCallback, Func<DropdownMenuAction, Status> actionStatusCallback, object userData = null) { }

	private void set_eventInfo(DropdownMenuEventInfo value) { }

	private void set_status(Status value) { }

	private void set_userData(object value) { }

	public void UpdateActionStatus(DropdownMenuEventInfo eventInfo) { }

}

