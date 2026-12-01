namespace UnityEngine.InputSystem.Layouts;

public class InputControlLayout
{
	private sealed class <GetBaseLayouts>d__24 : IList<TContainer>, T, IList<TValue>, T, IList<IList<Vector2>>
	{
		private int <>1__state; //Field offset: 0x10
		private InternedString <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		private bool includeSelf; //Field offset: 0x2C
		public bool <>3__includeSelf; //Field offset: 0x2D
		private InternedString layout; //Field offset: 0x30
		public InternedString <>3__layout; //Field offset: 0x40
		public Collection <>4__this; //Field offset: 0x50
		public Collection <>3__<>4__this; //Field offset: 0x90

		private InternedString System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.Utilities.InternedString>.Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 92
		}

		public <GetBaseLayouts>d__24(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<InternedString> System.Collections.Generic.IEnumerable<UnityEngine.InputSystem.Utilities.InternedString>.GetEnumerator() { }

		private InternedString System.Collections.Generic.IEnumerator<UnityEngine.InputSystem.Utilities.InternedString>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public class Builder
	{
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<string, InternedString> <>9__14_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal InternedString <WithUsages>b__14_0(string x) { }

		}

		private string <name>k__BackingField; //Field offset: 0x10
		private string <displayName>k__BackingField; //Field offset: 0x18
		private Type <type>k__BackingField; //Field offset: 0x20
		private FourCC <stateFormat>k__BackingField; //Field offset: 0x28
		private int <stateSizeInBytes>k__BackingField; //Field offset: 0x2C
		private string m_ExtendsLayout; //Field offset: 0x30
		private Nullable<bool> <updateBeforeRender>k__BackingField; //Field offset: 0x38
		private int m_ControlCount; //Field offset: 0x3C
		private ControlItem[] m_Controls; //Field offset: 0x40

		public ReadOnlyArray<ControlItem> controls
		{
			 get { } //Length: 104
		}

		public string displayName
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public string extendsLayout
		{
			 get { } //Length: 8
			 set { } //Length: 56
		}

		public string name
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public FourCC stateFormat
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public int stateSizeInBytes
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Type type
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Nullable<bool> updateBeforeRender
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Builder() { }

		public ControlBuilder AddControl(string name) { }

		public InputControlLayout Build() { }

		public Builder Extend(string baseLayoutName) { }

		public ReadOnlyArray<ControlItem> get_controls() { }

		public string get_displayName() { }

		public string get_extendsLayout() { }

		public string get_name() { }

		public FourCC get_stateFormat() { }

		public int get_stateSizeInBytes() { }

		public Type get_type() { }

		public Nullable<bool> get_updateBeforeRender() { }

		public void set_displayName(string value) { }

		public void set_extendsLayout(string value) { }

		public void set_name(string value) { }

		public void set_stateFormat(FourCC value) { }

		public void set_stateSizeInBytes(int value) { }

		public void set_type(Type value) { }

		public void set_updateBeforeRender(Nullable<bool> value) { }

		public Builder WithDisplayName(string displayName) { }

		public Builder WithFormat(FourCC format) { }

		public Builder WithFormat(string format) { }

		public Builder WithName(string name) { }

		public Builder WithSizeInBytes(int sizeInBytes) { }

		public Builder WithType() { }

	}

	internal struct Cache
	{
		public Dictionary<InternedString, InputControlLayout> table; //Field offset: 0x0

		public void Clear() { }

		public InputControlLayout FindOrLoadLayout(string name, bool throwIfNotFound = null) { }

	}

	internal struct CacheRefInstance : T
	{
		public bool valid; //Field offset: 0x0

		public void Dispose() { }

	}

	internal struct Collection
	{
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<string, InternedString> <>9__24_0; //Field offset: 0x8
			public static Func<string, InternedString> <>9__24_1; //Field offset: 0x10
			public static Func<NamedValue, string> <>9__25_0; //Field offset: 0x18
			public static Func<NameAndParameters, string> <>9__25_1; //Field offset: 0x20
			public static Func<InternedString, string> <>9__25_2; //Field offset: 0x28
			public static Func<InternedString, string> <>9__25_3; //Field offset: 0x30

