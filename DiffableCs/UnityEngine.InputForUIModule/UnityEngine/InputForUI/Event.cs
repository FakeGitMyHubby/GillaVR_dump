namespace UnityEngine.InputForUI;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct Event : IEquatable<TKey>
{
	public enum Command : int
	{
		Invalid = null,
		Cut = null,
		Copy = null,
		Paste = null,
		SelectAll = null,
		DeselectAll = null,
		InvertSelection = null,
		Duplicate = null,
		Rename = null,
		Delete = null,
		SoftDelete = null,
		Find = null,
		SelectChildren = null,
		SelectPrefabRoot = null,
		UndoRedoPerformed = null,
		OnLostFocus = null,
		NewKeyboardFocus = null,
		ModifierKeysChanged = null,
		EyeDropperUpdate = null,
		EyeDropperClicked = null,
		EyeDropperCancelled = null,
		ColorPickerChanged = null,
		FrameSelected = null,
		FrameSelectedWithLock = null,
	}

	private interface IMapFn`1
	{

		public TOutputType Map(ref TEventType ev) { }

	}

	private struct MapAsEventSource : IEquatable<T>
	{

		public EventSource Map(ref TEventType ev) { }

	}

	private struct MapAsObject : T
	{

		public IEventProperties Map(ref TEventType ev) { }

	}

	public enum Type : int
	{
		Invalid = null,
		KeyEvent = null,
		PointerEvent = null,
		TextInputEvent = null,
		IMECompositionEvent = null,
		CommandEvent = null,
		NavigationEvent = null,
	}

	public static Type[] TypesWithState; //Field offset: 0x0
	private Type _type; //Field offset: 0x0
	private object _managedEvent; //Field offset: 0x8
	private KeyEvent _keyEvent; //Field offset: 0x10
	private PointerEvent _pointerEvent; //Field offset: 0x10
	private TextInputEvent _textInputEvent; //Field offset: 0x10
	private CommandEvent _commandEvent; //Field offset: 0x10
	private NavigationEvent _navigationEvent; //Field offset: 0x10

	public CommandEvent asCommandEvent
	{
		 get { } //Length: 112
	}

	public IMECompositionEvent asIMECompositionEvent
	{
		 get { } //Length: 172
	}

	public KeyEvent asKeyEvent
	{
		 get { } //Length: 116
	}

	public NavigationEvent asNavigationEvent
	{
		 get { } //Length: 120
	}

	private IEventProperties asObject
	{
		 get { } //Length: 108
	}

	public PointerEvent asPointerEvent
	{
		 get { } //Length: 116
	}

	public TextInputEvent asTextInputEvent
	{
		 get { } //Length: 112
	}

	public EventModifiers eventModifiers
	{
		 get { } //Length: 108
	}

	public EventSource eventSource
	{
		 get { } //Length: 108
	}

	public Type type
	{
		 get { } //Length: 8
	}

	private static Event() { }

	internal static int CompareType(Event a, Event b) { }

	private void Ensure(Type t) { }

	public static Event From(TextInputEvent textInputEvent) { }

	public static Event From(NavigationEvent navigationEvent) { }

	public static Event From(KeyEvent keyEvent) { }

	public static Event From(PointerEvent pointerEvent) { }

	public static Event From(CommandEvent commandEvent) { }

	public static Event From(IMECompositionEvent imeCompositionEvent) { }

	public CommandEvent get_asCommandEvent() { }

	public IMECompositionEvent get_asIMECompositionEvent() { }

	public KeyEvent get_asKeyEvent() { }

	public NavigationEvent get_asNavigationEvent() { }

	private IEventProperties get_asObject() { }

	public PointerEvent get_asPointerEvent() { }

	public TextInputEvent get_asTextInputEvent() { }

	public EventModifiers get_eventModifiers() { }

	public EventSource get_eventSource() { }

	public Type get_type() { }

	private TOutputType Map() { }

	private TOutputType Map(TMapType fn) { }

	public override string ToString() { }

}

