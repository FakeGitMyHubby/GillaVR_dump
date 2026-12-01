namespace UnityEngine.Rendering;

public class DebugFrameTiming
{
	private const string k_FpsFormatString = null; //Field offset: 0x0
	private const string k_MsFormatString = null; //Field offset: 0x0
	private const float k_RefreshRate = null; //Field offset: 0x0
	internal FrameTimeSampleHistory m_FrameHistory; //Field offset: 0x10
	internal BottleneckHistory m_BottleneckHistory; //Field offset: 0x18
	private int <bottleneckHistorySize>k__BackingField; //Field offset: 0x20
	private int <sampleHistorySize>k__BackingField; //Field offset: 0x24
	private FrameTiming[] m_Timing; //Field offset: 0x28
	private FrameTimeSample m_Sample; //Field offset: 0x30

	public int bottleneckHistorySize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int sampleHistorySize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DebugFrameTiming() { }

	private object <RegisterDebugUI>b__17_0() { }

	private object <RegisterDebugUI>b__17_1() { }

	private object <RegisterDebugUI>b__17_10() { }

	private object <RegisterDebugUI>b__17_11() { }

	private object <RegisterDebugUI>b__17_12() { }

	private object <RegisterDebugUI>b__17_13() { }

	private object <RegisterDebugUI>b__17_14() { }

	private object <RegisterDebugUI>b__17_15() { }

	private object <RegisterDebugUI>b__17_16() { }

	private object <RegisterDebugUI>b__17_17() { }

	private object <RegisterDebugUI>b__17_18() { }

	private object <RegisterDebugUI>b__17_19() { }

	private object <RegisterDebugUI>b__17_2() { }

	private object <RegisterDebugUI>b__17_20() { }

	private object <RegisterDebugUI>b__17_21() { }

	private object <RegisterDebugUI>b__17_3() { }

	private object <RegisterDebugUI>b__17_4() { }

	private object <RegisterDebugUI>b__17_5() { }

	private object <RegisterDebugUI>b__17_6() { }

	private object <RegisterDebugUI>b__17_7() { }

	private object <RegisterDebugUI>b__17_8() { }

	private object <RegisterDebugUI>b__17_9() { }

	public int get_bottleneckHistorySize() { }

	public int get_sampleHistorySize() { }

	public void RegisterDebugUI(List<Widget> list) { }

	internal void Reset() { }

	public void set_bottleneckHistorySize(int value) { }

	public void set_sampleHistorySize(int value) { }

	public void UpdateFrameTiming() { }

}

