namespace UnityEngine.UIElements;

internal class ObjectPool`1
{
	internal enum PropertyType : int
	{
		Length = null,
		Float = null,
		Int = null,
		Enum = null,
		BackgroundPosition = null,
		BackgroundRepeat = null,
		BackgroundSize = null,
		Color = null,
		Background = null,
		Filter = null,
		Font = null,
		FontDefinition = null,
		Cursor = null,
		TextShadow = null,
		TextAutoSize = null,
		List = null,
		Translate = null,
		TransformOrigin = null,
		Shorthand = null,
		Rotate = null,
		Scale = null,
		MaterialDefinition = null,
		Ratio = null,
		EntityId = null,
	}

	private readonly Stack<T> m_Stack; //Field offset: 0x0
	private int m_MaxSize; //Field offset: 0x0
	internal Func<T> CreateFunc; //Field offset: 0x0

	public int maxSize
	{
		 get { } //Length: 8
		 set { } //Length: 172
	}

	public ObjectPool`1(Func<T> CreateFunc, int maxSize = null) { }

	public T Get() { }

	public int get_maxSize() { }

	public void Release(T element) { }

	public void set_maxSize(int value) { }

	public int Size() { }

}

