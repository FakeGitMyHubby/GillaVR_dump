namespace UnityEngine.InputSystem.HID;

public static class HIDSupport
{
	private struct HIDItemStateGlobal
	{
		public Nullable<int> usagePage; //Field offset: 0x0
		public Nullable<int> logicalMinimum; //Field offset: 0x8
		public Nullable<int> logicalMaximum; //Field offset: 0x10
		public Nullable<int> physicalMinimum; //Field offset: 0x18
		public Nullable<int> physicalMaximum; //Field offset: 0x20
		public Nullable<int> unitExponent; //Field offset: 0x28
		public Nullable<int> unit; //Field offset: 0x30
		public Nullable<int> reportSize; //Field offset: 0x38
		public Nullable<int> reportCount; //Field offset: 0x40
		public Nullable<int> reportId; //Field offset: 0x48

		public int GetPhysicalMax() { }

		public int GetPhysicalMin() { }

		public UsagePage GetUsagePage(int index, ref HIDItemStateLocal localItemState) { }

	}

	private static HIDPageUsage[] s_SupportedHIDUsages; //Field offset: 0x0

	public static ReadOnlyArray<HIDPageUsage> supportedHIDUsages
	{
		 get { } //Length: 96
		 set { } //Length: 568
	}

	public static ReadOnlyArray<HIDPageUsage> get_supportedHIDUsages() { }

	internal static void Initialize() { }

	public static void set_supportedHIDUsages(ReadOnlyArray<HIDPageUsage> value) { }

}

