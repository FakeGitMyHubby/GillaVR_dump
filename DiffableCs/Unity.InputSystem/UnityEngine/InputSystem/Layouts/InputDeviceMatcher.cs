namespace UnityEngine.InputSystem.Layouts;

public struct InputDeviceMatcher : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<char, bool> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <With>b__12_0(char ch) { }

	}

	public struct Capability
	{
		public string path; //Field offset: 0x0
		public string value; //Field offset: 0x8

	}

	internal struct MatcherJson
	{
		private struct DeviceDescriptionJson
		{
			public string interface; //Field offset: 0x0
			public string type; //Field offset: 0x8
			public string product; //Field offset: 0x10
			public string serial; //Field offset: 0x18
			public string version; //Field offset: 0x20
			public string manufacturer; //Field offset: 0x28
			public string capabilities; //Field offset: 0x30

		}

		public string interface; //Field offset: 0x0
		public string[] interfaces; //Field offset: 0x8
		public string deviceClass; //Field offset: 0x10
		public string[] deviceClasses; //Field offset: 0x18
		public string manufacturer; //Field offset: 0x20
		public string manufacturerContains; //Field offset: 0x28
		public string[] manufacturers; //Field offset: 0x30
		public string product; //Field offset: 0x38
		public string[] products; //Field offset: 0x40
		public string version; //Field offset: 0x48
		public string[] versions; //Field offset: 0x50
		public Capability[] capabilities; //Field offset: 0x58

		public static MatcherJson FromMatcher(InputDeviceMatcher matcher) { }

		public InputDeviceMatcher ToMatcher() { }

	}

	private static readonly InternedString kInterfaceKey; //Field offset: 0x0
	private static readonly InternedString kDeviceClassKey; //Field offset: 0x10
	private static readonly InternedString kManufacturerKey; //Field offset: 0x20
	private static readonly InternedString kManufacturerContainsKey; //Field offset: 0x30
	private static readonly InternedString kProductKey; //Field offset: 0x40
	private static readonly InternedString kVersionKey; //Field offset: 0x50
	private KeyValuePair<InternedString, object>[] m_Patterns; //Field offset: 0x0

	public bool empty
	{
		 get { } //Length: 16
	}

	public IEnumerable<KeyValuePair<string, object>> patterns
	{
		[IteratorStateMachine(typeof(<get_patterns>d__4))]
		 get { } //Length: 128
	}

	private static InputDeviceMatcher() { }

	public override bool Equals(object obj) { }

	public bool Equals(InputDeviceMatcher other) { }

	public static InputDeviceMatcher FromDeviceDescription(InputDeviceDescription deviceDescription) { }

	public bool get_empty() { }

	[IteratorStateMachine(typeof(<get_patterns>d__4))]
	public IEnumerable<KeyValuePair<string, object>> get_patterns() { }

	public override int GetHashCode() { }

	private static int GetNumPropertiesIn(InputDeviceDescription description) { }

	public float MatchPercentage(InputDeviceDescription deviceDescription) { }

	private static bool MatchSingleProperty(object pattern, string value) { }

	private static bool MatchSinglePropertyContains(object pattern, string value) { }

	public static bool op_Equality(InputDeviceMatcher left, InputDeviceMatcher right) { }

	public static bool op_Inequality(InputDeviceMatcher left, InputDeviceMatcher right) { }

	public override string ToString() { }

	private InputDeviceMatcher With(InternedString key, object value, bool supportRegex = null) { }

	public InputDeviceMatcher WithCapability(string path, TValue value) { }

	public InputDeviceMatcher WithDeviceClass(string pattern, bool supportRegex = null) { }

	public InputDeviceMatcher WithInterface(string pattern, bool supportRegex = null) { }

	public InputDeviceMatcher WithManufacturer(string pattern, bool supportRegex = null) { }

	public InputDeviceMatcher WithManufacturerContains(string noRegExPattern) { }

	public InputDeviceMatcher WithProduct(string pattern, bool supportRegex = null) { }

	public InputDeviceMatcher WithVersion(string pattern, bool supportRegex = null) { }

}

