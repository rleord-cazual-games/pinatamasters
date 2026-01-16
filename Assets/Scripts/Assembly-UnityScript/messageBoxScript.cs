using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class messageBoxScript : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024resizeTheMessage_0024239 : GenericGenerator<WaitForEndOfFrame>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForEndOfFrame>, IEnumerator
		{
			internal messageBoxScript _0024self__0024240;

			public _0024(messageBoxScript self_)
			{
				_0024self__0024240 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__0024240.messageTextComp.text = msgText;
					result = (Yield(2, new WaitForEndOfFrame()) ? 1 : 0);
					break;
				case 2:
					_0024self__0024240.messageTextLayoutElementComp.preferredHeight = _0024self__0024240.messageTextComp.preferredHeight;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal messageBoxScript _0024self__0024241;

		public _0024resizeTheMessage_0024239(messageBoxScript self_)
		{
			_0024self__0024241 = self_;
		}

		public override IEnumerator<WaitForEndOfFrame> GetEnumerator()
		{
			return new _0024(_0024self__0024241);
		}
	}

	[NonSerialized]
	public static string msgText = string.Empty;

	[NonSerialized]
	public static string msgConfirmCallback1 = string.Empty;

	[NonSerialized]
	public static string msgConfirmCallback2 = string.Empty;

	[NonSerialized]
	public static MESSAGE_TYPE messageType = MESSAGE_TYPE.OK;

	[NonSerialized]
	public static string[] msgBtnsText = new string[2] { "CANCEL", "YES" };

	private Text messageTextComp;

	private LayoutElement messageTextLayoutElementComp;

	private Text btnTextComp1;

	private Text btnTextComp2;

	private GameObject btnObj1;

	private GameObject btnObj2;

	private GameObject okBtnObj;

	public virtual void Awake()
	{
		messageTextComp = (Text)GetComponent(typeof(Text));
		messageTextLayoutElementComp = (LayoutElement)GetComponent(typeof(LayoutElement));
		btnTextComp1 = (Text)GameObject.Find("Canvas/MessageBox/BG/Buttons/Btn1/Text").GetComponent(typeof(Text));
		btnTextComp2 = (Text)GameObject.Find("Canvas/MessageBox/BG/Buttons/Btn2/Text").GetComponent(typeof(Text));
		btnObj1 = GameObject.Find("Canvas/MessageBox/BG/Buttons/Btn1");
		btnObj2 = GameObject.Find("Canvas/MessageBox/BG/Buttons/Btn2");
		okBtnObj = GameObject.Find("Canvas/MessageBox/BG/Buttons/OkBtn");
	}

	public virtual void OnEnable()
	{
		if (messageType == MESSAGE_TYPE.OK)
		{
			btnObj1.SetActive(false);
			btnObj2.SetActive(false);
			okBtnObj.SetActive(true);
		}
		else
		{
			btnObj1.SetActive(true);
			btnObj2.SetActive(true);
			okBtnObj.SetActive(false);
			btnTextComp1.text = msgBtnsText[0];
			btnTextComp2.text = msgBtnsText[1];
		}
		StartCoroutine_Auto(resizeTheMessage());
	}

	public virtual IEnumerator resizeTheMessage()
	{
		return new _0024resizeTheMessage_0024239(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
