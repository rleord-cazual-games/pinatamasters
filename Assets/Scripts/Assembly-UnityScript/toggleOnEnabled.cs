using System;
using System.Reflection;
using Boo.Lang.Runtime;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class toggleOnEnabled : MonoBehaviour
{
	public GameObject targetGameObject;

	public string targetScript;

	public string targetVariable;

	public virtual void OnEnable()
	{
		Type type = targetGameObject.GetComponent(targetScript).GetType();
		FieldInfo field = type.GetField(targetVariable);
		((Toggle)GetComponent(typeof(Toggle))).isOn = RuntimeServices.UnboxBoolean(field.GetValue(targetGameObject.GetComponent(targetScript)));
	}

	public virtual void Main()
	{
	}
}
