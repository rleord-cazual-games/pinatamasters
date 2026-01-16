using System;
using UnityEngine;

[Serializable]
public class particleOnPause : MonoBehaviour
{
	private ParticleSystem _ps;

	public virtual void Awake()
	{
		_ps = GetComponent<ParticleSystem>();
	}

	public virtual void OnEnable()
	{
		_ps.Simulate(Time.unscaledDeltaTime, false, true);
	}

	public virtual void Update()
	{
		_ps.Simulate(Time.unscaledDeltaTime, false, false);
	}

	public virtual void Main()
	{
	}
}
