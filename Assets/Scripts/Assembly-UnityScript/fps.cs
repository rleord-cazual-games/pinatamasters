using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class fps : MonoBehaviour
{
	private float updateInterval;

	private float accum;

	private float frames;

	private float timeleft;

	private Text textComp;

	[NonSerialized]
	public static string prefixForDebug = string.Empty;

	public fps()
	{
		updateInterval = 0.5f;
	}

	public virtual void Start()
	{
		timeleft = updateInterval;
		textComp = (Text)GetComponent(typeof(Text));
	}

	public virtual void Update()
	{
		timeleft -= Time.deltaTime;
		accum += Time.timeScale / Time.deltaTime;
		frames += 1f;
		if (!(timeleft > 0f))
		{
			textComp.text = prefixForDebug + "  " + (accum / frames).ToString("f2");
			timeleft = updateInterval;
			accum = 0f;
			frames = 0f;
		}
	}

	public virtual void Main()
	{
	}
}
