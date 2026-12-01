//Type is in global namespace

public struct NoiseModule
{
	internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

	public bool enabled
	{
		 set { } //Length: 68
	}

	public float frequency
	{
		 set { } //Length: 76
	}

	public ParticleSystemNoiseQuality quality
	{
		 set { } //Length: 68
	}

	public MinMaxCurve strength
	{
		 set { } //Length: 112
	}

	private MinMaxCurveBlittable strengthBlittable
	{
		 set { } //Length: 68
	}

	internal NoiseModule(ParticleSystem particleSystem) { }

	public void set_enabled(bool value) { }

	public void set_frequency(float value) { }

	public void set_quality(ParticleSystemNoiseQuality value) { }

	public void set_strength(MinMaxCurve value) { }

	private void set_strengthBlittable(MinMaxCurveBlittable value) { }

	private static void set_strengthBlittable_Injected(ref NoiseModule _unity_self, in MinMaxCurveBlittable value) { }

}

