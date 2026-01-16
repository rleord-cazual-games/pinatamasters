using System;
using UnityEngine;

[Serializable]
public class uiAnimForObjects : MonoBehaviour
{
	private Transform thisTransform;

	public bool animScaleX;

	public bool animScaleY;

	public bool animScaleZ;

	public virtual void Start()
	{
		thisTransform = transform;
		if (animScaleX)
		{
			float x = 1f - mainScript.btnAnimValue;
			Vector3 localScale = thisTransform.localScale;
			float num = (localScale.x = x);
			Vector3 vector = (thisTransform.localScale = localScale);
		}
		if (animScaleY)
		{
			float y = 1f - mainScript.btnAnimValue;
			Vector3 localScale2 = thisTransform.localScale;
			float num2 = (localScale2.y = y);
			Vector3 vector3 = (thisTransform.localScale = localScale2);
		}
		if (animScaleZ)
		{
			float z = 1f - mainScript.btnAnimValue;
			Vector3 localScale3 = thisTransform.localScale;
			float num3 = (localScale3.z = z);
			Vector3 vector5 = (thisTransform.localScale = localScale3);
		}
	}

	public virtual void Update()
	{
		if (animScaleX)
		{
			float x = 1f - mainScript.btnAnimValue;
			Vector3 localScale = thisTransform.localScale;
			float num = (localScale.x = x);
			Vector3 vector = (thisTransform.localScale = localScale);
		}
		if (animScaleY)
		{
			float y = 1f - mainScript.btnAnimValue;
			Vector3 localScale2 = thisTransform.localScale;
			float num2 = (localScale2.y = y);
			Vector3 vector3 = (thisTransform.localScale = localScale2);
		}
		if (animScaleZ)
		{
			float z = 1f - mainScript.btnAnimValue;
			Vector3 localScale3 = thisTransform.localScale;
			float num3 = (localScale3.z = z);
			Vector3 vector5 = (thisTransform.localScale = localScale3);
		}
	}

	public virtual void Main()
	{
	}
}
