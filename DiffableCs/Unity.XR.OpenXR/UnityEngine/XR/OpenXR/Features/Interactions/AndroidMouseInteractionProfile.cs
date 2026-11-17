namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class AndroidMouseInteractionProfile : OpenXRInteractionFeature
{
	private struct AndroidMouseInteractionState : IComparable<FixedList64Bytes<T>>
	{
		private const int k_SizeInBytes = null; //Field offset: 0x0
		[InputControl(layout = "Button", usage = "Click")]
		public bool click; //Field offset: 0x0
		[InputControl(layout = "Button", usage = "SecondaryClick")]
		public bool secondaryClick; //Field offset: 0x1
		[InputControl(layout = "Button", usage = "TertiaryClick")]
		public bool tertiaryClick; //Field offset: 0x2
		[InputControl(layout = "Vector2", usage = "Scroll")]
		public Vector2 scroll; //Field offset: 0x4

		public FourCC format
		{
			 get { } //Length: 48
		}

		public FourCC get_format() { }

	}

	public enum InteractionProfileType : int
	{
		Device = null,
		XRController = null,
	}

	public const string featureId = null; //Field offset: 0x0
	public const string extensionString = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	public const string aimPath = null; //Field offset: 0x0
	public const string clickPath = null; //Field offset: 0x0
	public const string secondaryClickPath = null; //Field offset: 0x0
	public const string tertiaryClickPath = null; //Field offset: 0x0
	public const string scrollPath = null; //Field offset: 0x0
	private const string k_DeviceLocalizedName = null; //Field offset: 0x0

	public AndroidMouseInteractionProfile() { }

	protected override string GetDeviceLayoutName() { }

	protected override InteractionProfileType GetInteractionProfileType() { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

