namespace UnityEngine.XR.OpenXR.Features.Interactions;

public class KHRSimpleControllerProfile : OpenXRInteractionFeature
{
	public class HandInteraction : XRController
	{
		private PoseControl <devicePose>k__BackingField; //Field offset: 0x1A8
		private PoseControl <pointer>k__BackingField; //Field offset: 0x1B0
		private PoseControl <pokePose>k__BackingField; //Field offset: 0x1B8
		private PoseControl <pinchPose>k__BackingField; //Field offset: 0x1C0
		private AxisControl <pinchValue>k__BackingField; //Field offset: 0x1C8
		private ButtonControl <pinchTouched>k__BackingField; //Field offset: 0x1D0
		private ButtonControl <pinchReady>k__BackingField; //Field offset: 0x1D8
		private AxisControl <pointerActivateValue>k__BackingField; //Field offset: 0x1E0
		private ButtonControl <pointerActivated>k__BackingField; //Field offset: 0x1E8
		private ButtonControl <pointerActivateReady>k__BackingField; //Field offset: 0x1F0
		private AxisControl <graspValue>k__BackingField; //Field offset: 0x1F8
		private ButtonControl <graspFirm>k__BackingField; //Field offset: 0x200
		private ButtonControl <graspReady>k__BackingField; //Field offset: 0x208
		private ButtonControl <isTracked>k__BackingField; //Field offset: 0x210
		private IntegerControl <trackingState>k__BackingField; //Field offset: 0x218
		private Vector3Control <devicePosition>k__BackingField; //Field offset: 0x220
		private QuaternionControl <deviceRotation>k__BackingField; //Field offset: 0x228
		private Vector3Control <pointerPosition>k__BackingField; //Field offset: 0x230
		private QuaternionControl <pointerRotation>k__BackingField; //Field offset: 0x238
		private Vector3Control <pokePosition>k__BackingField; //Field offset: 0x240
		private QuaternionControl <pokeRotation>k__BackingField; //Field offset: 0x248
		private Vector3Control <pinchPosition>k__BackingField; //Field offset: 0x250
		private QuaternionControl <pinchRotation>k__BackingField; //Field offset: 0x258

		public PoseControl devicePose
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public Vector3Control devicePosition
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public QuaternionControl deviceRotation
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl graspFirm
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl graspReady
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public AxisControl graspValue
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl isTracked
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public PoseControl pinchPose
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public Vector3Control pinchPosition
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl pinchReady
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public QuaternionControl pinchRotation
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl pinchTouched
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public AxisControl pinchValue
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public PoseControl pointer
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl pointerActivated
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public ButtonControl pointerActivateReady
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public AxisControl pointerActivateValue
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public Vector3Control pointerPosition
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public QuaternionControl pointerRotation
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public PoseControl pokePose
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public Vector3Control pokePosition
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public QuaternionControl pokeRotation
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public IntegerControl trackingState
		{
			 get { } //Length: 8
			private set { } //Length: 16
		}

		public HandInteraction() { }

		protected override void FinishSetup() { }

		public PoseControl get_devicePose() { }

		public Vector3Control get_devicePosition() { }

		public QuaternionControl get_deviceRotation() { }

		public ButtonControl get_graspFirm() { }

		public ButtonControl get_graspReady() { }

		public AxisControl get_graspValue() { }

		public ButtonControl get_isTracked() { }

		public PoseControl get_pinchPose() { }

		public Vector3Control get_pinchPosition() { }

		public ButtonControl get_pinchReady() { }

		public QuaternionControl get_pinchRotation() { }

		public ButtonControl get_pinchTouched() { }

		public AxisControl get_pinchValue() { }

		public PoseControl get_pointer() { }

		public ButtonControl get_pointerActivated() { }

		public ButtonControl get_pointerActivateReady() { }

		public AxisControl get_pointerActivateValue() { }

		public Vector3Control get_pointerPosition() { }

		public QuaternionControl get_pointerRotation() { }

		public PoseControl get_pokePose() { }

		public Vector3Control get_pokePosition() { }

		public QuaternionControl get_pokeRotation() { }

		public IntegerControl get_trackingState() { }

		private void set_devicePose(PoseControl value) { }

		private void set_devicePosition(Vector3Control value) { }

		private void set_deviceRotation(QuaternionControl value) { }

		private void set_graspFirm(ButtonControl value) { }

		private void set_graspReady(ButtonControl value) { }

		private void set_graspValue(AxisControl value) { }

		private void set_isTracked(ButtonControl value) { }

		private void set_pinchPose(PoseControl value) { }

		private void set_pinchPosition(Vector3Control value) { }

		private void set_pinchReady(ButtonControl value) { }

		private void set_pinchRotation(QuaternionControl value) { }

		private void set_pinchTouched(ButtonControl value) { }

		private void set_pinchValue(AxisControl value) { }

		private void set_pointer(PoseControl value) { }

		private void set_pointerActivated(ButtonControl value) { }

		private void set_pointerActivateReady(ButtonControl value) { }

		private void set_pointerActivateValue(AxisControl value) { }

		private void set_pointerPosition(Vector3Control value) { }

		private void set_pointerRotation(QuaternionControl value) { }

		private void set_pokePose(PoseControl value) { }

		private void set_pokePosition(Vector3Control value) { }

		private void set_pokeRotation(QuaternionControl value) { }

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

