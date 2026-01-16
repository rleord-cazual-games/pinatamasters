using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class ballSelectScaleAnim : MonoBehaviour
{
	private Transform thisTransform;

	private float animValue;

	private float animTarget;

	private float animVel;

	private int intName;

	public ballSelectScaleAnim()
	{
		animValue = 1f;
		animTarget = 1f;
	}

	public virtual void Start()
	{
		thisTransform = transform;
		intName = UnityBuiltins.parseInt(name);
	}

	public virtual void Update()
	{
		animValue = Mathf.SmoothDamp(animValue, animTarget, ref animVel, 0.1f);
		thisTransform.localScale = new Vector3(animValue, animValue, animValue);
		if (mainScript.ballSelectMoveGroupTarget == 0f)
		{
			if (intName < 8)
			{
				float z = (float)(intName * -2) + mainScript.ballSelectMoveGroupValue * 8f * 2f;
				Vector3 localPosition = thisTransform.localPosition;
				float num = (localPosition.z = z);
				Vector3 vector = (thisTransform.localPosition = localPosition);
				if (!(thisTransform.localPosition.z >= 0.8f))
				{
					animTarget = 1f;
				}
				return;
			}
			float z2 = -16f + mainScript.ballSelectMoveGroupValue * (float)((8 - (intName - 8)) * 2);
			Vector3 localPosition2 = thisTransform.localPosition;
			float num2 = (localPosition2.z = z2);
			Vector3 vector3 = (thisTransform.localPosition = localPosition2);
			if (!(thisTransform.localPosition.z >= -14f))
			{
				animTarget = 0f;
			}
			if (!(animValue >= 0.005f))
			{
				gameObject.SetActive(false);
			}
		}
		else if (intName < 8)
		{
			float z3 = (float)(intName * -2) + mainScript.ballSelectMoveGroupValue * (float)(intName * 2 + 2);
			Vector3 localPosition3 = thisTransform.localPosition;
			float num3 = (localPosition3.z = z3);
			Vector3 vector5 = (thisTransform.localPosition = localPosition3);
			if (!(thisTransform.localPosition.z <= -2f))
			{
				animTarget = 0f;
			}
			if (!(animValue >= 0.005f))
			{
				gameObject.SetActive(false);
			}
		}
		else
		{
			float z4 = (float)(intName * -2) + mainScript.ballSelectMoveGroupValue * 8f * 2f;
			Vector3 localPosition4 = thisTransform.localPosition;
			float num4 = (localPosition4.z = z4);
			Vector3 vector7 = (thisTransform.localPosition = localPosition4);
			if (!(thisTransform.localPosition.z <= -14.8f))
			{
				animTarget = 1f;
			}
		}
	}

	public virtual void Main()
	{
	}
}
