using System;
using UnityEngine;

[Serializable]
public class pingPongAnimUi : MonoBehaviour
{
	private RectTransform rectTransform;

	private float startPosX;

	public bool isFlipped;

	public float speed;

	public float distance;

	public pingPongAnimUi()
	{
		speed = 30f;
		distance = 10f;
	}

	public virtual void Awake()
	{
		rectTransform = (RectTransform)GetComponent(typeof(RectTransform));
		startPosX = rectTransform.anchoredPosition.x;
	}

	public virtual void Update()
	{
		if (isFlipped)
		{
			float x = startPosX + (Mathf.PingPong(Time.realtimeSinceStartup * speed, distance) - distance / 2f);
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			float num = (anchoredPosition.x = x);
			Vector2 vector = (rectTransform.anchoredPosition = anchoredPosition);
		}
		else
		{
			float x2 = startPosX - (Mathf.PingPong(Time.realtimeSinceStartup * speed, distance) - distance / 2f);
			Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
			float num2 = (anchoredPosition2.x = x2);
			Vector2 vector3 = (rectTransform.anchoredPosition = anchoredPosition2);
		}
	}

	public virtual void Main()
	{
	}
}
