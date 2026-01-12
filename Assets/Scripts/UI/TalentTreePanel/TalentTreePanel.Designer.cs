using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:2c2b20c8-4657-4239-8c74-3cd09b3df459
	public partial class TalentTreePanel
	{
		public const string Name = "TalentTreePanel";
		
		[SerializeField]
		public UnityEngine.UI.Slider Scale_Slider;
		[SerializeField]
		public RectTransform Content;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Close;
		[SerializeField]
		public UnityEngine.UI.Button Btn_ShowTip;
		[SerializeField]
		public UnityEngine.UI.Button Btn_HideTip;
		[SerializeField]
		public RectTransform Go_TipContent;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_TelentCount;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Mask;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_Title;
		[SerializeField]
		public RectTransform Go_Content;
		[SerializeField]
		public UnityEngine.UI.Image Img_Icon;
		[SerializeField]
		public TMPro.TextMeshProUGUI TMP_Level;
		[SerializeField]
		public TMPro.TextMeshProUGUI TMP_Desc;
		[SerializeField]
		public UnityEngine.UI.Button Btn_LevelUp;
		[SerializeField]
		public UnityEngine.UI.Button Btn_LevelDown;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Learning;
		
		private TalentTreePanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Scale_Slider = null;
			Content = null;
			Btn_Close = null;
			Btn_ShowTip = null;
			Btn_HideTip = null;
			Go_TipContent = null;
			Text_TelentCount = null;
			Btn_Mask = null;
			Text_Title = null;
			Go_Content = null;
			Img_Icon = null;
			TMP_Level = null;
			TMP_Desc = null;
			Btn_LevelUp = null;
			Btn_LevelDown = null;
			Btn_Learning = null;
			
			mData = null;
		}
		
		public TalentTreePanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		TalentTreePanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new TalentTreePanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