			private static <>c() { }

			public <>c() { }

			internal string <FromControlItems>b__25_0(NamedValue x) { }

			internal string <FromControlItems>b__25_1(NameAndParameters x) { }

			internal string <FromControlItems>b__25_2(InternedString x) { }

			internal string <FromControlItems>b__25_3(InternedString x) { }

			internal InternedString <ToLayout>b__24_0(string x) { }

			internal InternedString <ToLayout>b__24_1(string x) { }

		}

		public struct LayoutMatcher
		{
			public InternedString layoutName; //Field offset: 0x0
			public InputDeviceMatcher deviceMatcher; //Field offset: 0x10

		}

		public struct PrecompiledLayout
		{
			public Func<InputDevice> factoryMethod; //Field offset: 0x0
			public string metadata; //Field offset: 0x8

		}

		public const float kBaseScoreForNonGeneratedLayouts = null; //Field offset: 0x0
		public Dictionary<InternedString, Type> layoutTypes; //Field offset: 0x0
		public Dictionary<InternedString, string> layoutStrings; //Field offset: 0x8
		public Dictionary<InternedString, Func<InputControlLayout>> layoutBuilders; //Field offset: 0x10
		public Dictionary<InternedString, InternedString> baseLayoutTable; //Field offset: 0x18
		public Dictionary<InternedString, InternedString[]> layoutOverrides; //Field offset: 0x20
		public HashSet<InternedString> layoutOverrideNames; //Field offset: 0x28
		public Dictionary<InternedString, PrecompiledLayout> precompiledLayouts; //Field offset: 0x30
		public List<LayoutMatcher> layoutMatchers; //Field offset: 0x38

		public void AddMatcher(InternedString layout, InputDeviceMatcher matcher) { }

		public void Allocate() { }

		public bool ComputeDistanceInInheritanceHierarchy(InternedString firstLayout, InternedString secondLayout, out int distance) { }

		public InternedString FindLayoutThatIntroducesControl(InputControl control, Cache cache) { }

		public InternedString GetBaseLayoutName(InternedString layoutName) { }

		public IEnumerable<InternedString> GetBaseLayouts(InternedString layout, bool includeSelf = null) { }

		public Type GetControlTypeForLayout(InternedString layoutName) { }

		public InternedString GetRootLayoutName(InternedString layoutName) { }

		public bool HasLayout(InternedString name) { }

		public bool IsBasedOn(InternedString parentLayout, InternedString childLayout) { }

		public bool IsGeneratedLayout(InternedString layout) { }

		public InternedString TryFindLayoutForType(Type layoutType) { }

		public InternedString TryFindMatchingLayout(InputDeviceDescription deviceDescription) { }

		public InputControlLayout TryLoadLayout(InternedString name, Dictionary<InternedString, InputControlLayout> table = null) { }

		private InputControlLayout TryLoadLayoutInternal(InternedString name) { }

