using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class setTextFromVariable : MonoBehaviour
{
	public GameObject targetGameObject;

	public string targetScript;

	public string targetVariable;

	public virtual void OnEnable()
	{
		Type type = targetGameObject.GetComponent(targetScript).GetType();
		FieldInfo field = type.GetField(targetVariable);
		((Text)GetComponent(typeof(Text))).text = field.GetValue(targetGameObject.GetComponent(targetScript)) + string.Empty;
	}

	public virtual void Main()
	{
	}
}
