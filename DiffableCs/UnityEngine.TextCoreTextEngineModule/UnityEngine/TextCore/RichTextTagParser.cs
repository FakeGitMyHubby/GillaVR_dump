namespace UnityEngine.TextCore;

[Nullable(0)]
[NullableContext(1)]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
internal static class RichTextTagParser
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<TextSpan> <>9__26_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <get_hasLink>b__26_0(TextSpan span) { }

	}

	[NullableContext(0)]
	public struct Segment
	{
		[Nullable(2)]
		public List<Tag> tags; //Field offset: 0x0
		public int start; //Field offset: 0x8
		public int end; //Field offset: 0xC

	}

	[Nullable(0)]
	[NullableContext(2)]
	internal struct Tag
	{
		public TagType tagType; //Field offset: 0x0
		public bool isClosing; //Field offset: 0x4
		public int start; //Field offset: 0x8
		public int end; //Field offset: 0xC
		public TagValue value; //Field offset: 0x10
		public TagValue value2; //Field offset: 0x18
		public TagValue value3; //Field offset: 0x20
		public TagValue value4; //Field offset: 0x28
		public TagValue value5; //Field offset: 0x30
		public sbyte nestingLevel; //Field offset: 0x38

	}

	[NullableContext(0)]
	public enum TagType : int
	{
		Hyperlink = null,
		Align = null,
		AllCaps = null,
		Alpha = null,
		Bold = null,
		Br = null,
		Color = null,
		CSpace = null,
		Font = null,
		FontWeight = null,
		Gradient = null,
		Italic = null,
		Indent = null,
		LineHeight = null,
		LineIndent = null,
		Link = null,
		Lowercase = null,
		Margin = null,
		MarginLeft = null,
		MarginRight = null,
		Mark = null,
		Mspace = null,
		NoBr = null,
		NoParse = null,
		Strikethrough = null,
		Size = null,
		SmallCaps = null,
		Space = null,
		Sprite = null,
		Style = null,
		Subscript = null,
		Superscript = null,
		Underline = null,
		Uppercase = null,
		VOffset = null,
		Width = null,
		Rotate = null,
		Pos = null,
		Material = null,
		Page = null,
		Action = null,
		Cr = null,
		Zwsp = null,
		Zwj = null,
		Nbsp = null,
		Shy = null,
		Unknown = null,
	}

	[Nullable(0)]
	internal class TagTypeInfo : T
	{
		public TagType TagType; //Field offset: 0x10
		public string name; //Field offset: 0x18
		public TagValueType valueType; //Field offset: 0x20
		public TagUnitType unitType; //Field offset: 0x24

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 96
		}

		internal TagTypeInfo(TagType tagType, string name, TagValueType valueType = null, TagUnitType unitType = null) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TagTypeInfo other) { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public override int GetHashCode() { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public override string ToString() { }

	}

	[NullableContext(0)]
	internal enum TagUnitType : int
	{
		Unknown = null,
		Pixels = null,
		FontUnits = null,
		Percentage = null,
	}

	[Nullable(0)]
	[NullableContext(2)]
	internal class TagValue : IElementReaderWriter<string>
	{
		internal TagValueType type; //Field offset: 0x10
		internal TagUnitType unit; //Field offset: 0x14
		private string m_stringValue; //Field offset: 0x18
		private float m_numericalValue; //Field offset: 0x20
		private Color m_colorValue; //Field offset: 0x24
		private Vector4 m_vector4Value; //Field offset: 0x34
		private GlyphMetrics m_glyphMetricsValue; //Field offset: 0x44
		private bool m_boolValue; //Field offset: 0x58
		private EntityId m_entityIdValue; //Field offset: 0x60
		private Nullable<ValueID> m_ID; //Field offset: 0x68

		internal bool BoolValue
		{
			 get { } //Length: 96
		}

		internal Color ColorValue
		{
			 get { } //Length: 100
		}

		internal EntityId EntityIdValue
		{
			 get { } //Length: 96
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 96
		}

		internal GlyphMetrics GlyphMetricsValue
		{
			 get { } //Length: 108
		}

		internal Nullable<ValueID> ID
		{
			 get { } //Length: 8
		}

		internal float NumericalValue
		{
			 get { } //Length: 96
		}

		internal string StringValue
		{
			 get { } //Length: 96
		}

		internal Vector4 Vector4Value
		{
			 get { } //Length: 100
		}

		internal TagValue(float value, TagUnitType tagUnitType = null, Nullable<ValueID> id = null) { }

		internal TagValue(Color value, Nullable<ValueID> id = null) { }

		[NullableContext(1)]
		internal TagValue(string value, Nullable<ValueID> id = null) { }

		internal TagValue(Vector4 value, Nullable<ValueID> id = null) { }

		internal TagValue(GlyphMetrics value, Nullable<ValueID> id = null) { }

		internal TagValue(bool value, Nullable<ValueID> id = null) { }

		internal TagValue(EntityId value, TagUnitType tagUnitType = null, Nullable<ValueID> id = null) { }

		[CompilerGenerated]
		public virtual bool Equals(TagValue other) { }

		[CompilerGenerated]
		public override bool Equals(object obj) { }

		internal bool get_BoolValue() { }

		internal Color get_ColorValue() { }

		internal EntityId get_EntityIdValue() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		internal GlyphMetrics get_GlyphMetricsValue() { }

		internal Nullable<ValueID> get_ID() { }

		internal float get_NumericalValue() { }

		internal string get_StringValue() { }

		internal Vector4 get_Vector4Value() { }

		[CompilerGenerated]
		public override int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(TagValue left, TagValue right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public override string ToString() { }

	}

	[NullableContext(0)]
	internal enum TagValueType : int
	{
		None = null,
		NumericalValue = null,
		StringValue = null,
		ColorValue = null,
		Vector4Value = null,
		GlyphMetricsValue = null,
		BoolValue = null,
		EntityIdValue = null,
	}

	[NullableContext(0)]
	public enum ValueID : int
	{
		Color = null,
		Padding = null,
		AssetID = null,
		GlyphMetrics = null,
		Scale = null,
		Tint = null,
		SpriteColor = null,
		Gradient = null,
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	internal static readonly int k_UnderlineAllLinksFlag; //Field offset: 0x0
	internal static readonly Color32 k_HighlightColor; //Field offset: 0x4
	internal static readonly char k_PrivateArea; //Field offset: 0x8
	internal static Color s_AtgHyperlinkColor; //Field offset: 0xC
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static readonly Dictionary<string, nint> s_FontAssetCache; //Field offset: 0x20
	internal static readonly Dictionary<string, SpriteAsset> s_SpriteAssetCache; //Field offset: 0x28
	internal static readonly Dictionary<string, nint> s_GradientAssetCache; //Field offset: 0x30
	private static readonly ConcurrentDictionary<TagType, byte> s_LoggedUnsupportedTagWarnings; //Field offset: 0x38
	internal static readonly TagTypeInfo[] TagsInfo; //Field offset: 0x40
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	private static readonly List<string> s_EmptyTagNameList; //Field offset: 0x48

	private static RichTextTagParser() { }

	private static int AddLink(TagType type, string value, List<ValueTuple<int, TagType, string>> links) { }

	internal static void ApplyStateToSegment(string input, List<Tag> tags, Segment[] segments) { }

	private static bool ContainsFontTag(string text) { }

	internal static bool ContainsGradientTag(string text) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool ContainsNobrTags(string text) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool ContainsSpriteTag(string text) { }

	internal static bool ContainsStyleTags(string text) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	internal static void CreateTextGenerationSettingsArray(ref NativeTextGenerationSettings tgs, List<ValueTuple<int, TagType, string>> links, float pixelsPerPoint, TextSettings textSettings, int hoveredTag = null) { }

	private static TextSpan CreateTextSpan(Segment segment, ref NativeTextGenerationSettings tgs, List<ValueTuple<int, TagType, string>> links, float pixelsPerPoint, int hoveredTag) { }

	internal static List<Tag> FindTags(ref string inputStr, TextSettings textSettings, bool preprocessingOnly = null, List<ParseError> errors = null) { }

	internal static Segment[] GenerateSegments(string input, List<Tag> tags) { }

	[NullableContext(0)]
	private static ReadOnlySpan<char> GetAttributeSpan(ReadOnlySpan<char> attributeSection) { }

	internal static bool HasFontTags(string text, TextSettings textSettings, out List<string> fontAssetNames) { }

	internal static bool HasGradientTags(string text, TextSettings textSettings, out List<string> gradientAssetNames) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	internal static bool HasSpriteTags(string text, TextSettings textSettings, out List<string> spriteAssetNames) { }

	private static int HexCharToInt(char hex) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
	internal static bool MayNeedParsing(string text) { }

	[NullableContext(0)]
	private static TagValue ParseAlphaAttribute(ReadOnlySpan<char> attributeSection) { }

	[NullableContext(0)]
	private static TagValue ParseColorAttribute(ReadOnlySpan<char> attributeSection) { }

	[NullableContext(0)]
	private static TagValue ParseHref(ReadOnlySpan<char> attributeSection) { }

	[NullableContext(0)]
	private static TagValue ParsePaddingAttribute(ReadOnlySpan<char> value) { }

	[NullableContext(2)]
	private static bool ParseSpriteAttributes(ReadOnlySpan<char> attributeSection, TextSettings textSettings, out char unicode, out TagValue spriteAssetValue, out TagValue glyphMetricsValue, out TagValue tintValue, out TagValue scaleValue, out TagValue colorValue, out string spriteAssetNameOut) { }

	[NullableContext(0)]
	private static TagUnitType ParseTagUnitType(ref ReadOnlySpan<char> attributeSection) { }

	internal static List<Tag> PickResultingTags(List<Tag> allTags, string input, int atPosition, List<Tag> applicableTags = null) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void PreloadFontAssetsFromTags(string text, TextSettings textSettings) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void PreloadGradientAssetsFromTags(string text, TextSettings textSettings) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void PreloadSpriteAssetsFromTags(string text, TextSettings textSettings) { }

	[NullableContext(0)]
	private static bool SpanToEnum(ReadOnlySpan<char> tagCandidate, out TagType tagType, out string error, out ReadOnlySpan<char> attribute) { }

	[NullableContext(0)]
	private static bool tagMatch(ReadOnlySpan<char> tagCandidate, string tagName) { }

	[NullableContext(0)]
	private static bool TryGetSimpleHref(ReadOnlySpan<char> attributeSection, out string hrefValue) { }

}