		public bool ValueTypeIsAssignableFrom(InternedString layoutName, Type valueType) { }

	}

	public struct ControlItem
	{
		private class Select : IList<T>
		{
			private SelectObservable<TValue, TValue> m_Observable; //Field offset: 0x0
			private readonly IObserver<TValue> m_Observer; //Field offset: 0x0

			public Select(SelectObservable<TValue, TValue> observable, IObserver<TValue> observer) { }

			public void OnCompleted() { }

			public void OnError(Exception error) { }

			public void OnNext(TValue evt) { }

		}

		private InternedString <name>k__BackingField; //Field offset: 0x0
		private InternedString <layout>k__BackingField; //Field offset: 0x10
		private InternedString <variants>k__BackingField; //Field offset: 0x20
		private string <useStateFrom>k__BackingField; //Field offset: 0x30
		private string <displayName>k__BackingField; //Field offset: 0x38
		private string <shortDisplayName>k__BackingField; //Field offset: 0x40
		private ReadOnlyArray<InternedString> <usages>k__BackingField; //Field offset: 0x48
		private ReadOnlyArray<InternedString> <aliases>k__BackingField; //Field offset: 0x58
		private ReadOnlyArray<NamedValue> <parameters>k__BackingField; //Field offset: 0x68
		private ReadOnlyArray<NameAndParameters> <processors>k__BackingField; //Field offset: 0x78
		private uint <offset>k__BackingField; //Field offset: 0x88
		private uint <bit>k__BackingField; //Field offset: 0x8C
		private uint <sizeInBits>k__BackingField; //Field offset: 0x90
		private FourCC <format>k__BackingField; //Field offset: 0x94
		private Flags <flags>k__BackingField; //Field offset: 0x98
		private int <arraySize>k__BackingField; //Field offset: 0x9C
		private PrimitiveValue <defaultState>k__BackingField; //Field offset: 0xA0
		private PrimitiveValue <minValue>k__BackingField; //Field offset: 0xB0
		private PrimitiveValue <maxValue>k__BackingField; //Field offset: 0xC0

		public ReadOnlyArray<InternedString> aliases
		{
			 get { } //Length: 12
			internal set { } //Length: 12
		}

		public int arraySize
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public uint bit
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public PrimitiveValue defaultState
		{
			 get { } //Length: 12
			internal set { } //Length: 8
		}

		public string displayName
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public bool dontReset
		{
			 get { } //Length: 12
			internal set { } //Length: 32
		}

		private Flags flags
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public FourCC format
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public bool isArray
		{
			 get { } //Length: 16
		}

		public bool isFirstDefinedInThisLayout
		{
			 get { } //Length: 12
			internal set { } //Length: 32
		}

		public bool isModifyingExistingControl
		{
			 get { } //Length: 12
			internal set { } //Length: 16
		}

		public bool isNoisy
		{
			 get { } //Length: 12
			internal set { } //Length: 32
		}

		public bool isSynthetic
		{
			 get { } //Length: 12
			internal set { } //Length: 32
		}

		public InternedString layout
		{
			 get { } //Length: 12
			internal set { } //Length: 12
		}

		public PrimitiveValue maxValue
		{
			 get { } //Length: 12
			internal set { } //Length: 8
		}

		public PrimitiveValue minValue
		{
			 get { } //Length: 12
			internal set { } //Length: 8
		}

		public InternedString name
		{
			 get { } //Length: 12
			internal set { } //Length: 16
		}

		public uint offset
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public ReadOnlyArray<NamedValue> parameters
		{
			 get { } //Length: 12
			internal set { } //Length: 12
		}

		public ReadOnlyArray<NameAndParameters> processors
		{
			 get { } //Length: 12
			internal set { } //Length: 12
		}

		public string shortDisplayName
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public uint sizeInBits
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public ReadOnlyArray<InternedString> usages
		{
			 get { } //Length: 12
			internal set { } //Length: 12
		}

		public string useStateFrom
		{
			 get { } //Length: 8
			internal set { } //Length: 8
		}

		public InternedString variants
		{
			 get { } //Length: 12
			internal set { } //Length: 12
		}

		public ReadOnlyArray<InternedString> get_aliases() { }

		public int get_arraySize() { }

		public uint get_bit() { }

		public PrimitiveValue get_defaultState() { }

		public string get_displayName() { }

		public bool get_dontReset() { }

		private Flags get_flags() { }

		public FourCC get_format() { }

		public bool get_isArray() { }

		public bool get_isFirstDefinedInThisLayout() { }

		public bool get_isModifyingExistingControl() { }

		public bool get_isNoisy() { }

		public bool get_isSynthetic() { }

		public InternedString get_layout() { }

		public PrimitiveValue get_maxValue() { }

		public PrimitiveValue get_minValue() { }

		public InternedString get_name() { }

		public uint get_offset() { }

		public ReadOnlyArray<NamedValue> get_parameters() { }

		public ReadOnlyArray<NameAndParameters> get_processors() { }

		public string get_shortDisplayName() { }

		public uint get_sizeInBits() { }

		public ReadOnlyArray<InternedString> get_usages() { }

		public string get_useStateFrom() { }

		public InternedString get_variants() { }

		public ControlItem Merge(ControlItem other) { }

		internal void set_aliases(ReadOnlyArray<InternedString> value) { }

		internal void set_arraySize(int value) { }

		internal void set_bit(uint value) { }

		internal void set_defaultState(PrimitiveValue value) { }

		internal void set_displayName(string value) { }

		internal void set_dontReset(bool value) { }

		private void set_flags(Flags value) { }

		internal void set_format(FourCC value) { }

		internal void set_isFirstDefinedInThisLayout(bool value) { }

		internal void set_isModifyingExistingControl(bool value) { }

		internal void set_isNoisy(bool value) { }

		internal void set_isSynthetic(bool value) { }

		internal void set_layout(InternedString value) { }

		internal void set_maxValue(PrimitiveValue value) { }

		internal void set_minValue(PrimitiveValue value) { }

		internal void set_name(InternedString value) { }

		internal void set_offset(uint value) { }

		internal void set_parameters(ReadOnlyArray<NamedValue> value) { }

		internal void set_processors(ReadOnlyArray<NameAndParameters> value) { }

		internal void set_shortDisplayName(string value) { }

		internal void set_sizeInBits(uint value) { }

		internal void set_usages(ReadOnlyArray<InternedString> value) { }

		internal void set_useStateFrom(string value) { }

		internal void set_variants(InternedString value) { }

	}

	private class ControlItemJson
	{
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<string, InternedString> <>9__14_0; //Field offset: 0x8
			public static Func<InternedString, string> <>9__15_0; //Field offset: 0x10
			public static Func<InternedString, string> <>9__15_1; //Field offset: 0x18

			private static <>c() { }

			public <>c() { }

			internal string <FromLayout>b__15_0(InternedString x) { }

			internal string <FromLayout>b__15_1(InternedString x) { }

			internal InternedString <ToLayout>b__14_0(string x) { }

		}

		public string name; //Field offset: 0x10
		public string layout; //Field offset: 0x18
		public string variants; //Field offset: 0x20
		public string usage; //Field offset: 0x28
		public string alias; //Field offset: 0x30
		public string useStateFrom; //Field offset: 0x38
		public uint offset; //Field offset: 0x40
		public uint bit; //Field offset: 0x44
		public uint sizeInBits; //Field offset: 0x48
		public string format; //Field offset: 0x50
		public int arraySize; //Field offset: 0x58
		public string[] usages; //Field offset: 0x60
		public string[] aliases; //Field offset: 0x68
		public string parameters; //Field offset: 0x70
		public string processors; //Field offset: 0x78
		public string displayName; //Field offset: 0x80
		public string shortDisplayName; //Field offset: 0x88
		public bool noisy; //Field offset: 0x90
		public bool dontReset; //Field offset: 0x91
		public bool synthetic; //Field offset: 0x92
		public string defaultState; //Field offset: 0x98
		public string minValue; //Field offset: 0xA0
		public string maxValue; //Field offset: 0xA8

		public ControlItemJson() { }

		public static ControlItemJson[] FromControlItems(ControlItem[] items) { }

		public ControlItem ToLayout() { }

	}

	private enum Flags : int
	{
		IsGenericTypeOfDevice = null,
		HideInUI = null,
		IsOverride = null,
		CanRunInBackground = null,
		CanRunInBackgroundIsSet = null,
		IsNoisy = null,
	}

	private struct LayoutJson
	{
		public struct ControlBuilder
		{
			private enum Flags : int
			{
				isModifyingExistingControl = null,
				IsNoisy = null,
				IsSynthetic = null,
				IsFirstDefinedInThisLayout = null,
				DontReset = null,
			}

			internal Builder builder; //Field offset: 0x0
			internal int index; //Field offset: 0x8

			public ControlBuilder AsArrayOfControlsWithSize(int arraySize) { }

			public ControlBuilder DontReset(bool value) { }

			public ControlBuilder IsNoisy(bool value) { }

			public ControlBuilder IsSynthetic(bool value) { }

			public ControlBuilder UsingStateFrom(string path) { }

			public ControlBuilder WithBitOffset(uint bit) { }

			public ControlBuilder WithByteOffset(uint offset) { }

			public ControlBuilder WithDefaultState(PrimitiveValue value) { }

			public ControlBuilder WithDisplayName(string displayName) { }

			public ControlBuilder WithFormat(FourCC format) { }

			public ControlBuilder WithFormat(string format) { }

			public ControlBuilder WithLayout(string layout) { }

			public ControlBuilder WithParameters(string parameters) { }

			public ControlBuilder WithProcessors(string processors) { }

			public ControlBuilder WithRange(float minValue, float maxValue) { }

			public ControlBuilder WithSizeInBits(uint sizeInBits) { }

			public ControlBuilder WithUsages(InternedString[] usages) { }

			public ControlBuilder WithUsages(IEnumerable<string> usages) { }

			public ControlBuilder WithUsages(string[] usages) { }

		}

		public string name; //Field offset: 0x0
		public string extend; //Field offset: 0x8
		public string[] extendMultiple; //Field offset: 0x10
		public string format; //Field offset: 0x18
		public string beforeRender; //Field offset: 0x20
		public string runInBackground; //Field offset: 0x28
		public string[] commonUsages; //Field offset: 0x30
		public string displayName; //Field offset: 0x38
		public string description; //Field offset: 0x40
		public string type; //Field offset: 0x48
		public string variant; //Field offset: 0x50
		public bool isGenericTypeOfDevice; //Field offset: 0x58
		public bool hideInUI; //Field offset: 0x59
		public ControlItemJson[] controls; //Field offset: 0x60

		public static LayoutJson FromLayout(InputControlLayout layout) { }

		public InputControlLayout ToLayout() { }

	}

	internal struct LayoutJsonNameAndDescriptorOnly
	{
		public string name; //Field offset: 0x0
		public string extend; //Field offset: 0x8
		public string[] extendMultiple; //Field offset: 0x10
		public MatcherJson device; //Field offset: 0x18

	}

	public class LayoutNotFoundException : Exception
	{
		private readonly string <layout>k__BackingField; //Field offset: 0x90

		public string layout
		{
			 get { } //Length: 8
		}

		public LayoutNotFoundException() { }

		public LayoutNotFoundException(string name, string message) { }

		public LayoutNotFoundException(string name) { }

		public LayoutNotFoundException(string message, Exception innerException) { }

		protected LayoutNotFoundException(SerializationInfo info, StreamingContext context) { }

		public string get_layout() { }

	}

	private static InternedString s_DefaultVariant; //Field offset: 0x0
	public const string VariantSeparator = null; //Field offset: 0x0
	internal static Collection s_Layouts; //Field offset: 0x10
	internal static Cache s_CacheInstance; //Field offset: 0x50
	internal static int s_CacheInstanceRef; //Field offset: 0x58
	private InternedString m_Name; //Field offset: 0x10
	private Type m_Type; //Field offset: 0x20
	private InternedString m_Variants; //Field offset: 0x28
	private FourCC m_StateFormat; //Field offset: 0x38
	internal int m_StateSizeInBytes; //Field offset: 0x3C
	internal Nullable<bool> m_UpdateBeforeRender; //Field offset: 0x40
	internal InlinedArray<InternedString> m_BaseLayouts; //Field offset: 0x48
	private InlinedArray<InternedString> m_AppliedOverrides; //Field offset: 0x68
	private InternedString[] m_CommonUsages; //Field offset: 0x88
	internal ControlItem[] m_Controls; //Field offset: 0x90
	internal string m_DisplayName; //Field offset: 0x98
	private string m_Description; //Field offset: 0xA0
	private Flags m_Flags; //Field offset: 0xA8

	public IEnumerable<InternedString> appliedOverrides
	{
		 get { } //Length: 96
	}

	public IEnumerable<InternedString> baseLayouts
	{
		 get { } //Length: 96
	}

	internal static Cache cache
	{
		 get { } //Length: 88
	}

	public Nullable<bool> canRunInBackground
	{
		 get { } //Length: 100
		internal set { } //Length: 156
	}

	public ReadOnlyArray<InternedString> commonUsages
	{
		 get { } //Length: 96
	}

	public ReadOnlyArray<ControlItem> controls
	{
		 get { } //Length: 96
	}

	public static InternedString DefaultVariant
	{
		 get { } //Length: 88
	}

	public string displayName
	{
		 get { } //Length: 32
	}

	public bool hideInUI
	{
		 get { } //Length: 12
		internal set { } //Length: 32
	}

	public bool isControlLayout
	{
		 get { } //Length: 24
	}

	public bool isDeviceLayout
	{
		 get { } //Length: 128
	}

	public bool isGenericTypeOfDevice
	{
		 get { } //Length: 12
		internal set { } //Length: 16
	}

	public bool isNoisy
	{
		 get { } //Length: 12
		internal set { } //Length: 32
	}

	public bool isOverride
	{
		 get { } //Length: 12
		internal set { } //Length: 32
	}

	public ControlItem Item
	{
		 get { } //Length: 376
	}

	public InternedString name
	{
		 get { } //Length: 12
	}

	public FourCC stateFormat
	{
		 get { } //Length: 8
	}

	public int stateSizeInBytes
	{
		 get { } //Length: 8
	}

	public Type type
	{
		 get { } //Length: 8
	}

	public bool updateBeforeRender
	{
		 get { } //Length: 60
	}

	public InternedString variants
	{
		 get { } //Length: 12
	}

	private static InputControlLayout() { }

	private InputControlLayout(string name, Type type) { }

	private bool <MergeLayout>b__77_0(ControlItem x) { }

	private static void AddControlItems(Type type, List<ControlItem> controlLayouts, string layoutName) { }

	private static void AddControlItemsFromFields(Type type, List<ControlItem> controlLayouts, string layoutName) { }

	private static void AddControlItemsFromMember(MemberInfo member, InputControlAttribute[] attributes, List<ControlItem> controlItems) { }

	private static void AddControlItemsFromMembers(MemberInfo[] members, List<ControlItem> controlItems, string layoutName) { }

	private static void AddControlItemsFromProperties(Type type, List<ControlItem> controlLayouts, string layoutName) { }

	internal static CacheRefInstance CacheRef() { }

	private static ControlItem CreateControlItemFromMember(MemberInfo member, InputControlAttribute attribute) { }

	private static Dictionary<string, ControlItem> CreateLookupTableForControls(ControlItem[] controlItems, List<string> variants = null) { }

	public Nullable<ControlItem> FindControl(InternedString path) { }

	public Nullable<ControlItem> FindControlIncludingArrayElements(string path, out int arrayIndex) { }

	public static InputControlLayout FromJson(string json) { }

	public static InputControlLayout FromType(string name, Type type) { }

	public IEnumerable<InternedString> get_appliedOverrides() { }

	public IEnumerable<InternedString> get_baseLayouts() { }

	internal static Cache get_cache() { }

	public Nullable<bool> get_canRunInBackground() { }

	public ReadOnlyArray<InternedString> get_commonUsages() { }

	public ReadOnlyArray<ControlItem> get_controls() { }

	public static InternedString get_DefaultVariant() { }

	public string get_displayName() { }

	public bool get_hideInUI() { }

	public bool get_isControlLayout() { }

	public bool get_isDeviceLayout() { }

	public bool get_isGenericTypeOfDevice() { }

	public bool get_isNoisy() { }

	public bool get_isOverride() { }

	public ControlItem get_Item(string path) { }

	public InternedString get_name() { }

	public FourCC get_stateFormat() { }

	public int get_stateSizeInBytes() { }

	public Type get_type() { }

	public bool get_updateBeforeRender() { }

	public InternedString get_variants() { }

	public Type GetValueType() { }

	private static string InferLayoutFromValueType(Type type) { }

	public void MergeLayout(InputControlLayout other) { }

	internal static void ParseHeaderFieldsFromJson(string json, out InternedString name, out InlinedArray<InternedString> baseLayouts, out InputDeviceMatcher deviceMatcher) { }

	internal void set_canRunInBackground(Nullable<bool> value) { }

	internal void set_hideInUI(bool value) { }

	internal void set_isGenericTypeOfDevice(bool value) { }

	internal void set_isNoisy(bool value) { }

	internal void set_isOverride(bool value) { }

	public string ToJson() { }

	internal static bool VariantsMatch(InternedString expected, InternedString actual) { }

	internal static bool VariantsMatch(string expected, string actual) { }

}

