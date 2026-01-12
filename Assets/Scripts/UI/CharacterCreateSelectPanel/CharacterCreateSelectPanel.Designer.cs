using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:221e79d6-e147-4858-9607-602f2828c98e
	public partial class CharacterCreateSelectPanel
	{
		public const string Name = "CharacterCreateSelectPanel";
		
		[SerializeField]
		public RectTransform Go_Character_Empty;
		[SerializeField]
		public RectTransform Go_Character_Info;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_CharacterName;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_JobName;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_Lv;
		[SerializeField]
		public UnityEngine.UI.Image Img_Select;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Confirm;
		[SerializeField]
		public UnityEngine.UI.Button Button_Back;
		
		private CharacterCreateSelectPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Go_Character_Empty = null;
			Go_Character_Info = null;
			Text_CharacterName = null;
			Text_JobName = null;
			Text_Lv = null;
			Img_Select = null;
			Btn_Confirm = null;
			Button_Back = null;
			
			mData = null;
		}
		
		public CharacterCreateSelectPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		CharacterCreateSelectPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new CharacterCreateSelectPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
