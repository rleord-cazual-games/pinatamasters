using System;
using UnityEngine;

[Serializable]
public class pinShadowScript : MonoBehaviour
{
	private Transform thisTransform;

	public LayerMask layerMaskGround;

	private RaycastHit rayHit;

	public Rigidbody targetPinRigidbody;

	public Transform targetPinTransform;

	public virtual void Start()
	{
		thisTransform = transform;
		targetPinTransform = targetPinRigidbody.transform;
	}

	public virtual void Update()
	{
		if (Physics.Raycast(targetPinRigidbody.position, -thisTransform.up, out rayHit, 100f, layerMaskGround))
		{
			thisTransform.position = rayHit.point;
		}
		if (Physics.Raycast(targetPinRigidbody.position + targetPinTransform.up * 3f, new Vector3(1.7f, -2f, -1f), out rayHit, 100f, layerMaskGround))
		{
			thisTransform.forward = rayHit.point - thisTransform.position;
		}
	}

	public virtual void Main()
	{
	}
}
