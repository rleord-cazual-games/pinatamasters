using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class termScript : MonoBehaviour
{
	private RectTransform rectTransform;

	private Image uiImage;

	[NonSerialized]
	public static int termToShow;

	public Sprite[] termsTextures;

	private ParticleSystem particle;

	private int bounceEnd;

	private float bounceAccel;

	private float bounceConvert;

	private float bounceActualSize;

	private float bounceSizeAdd;

	public termScript()
	{
		termsTextures = new Sprite[5];
		bounceAccel = 0.6f;
		bounceConvert = 0.4f;
		bounceSizeAdd = 0.01f;
	}

	public virtual void Awake()
	{
		rectTransform = (RectTransform)GetComponent(typeof(RectTransform));
		uiImage = (Image)GetComponent(typeof(Image));
		particle = transform.parent.Find("ParticleParent/Particle").GetComponent<ParticleSystem>();
		float x = 1f - mainScript.btnAnimValue;
		Vector3 localScale = rectTransform.localScale;
		float num = (localScale.x = x);
		Vector3 vector = (rectTransform.localScale = localScale);
		float y = 1f - mainScript.btnAnimValue;
		Vector3 localScale2 = rectTransform.localScale;
		float num2 = (localScale2.y = y);
		Vector3 vector3 = (rectTransform.localScale = localScale2);
	}

	public virtual void OnEnable()
	{
		cancelInvokes();
		float x = termsTextures[termToShow].bounds.size.x * 100f;
		Vector2 sizeDelta = rectTransform.sizeDelta;
		float num = (sizeDelta.x = x);
		Vector2 vector = (rectTransform.sizeDelta = sizeDelta);
		float y = termsTextures[termToShow].bounds.size.y * 100f;
		Vector2 sizeDelta2 = rectTransform.sizeDelta;
		float num2 = (sizeDelta2.y = y);
		Vector2 vector3 = (rectTransform.sizeDelta = sizeDelta2);
		uiImage.sprite = termsTextures[termToShow];
		bounce(1);
		if (termToShow != 4)
		{
			particle.Play();
		}
	}

	public virtual void OnDisable()
	{
		cancelInvokes();
	}

	public virtual void Update()
	{
		float x = bounceActualSize;
		Vector3 localScale = rectTransform.localScale;
		float num = (localScale.x = x);
		Vector3 vector = (rectTransform.localScale = localScale);
		float y = bounceActualSize;
		Vector3 localScale2 = rectTransform.localScale;
		float num2 = (localScale2.y = y);
		Vector3 vector3 = (rectTransform.localScale = localScale2);
	}

	public virtual void bounce(int sizeEnd)
	{
		CancelInvoke("bounceInvoke");
		bounceEnd = sizeEnd;
		bounceActualSize = 0f;
		bounceSizeAdd = 0.01f;
		InvokeRepeating("bounceInvoke", 0.2f, 0.025f);
	}

	public virtual void bounceInvoke()
	{
		bounceSizeAdd = bounceSizeAdd * bounceAccel + ((float)bounceEnd - bounceActualSize) * bounceConvert;
		bounceActualSize += bounceSizeAdd;
		if (!(Mathf.Abs(bounceSizeAdd) >= 0.0001f))
		{
			CancelInvoke("bounceInvoke");
			InvokeRepeating("zoomOutInvoke", 1f, 0.025f);
		}
	}

	public virtual void zoomOutInvoke()
	{
		bounceActualSize -= 0.15f;
		if (!(bounceActualSize >= 0f))
		{
			bounceActualSize = 0f;
			CancelInvoke("zoomOutInvoke");
			gameObject.SetActive(false);
		}
	}

	public virtual void cancelInvokes()
	{
		CancelInvoke("bounceInvoke");
		CancelInvoke("zoomOutInvoke");
	}

	public virtual void Main()
	{
	}
}
