using System;
using UnityEngine;

[Serializable]
public class pingPongAnimObjects : MonoBehaviour
{
	private Transform thisTransform;

	private Vector3 startPos;

	public bool isFlipped;

	public bool x;

	public bool y;

	public bool z;

	public float speed;

	public float distance;

	public pingPongAnimObjects()
	{
		speed = 30f;
		distance = 10f;
	}

	public virtual void Awake()
	{
		thisTransform = transform;
		startPos = thisTransform.localPosition;
	}

	public virtual void Update()
	{
		if (isFlipped)
		{
			if (x)
			{
				float num = startPos.x + (Mathf.PingPong(Time.realtimeSinceStartup * speed, distance) - distance / 2f);
				Vector3 localPosition = thisTransform.localPosition;
				float num2 = (localPosition.x = num);
				Vector3 vector = (thisTransform.localPosition = localPosition);
			}
			if (y)
			{
				float num3 = startPos.y + (Mathf.PingPong(Time.realtimeSinceStartup * speed, distance) - distance / 2f);
				Vector3 localPosition2 = thisTransform.localPosition;
				float num4 = (localPosition2.y = num3);
				Vector3 vector3 = (thisTransform.localPosition = localPosition2);
			}
			if (z)
			{
				float num5 = startPos.z + (Mathf.PingPong(Time.realtimeSinceStartup * speed, distance) - distance / 2f);
				Vector3 localPosition3 = thisTransform.localPosition;
				float num6 = (localPosition3.z = num5);
				Vector3 vector5 = (thisTransform.localPosition = localPosition3);
			}
		}
		else
		{
			if (x)
			{
				float num7 = startPos.x - (Mathf.PingPong(Time.realtimeSinceStartup * speed, distance) - distance / 2f);
				Vector3 localPosition4 = thisTransform.localPosition;
				float num8 = (localPosition4.x = num7);
				Vector3 vector7 = (thisTransform.localPosition = localPosition4);
			}
			if (y)
			{
				float num9 = startPos.y - (Mathf.PingPong(Time.realtimeSinceStartup * speed, distance) - distance / 2f);
				Vector3 localPosition5 = thisTransform.localPosition;
				float num10 = (localPosition5.y = num9);
				Vector3 vector9 = (thisTransform.localPosition = localPosition5);
			}
			if (z)
			{
				float num11 = startPos.z - (Mathf.PingPong(Time.realtimeSinceStartup * speed, distance) - distance / 2f);
				Vector3 localPosition6 = thisTransform.localPosition;
				float num12 = (localPosition6.z = num11);
				Vector3 vector11 = (thisTransform.localPosition = localPosition6);
			}
		}
	}

	public virtual void Main()
	{
	}
}
