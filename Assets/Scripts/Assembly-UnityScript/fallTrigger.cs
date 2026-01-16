using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class fallTrigger : MonoBehaviour
{
	private mainScript mainScriptScript;

	public virtual void Start()
	{
		mainScriptScript = (mainScript)GameObject.Find("ball").GetComponent("mainScript");
	}

	public virtual void OnTriggerExit(Collider collision)
	{
		if (collision.GetComponent<Collider>().tag == "pinTag")
		{
			mainScriptScript.fallTriggerOnExit(UnityBuiltins.parseInt(collision.GetComponent<Collider>().name.Substring(3, Extensions.get_length(collision.GetComponent<Collider>().name) - 3)));
		}
	}

	public virtual void Main()
	{
	}
}
