namespace System.Reflection;

public abstract class EventInfo : MemberInfo
{
	internal sealed class ResourceEnumerator : IElementReaderWriter<T>, T
	{
		private ResourceReader _reader; //Field offset: 0x10
		private bool _currentIsValid; //Field offset: 0x18
		private int _currentName; //Field offset: 0x1C
		private int _dataPosition; //Field offset: 0x20

		public object Current
		{
			 get { } //Length: 100
		}

		internal int DataPosition
		{
			 get { } //Length: 8
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 916
		}

		public object Key
		{
			 get { } //Length: 176
		}

		public object Value
		{
			 get { } //Length: 168
		}

		internal ResourceEnumerator(ResourceReader reader) { }

		public object get_Current() { }

		internal int get_DataPosition() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private AddEventAdapter cached_add_event; //Field offset: 0x10

	public virtual Type EventHandlerType
	{
		 get { } //Length: 284
	}

	public override MemberTypes MemberType
	{
		 get { } //Length: 8
	}

	protected EventInfo() { }

	public override bool Equals(object obj) { }

	public virtual Type get_EventHandlerType() { }

	public override MemberTypes get_MemberType() { }

	public MethodInfo GetAddMethod() { }

	public abstract MethodInfo GetAddMethod(bool nonPublic) { }

	internal static EventInfo GetEventFromHandle(RuntimeEventHandle handle, RuntimeTypeHandle reflectedType) { }

	public override int GetHashCode() { }

	public abstract MethodInfo GetRaiseMethod(bool nonPublic) { }

	public MethodInfo GetRemoveMethod() { }

	public abstract MethodInfo GetRemoveMethod(bool nonPublic) { }

	private static EventInfo internal_from_handle_type(nint event_handle, nint type_handle) { }

	public static bool op_Equality(EventInfo left, EventInfo right) { }

	public static bool op_Inequality(EventInfo left, EventInfo right) { }

}

