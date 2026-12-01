namespace UnityEngine.Rendering;

public class DebugOverlay
{
	private int <x>k__BackingField; //Field offset: 0x10
	private int <y>k__BackingField; //Field offset: 0x14
	private int <overlaySize>k__BackingField; //Field offset: 0x18
	private int m_InitialPositionX; //Field offset: 0x1C
	private int m_ScreenWidth; //Field offset: 0x20

	public int overlaySize
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int x
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int y
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public DebugOverlay() { }

	public int get_overlaySize() { }

	public int get_x() { }

	public int get_y() { }

	public Rect Next(float aspect = null) { }

	private void set_overlaySize(int value) { }

	private void set_x(int value) { }

	private void set_y(int value) { }

	public void SetViewport(CommandBuffer cmd) { }

	public void StartOverlay(int initialX, int initialY, int overlaySize, int screenWidth) { }

}

