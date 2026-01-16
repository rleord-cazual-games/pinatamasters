using System;
using UnityEngine;

[Serializable]
public class camRotateTry : MonoBehaviour
{
	private Vector3 firstpoint;

	private Vector3 secondpoint;

	private float xAngle;

	private float yAngle;

	private float xAngTemp;

	private float yAngTemp;

	public virtual void Start()
	{
		xAngle = 0f;
		yAngle = 0f;
		transform.rotation = Quaternion.Euler(yAngle, xAngle, 0f);
	}

	public virtual void Update()
	{
		if (Input.touchCount > 0)
		{
			if (Input.GetTouch(0).phase == TouchPhase.Began)
			{
				firstpoint = Input.GetTouch(0).position;
				xAngTemp = xAngle;
				yAngTemp = yAngle;
			}
			if (Input.GetTouch(0).phase == TouchPhase.Moved)
			{
				secondpoint = Input.GetTouch(0).position;
				xAngle = xAngTemp + (secondpoint.x - firstpoint.x) * 180f / (float)Screen.width;
				yAngle = yAngTemp - (secondpoint.y - firstpoint.y) * 90f / (float)Screen.height;
				transform.rotation = Quaternion.Euler(yAngle, xAngle, 0f);
			}
		}
	}

	public virtual void Main()
	{
	}
}
