using System;
using UnityEngine;

[Serializable]
public class tooltipScript : MonoBehaviour
{
	private RectTransform rectTransform;

	public bool animAlpha;

	private CanvasGroup canvasGroupComponent;

	private float dtTimeAtLastFrame;

	private float dtTimeAtCurrentFrame;

	private float deltaTimeCustom;

	private float animValue;

	private float animTarget;

	private float animVel;

	public virtual void Start()
	{
		rectTransform = (RectTransform)GetComponent(typeof(RectTransform));
		canvasGroupComponent = (CanvasGroup)GetComponent(typeof(CanvasGroup));
		float num = 0f;
		Vector3 localScale = rectTransform.localScale;
		float num2 = (localScale.y = num);
		Vector3 vector = (rectTransform.localScale = localScale);
		float x = num;
		Vector3 localScale2 = rectTransform.localScale;
		float num3 = (localScale2.x = x);
		Vector3 vector3 = (rectTransform.localScale = localScale2);
	}

	public virtual void Update()
	{
		dtTimeAtCurrentFrame = Time.realtimeSinceStartup;
		deltaTimeCustom = dtTimeAtCurrentFrame - dtTimeAtLastFrame;
		dtTimeAtLastFrame = dtTimeAtCurrentFrame;
		animValue = Mathf.SmoothDamp(animValue, animTarget, ref animVel, 0.08f, float.PositiveInfinity, deltaTimeCustom);
		if (animAlpha)
		{
			canvasGroupComponent.alpha = animValue;
		}
		float num = animValue;
		Vector3 localScale = rectTransform.localScale;
		float num2 = (localScale.y = num);
		Vector3 vector = (rectTransform.localScale = localScale);
		float x = num;
		Vector3 localScale2 = rectTransform.localScale;
		float num3 = (localScale2.x = x);
		Vector3 vector3 = (rectTransform.localScale = localScale2);
	}

	public virtual void toggleTooltip()
	{
		if (animTarget == 1f)
		{
			animTarget = 0f;
		}
		else if (animTarget == 0f)
		{
			animTarget = 1f;
		}
	}

	public virtual void showTooltip()
	{
		animTarget = 1f;
	}

	public virtual void hideTooltip()
	{
		animTarget = 0f;
	}

	public virtual void Main()
	{
	}
}
