using System;
using UnityEngine;

[Serializable]
public class blinkingText : MonoBehaviour
{
	private CanvasGroup canvasGroupComponent;

	public virtual void Awake()
	{
		canvasGroupComponent = (CanvasGroup)GetComponent(typeof(CanvasGroup));
	}

	public virtual void Update()
	{
		canvasGroupComponent.alpha = Mathf.PingPong(Time.time * 2f, 0.5f) + 0.5f;
	}

	public virtual void Main()
	{
	}
}
