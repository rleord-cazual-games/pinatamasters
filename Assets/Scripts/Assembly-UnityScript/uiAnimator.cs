using System;
using UnityEngine;

[Serializable]
public class uiAnimator : MonoBehaviour
{
	private RectTransform rectTransform;

	private float targetPosX;

	private float targetPosY;

	public bool animX;

	public bool animY;

	public bool animScaleX;

	public bool animScaleY;

	public bool isGameName;

	public bool animAlpha;

	private CanvasGroup canvasGroupComponent;

	public bool affectedByBannerAd;

	public virtual void Start()
	{
		rectTransform = (RectTransform)GetComponent(typeof(RectTransform));
		if (animAlpha)
		{
			canvasGroupComponent = (CanvasGroup)GetComponent(typeof(CanvasGroup));
			canvasGroupComponent.alpha = 1f - mainScript.btnAnimValue;
		}
		if (animScaleX)
		{
			float x = 1f - mainScript.btnAnimValue;
			Vector3 localScale = rectTransform.localScale;
			float num = (localScale.x = x);
			Vector3 vector = (rectTransform.localScale = localScale);
		}
		if (animScaleY)
		{
			float y = 1f - mainScript.btnAnimValue;
			Vector3 localScale2 = rectTransform.localScale;
			float num2 = (localScale2.y = y);
			Vector3 vector3 = (rectTransform.localScale = localScale2);
		}
		if (isGameName)
		{
			targetPosY = rectTransform.anchoredPosition.y;
			float y2 = targetPosY - mainScript.gameNamePos * targetPosY;
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			float num3 = (anchoredPosition.y = y2);
			Vector2 vector5 = (rectTransform.anchoredPosition = anchoredPosition);
			return;
		}
		if (animX)
		{
			targetPosX = rectTransform.anchoredPosition.x;
			float x2 = targetPosX - mainScript.btnAnimValue * targetPosX;
			Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
			float num4 = (anchoredPosition2.x = x2);
			Vector2 vector7 = (rectTransform.anchoredPosition = anchoredPosition2);
		}
		if (animY || affectedByBannerAd)
		{
			targetPosY = rectTransform.anchoredPosition.y;
			float y3 = targetPosY - mainScript.btnAnimValue * targetPosY;
			Vector2 anchoredPosition3 = rectTransform.anchoredPosition;
			float num5 = (anchoredPosition3.y = y3);
			Vector2 vector9 = (rectTransform.anchoredPosition = anchoredPosition3);
		}
	}

	public virtual void Update()
	{
		if (mainScript.bAnimateGui)
		{
			if (animAlpha)
			{
				canvasGroupComponent.alpha = 1f - mainScript.btnAnimValue;
			}
			if (animScaleX)
			{
				float x = 1f - mainScript.btnAnimValue;
				Vector3 localScale = rectTransform.localScale;
				float num = (localScale.x = x);
				Vector3 vector = (rectTransform.localScale = localScale);
			}
			if (animScaleY)
			{
				float y = 1f - mainScript.btnAnimValue;
				Vector3 localScale2 = rectTransform.localScale;
				float num2 = (localScale2.y = y);
				Vector3 vector3 = (rectTransform.localScale = localScale2);
			}
			if (isGameName)
			{
				float y2 = targetPosY - mainScript.gameNamePos * (targetPosY * 1.1f);
				Vector2 anchoredPosition = rectTransform.anchoredPosition;
				float num3 = (anchoredPosition.y = y2);
				Vector2 vector5 = (rectTransform.anchoredPosition = anchoredPosition);
			}
			if (animX)
			{
				float x2 = targetPosX - mainScript.btnAnimValue * (targetPosX * 1.1f);
				Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
				float num4 = (anchoredPosition2.x = x2);
				Vector2 vector7 = (rectTransform.anchoredPosition = anchoredPosition2);
			}
			if (animY)
			{
				float y3 = targetPosY - mainScript.btnAnimValue * (targetPosY * 1.1f);
				Vector2 anchoredPosition3 = rectTransform.anchoredPosition;
				float num5 = (anchoredPosition3.y = y3);
				Vector2 vector9 = (rectTransform.anchoredPosition = anchoredPosition3);
			}
		}
		if (affectedByBannerAd)
		{
			float y4 = targetPosY - mainScript.btnAnimValue * (targetPosY * 1.1f) + (float)mainScript.adDisplacement;
			Vector2 anchoredPosition4 = rectTransform.anchoredPosition;
			float num6 = (anchoredPosition4.y = y4);
			Vector2 vector11 = (rectTransform.anchoredPosition = anchoredPosition4);
		}
	}

	public virtual void Main()
	{
	}
}
