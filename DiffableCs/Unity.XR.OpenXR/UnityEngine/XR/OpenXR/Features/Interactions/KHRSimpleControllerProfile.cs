namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class KHRSimpleControllerProfile : OpenXRInteractionFeature
{
	[InputControlLayout(displayName = "Hand Interaction (OpenXR)", commonUsages = new IL2CPP_TYPE_STRING[] {"LeftHand", "RightHand"})]
	[Preserve]
	public class HandInteraction : XRController
	{
		[CompilerGenerated]
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x1A8
		[CompilerGenerated]
		private PoseControl <pointer>k__BackingField; //Field offset: 0x1B0
		[CompilerGenerated]
		private PoseControl <pokePose>k__BackingField; //Field offset: 0x1B8
		[CompilerGenerated]
		private PoseControl <pinchPose>k__BackingField; //Field offset: 0x1C0
		[CompilerGenerated]
		private AxisControl <pinchValue>k__BackingField; //Field offset: 0x1C8
		[CompilerGenerated]
		private ButtonControl <pinchTouched>k__BackingField; //Field offset: 0x1D0
		[CompilerGenerated]
		private ButtonControl <pinchReady>k__BackingField; //Field offset: 0x1D8
		[CompilerGenerated]
		private AxisControl <pointerActivateValue>k__BackingField; //Field offset: 0x1E0
		[CompilerGenerated]
		private ButtonControl <pointerActivated>k__BackingField; //Field offset: 0x1E8
		[CompilerGenerated]
		private ButtonControl <pointerActivateReady>k__BackingField; //Field offset: 0x1F0
		[CompilerGenerated]
		private AxisControl <graspValue>k__BackingField; //Field offset: 0x1F8
		[CompilerGenerated]
		private ButtonControl <graspFirm>k__BackingField; //Field offset: 0x200
		[CompilerGenerated]
		private ButtonControl <graspReady>k__BackingField; //Field offset: 0x208
		[CompilerGenerated]
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x210
		[CompilerGenerated]
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x218
		[CompilerGenerated]
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x220
		[CompilerGenerated]
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x228
		[CompilerGenerated]
		private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x230
		[CompilerGenerated]
		private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x238
		[CompilerGenerated]
		private Vector3Control <pokePosition>k__BackingField; //Field offset: 0x240
		[CompilerGenerated]
		private QuaternionControl <pokeRotation>k__BackingField; //Field offset: 0x248
		[CompilerGenerated]
		private Vector3Control <pinchPosition>k__BackingField; //Field offset: 0x250
		[CompilerGenerated]
		private QuaternionControl <pinchRotation>k__BackingField; //Field offset: 0x258

		[InputControl(offset = 0, aliases = new IL2CPP_TYPE_STRING[] {"device", "gripPose"}, usage = "Device")]
		[Preserve]
		public PoseControl devicePose
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 8, noisy = True, alias = "gripPosition")]
		[Preserve]
		public Vector3Control devicePosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 20, noisy = True, alias = "gripRotation")]
		[Preserve]
		public QuaternionControl deviceRotation
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "GraspFirm")]
		[Preserve]
		public ButtonControl graspFirm
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "GraspReady")]
		[Preserve]
		public ButtonControl graspReady
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "GraspValue")]
		[Preserve]
		public AxisControl graspValue
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 2)]
		[Preserve]
		public ButtonControl isTracked
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 0, usage = "Pinch")]
		[Preserve]
		public PoseControl pinchPose
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 188, noisy = True)]
		[Preserve]
		public Vector3Control pinchPosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "PinchReady")]
		[Preserve]
		public ButtonControl pinchReady
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 200, noisy = True)]
		[Preserve]
		public QuaternionControl pinchRotation
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "PinchTouched")]
		[Preserve]
		public ButtonControl pinchTouched
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "PinchValue")]
		[Preserve]
		public AxisControl pinchValue
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 0, alias = "aimPose", usage = "Pointer")]
		[Preserve]
		public PoseControl pointer
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "PointerActivated")]
		[Preserve]
		public ButtonControl pointerActivated
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "PointerActivateReady")]
		[Preserve]
		public ButtonControl pointerActivateReady
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(usage = "PointerActivateValue")]
		[Preserve]
		public AxisControl pointerActivateValue
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 68, noisy = True)]
		[Preserve]
		public Vector3Control pointerPosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 80, noisy = True)]
		[Preserve]
		public QuaternionControl pointerRotation
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 0, usage = "Poke")]
		[Preserve]
		public PoseControl pokePose
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 128, noisy = True)]
		[Preserve]
		public Vector3Control pokePosition
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 140, noisy = True)]
		[Preserve]
		public QuaternionControl pokeRotation
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		[InputControl(offset = 4)]
		[Preserve]
		public IntegerControl trackingState
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 16
		}

		public HandInteraction() { }

		protected override void FinishSetup() { }

		[CompilerGenerated]
		public PoseControl get_devicePose() { }

		[CompilerGenerated]
		public Vector3Control get_devicePosition() { }

		[CompilerGenerated]
		public QuaternionControl get_deviceRotation() { }

		[CompilerGenerated]
		public ButtonControl get_graspFirm() { }

		[CompilerGenerated]
		public ButtonControl get_graspReady() { }

		[CompilerGenerated]
		public AxisControl get_graspValue() { }

		[CompilerGenerated]
		public ButtonControl get_isTracked() { }

		[CompilerGenerated]
		public PoseControl get_pinchPose() { }

		[CompilerGenerated]
		public Vector3Control get_pinchPosition() { }

		[CompilerGenerated]
		public ButtonControl get_pinchReady() { }

		[CompilerGenerated]
		public QuaternionControl get_pinchRotation() { }

		[CompilerGenerated]
		public ButtonControl get_pinchTouched() { }

		[CompilerGenerated]
		public AxisControl get_pinchValue() { }

		[CompilerGenerated]
		public PoseControl get_pointer() { }

		[CompilerGenerated]
		public ButtonControl get_pointerActivated() { }

		[CompilerGenerated]
		public ButtonControl get_pointerActivateReady() { }

		[CompilerGenerated]
		public AxisControl get_pointerActivateValue() { }

		[CompilerGenerated]
		public Vector3Control get_pointerPosition() { }

		[CompilerGenerated]
		public QuaternionControl get_pointerRotation() { }

		[CompilerGenerated]
		public PoseControl get_pokePose() { }

		[CompilerGenerated]
		public Vector3Control get_pokePosition() { }

		[CompilerGenerated]
		public QuaternionControl get_pokeRotation() { }

		[CompilerGenerated]
		public IntegerControl get_trackingState() { }

		[CompilerGenerated]
		private void set_devicePose(PoseControl value) { }

		[CompilerGenerated]
		private void set_devicePosition(Vector3Control value) { }

		[CompilerGenerated]
		private void set_deviceRotation(QuaternionControl value) { }

		[CompilerGenerated]
		private void set_graspFirm(ButtonControl value) { }

		[CompilerGenerated]
		private void set_graspReady(ButtonControl value) { }

		[CompilerGenerated]
		private void set_graspValue(AxisControl value) { }

		[CompilerGenerated]
		private void set_isTracked(ButtonControl value) { }

		[CompilerGenerated]
		private void set_pinchPose(PoseControl value) { }

		[CompilerGenerated]
		private void set_pinchPosition(Vector3Control value) { }

		[CompilerGenerated]
		private void set_pinchReady(ButtonControl value) { }

		[CompilerGenerated]
		private void set_pinchRotation(QuaternionControl value) { }

		[CompilerGenerated]
		private void set_pinchTouched(ButtonControl value) { }

		[CompilerGenerated]
		private void set_pinchValue(AxisControl value) { }

		[CompilerGenerated]
		private void set_pointer(PoseControl value) { }

		[CompilerGenerated]
		private void set_pointerActivated(ButtonControl value) { }

		[CompilerGenerated]
		private void set_pointerActivateReady(ButtonControl value) { }

		[CompilerGenerated]
		private void set_pointerActivateValue(AxisControl value) { }

		[CompilerGenerated]
		private void set_pointerPosition(Vector3Control value) { }

		[CompilerGenerated]
		private void set_pointerRotation(QuaternionControl value) { }

		[CompilerGenerated]
		private void set_pokePose(PoseControl value) { }

		[CompilerGenerated]
		private void set_pokePosition(Vector3Control value) { }

		[CompilerGenerated]
		private void set_pokeRotation(QuaternionControl value) { }

		[CompilerGenerated]
		private void set_trackingState(IntegerControl value) { }

	}

	public const string featureId = null; //Field offset: 0x0
	public const string profile = null; //Field offset: 0x0
	public const string select = null; //Field offset: 0x0
	public const string menu = null; //Field offset: 0x0
	public const string grip = null; //Field offset: 0x0
	public const string aim = null; //Field offset: 0x0
	public const string haptic = null; //Field offset: 0x0
	private const string kDeviceLocalizedName = null; //Field offset: 0x0

	public KHRSimpleControllerProfile() { }

	protected override string GetDeviceLayoutName() { }

	protected override void RegisterActionMapsWithRuntime() { }

	protected override void RegisterDeviceLayout() { }

	protected override void UnregisterDeviceLayout() { }

}

