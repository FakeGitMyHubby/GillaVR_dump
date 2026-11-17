namespace UnityEngine.InputSystem.HID;

internal static class HIDParser
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public HIDLayoutBuilder layout; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal InputControlLayout <OnFindLayoutForDevice>b__0() { }

	}

	private struct HIDItemStateLocal
	{
		public Nullable<int> usage; //Field offset: 0x0
		public Nullable<int> usageMinimum; //Field offset: 0x8
		public Nullable<int> usageMaximum; //Field offset: 0x10
		public Nullable<int> designatorIndex; //Field offset: 0x18
		public Nullable<int> designatorMinimum; //Field offset: 0x20
		public Nullable<int> designatorMaximum; //Field offset: 0x28
		public Nullable<int> stringIndex; //Field offset: 0x30
		public Nullable<int> stringMinimum; //Field offset: 0x38
		public Nullable<int> stringMaximum; //Field offset: 0x40
		public List<int> usageList; //Field offset: 0x48

		public int GetUsage(int index) { }

		public static void Reset(ref HIDItemStateLocal state) { }

		public void SetUsage(int value) { }

	}

	private enum HIDItemTypeAndTag : int
	{
		Input = null,
		Output = null,
		Feature = null,
		Collection = null,
		EndCollection = null,
		UsagePage = null,
		LogicalMinimum = null,
		LogicalMaximum = null,
		PhysicalMinimum = null,
		PhysicalMaximum = null,
		UnitExponent = null,
		Unit = null,
		ReportSize = null,
		ReportID = null,
		ReportCount = null,
		Push = null,
		Pop = null,
		Usage = null,
		UsageMinimum = null,
		UsageMaximum = null,
		DesignatorIndex = null,
		DesignatorMinimum = null,
		DesignatorMaximum = null,
		StringIndex = null,
		StringMinimum = null,
		StringMaximum = null,
		Delimiter = null,
	}

	private struct HIDReportData
	{
		public int reportId; //Field offset: 0x0
		public HIDReportType reportType; //Field offset: 0x4
		public int currentBitOffset; //Field offset: 0x8

		public static int FindOrAddReport(Nullable<int> reportId, HIDReportType reportType, List<HIDReportData> reports) { }

	}


	public static bool ParseReportDescriptor(byte[] buffer, ref HIDDeviceDescriptor deviceDescriptor) { }

	public static bool ParseReportDescriptor(byte* bufferPtr, int bufferLength, ref HIDDeviceDescriptor deviceDescriptor) { }

	private static int ReadData(int itemSize, byte* currentPtr, byte* endPtr) { }

}

