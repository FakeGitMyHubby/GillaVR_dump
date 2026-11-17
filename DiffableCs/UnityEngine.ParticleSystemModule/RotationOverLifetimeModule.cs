//Type is in global namespace

public struct RotationOverLifetimeModule
{
	internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

	public bool enabled
	{
		[NativeMethod(ThrowsException = True)]
		 set { } //Length: 68
	}

	public bool separateAxes
	{
		[NativeMethod(ThrowsException = True)]
		 set { } //Length: 68
	}

	public MinMaxCurve x
	{
		 set { } //Length: 112
	}

	[NativeName("X")]
	private MinMaxCurveBlittable xBlittable
	{
		[NativeMethod(ThrowsException = True)]
		 set { } //Length: 68
	}

	public MinMaxCurve y
	{
		 set { } //Length: 112
	}

	[NativeName("Y")]
	private MinMaxCurveBlittable yBlittable
	{
		[NativeMethod(ThrowsException = True)]
		 set { } //Length: 68
	}

	public MinMaxCurve z
	{
		 set { } //Length: 112
	}

	[NativeName("Z")]
	private MinMaxCurveBlittable zBlittable
	{
		[NativeMethod(ThrowsException = True)]
		 set { } //Length: 68
	}

	internal RotationOverLifetimeModule(ParticleSystem particleSystem) { }

	[NativeMethod(ThrowsException = True)]
	public void set_enabled(bool value) { }

	[NativeMethod(ThrowsException = True)]
	public void set_separateAxes(bool value) { }

	public void set_x(MinMaxCurve value) { }

	[NativeMethod(ThrowsException = True)]
	private void set_xBlittable(MinMaxCurveBlittable value) { }

	private static void set_xBlittable_Injected(ref RotationOverLifetimeModule _unity_self, in MinMaxCurveBlittable value) { }

	public void set_y(MinMaxCurve value) { }

	[NativeMethod(ThrowsException = True)]
	private void set_yBlittable(MinMaxCurveBlittable value) { }

	private static void set_yBlittable_Injected(ref RotationOverLifetimeModule _unity_self, in MinMaxCurveBlittable value) { }

	public void set_z(MinMaxCurve value) { }

	[NativeMethod(ThrowsException = True)]
	private void set_zBlittable(MinMaxCurveBlittable value) { }

	private static void set_zBlittable_Injected(ref RotationOverLifetimeModule _unity_self, in MinMaxCurveBlittable value) { }

}

