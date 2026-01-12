using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:6d302b85-39ee-45a9-ba62-39ce44191268
	public partial class MessageBoxPanel
	{
		public const string Name = "MessageBoxPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Btn_Close;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_Content;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Green;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Gray;
		
		private MessageBoxPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Btn_Close = null;
			Text_Content = null;
			Btn_Green = null;
			Btn_Gray = null;
			
			mData = null;
		}
		
		public MessageBoxPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		MessageBoxPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new MessageBoxPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
