namespace UnityEngine.InputSystem.Android.LowLevel;

internal struct AndroidSensorState : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<AndroidAxis, string> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <ToString>b__8_0(AndroidAxis i) { }

	}

	public static FourCC kFormat; //Field offset: 0x0
	[FixedBuffer(typeof(float), 16)]
	[InputControl(name = "rotation", layout = "Quaternion", processors = "AndroidCompensateRotation", variants = "GeomagneticRotationVector")]
	[InputControl(name = "stepCounter", layout = "Integer", variants = "StepCounter")]
	[InputControl(name = "attitude", layout = "Quaternion", processors = "AndroidCompensateRotation", variants = "GameRotationVector")]
	[InputControl(name = "ambientTemperature", layout = "Axis", variants = "AmbientTemperature")]
	[InputControl(name = "relativeHumidity", layout = "Axis", variants = "RelativeHumidity")]
	[InputControl(name = "attitude", layout = "Quaternion", processors = "AndroidCompensateRotation", variants = "RotationVector")]
	[InputControl(name = "rate", layout = "Axis", variants = "HeartRate")]
	[InputControl(name = "acceleration", layout = "Vector3", processors = "AndroidCompensateDirection", variants = "LinearAcceleration")]
	[InputControl(name = "distance", layout = "Axis", variants = "Proximity")]
	[InputControl(name = "atmosphericPressure", layout = "Axis", variants = "Pressure")]
	[InputControl(name = "lightLevel", layout = "Axis", variants = "Light")]
	[InputControl(name = "angularVelocity", layout = "Vector3", processors = "CompensateDirection", variants = "Gyroscope")]
	[InputControl(name = "magneticField", layout = "Vector3", variants = "MagneticField")]
	[InputControl(name = "acceleration", layout = "Vector3", processors = "AndroidCompensateDirection", variants = "Accelerometer")]
	[InputControl(name = "gravity", layout = "Vector3", processors = "AndroidCompensateDirection", variants = "Gravity")]
	[InputControl(name = "angle", layout = "Axis", variants = "HingeAngle")]
	public <data>e__FixedBuffer data; //Field offset: 0x0

	public FourCC format
	{
		 get { } //Length: 88
	}

	private static AndroidSensorState() { }

	public FourCC get_format() { }

	public AndroidSensorState WithData(float[] data) { }

}

