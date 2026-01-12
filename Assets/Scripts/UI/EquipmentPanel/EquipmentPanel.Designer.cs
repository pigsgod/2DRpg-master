using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:adff9af8-240b-4017-a24e-0c1c742532c6
	public partial class EquipmentPanel
	{
		public const string Name = "EquipmentPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Btn_Tab_Equipment;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Tab_Attribute;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Close;
		[SerializeField]
		public RectTransform Go_Equipment_Character;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_Name;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_Job;
		[SerializeField]
		public RectTransform Go_Item;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Rune;
		[SerializeField]
		public UnityEngine.UI.ScrollRect Go_Sc_AttributeInfo;
		[SerializeField]
		public XiaoBei.Go_EquipRunePanel Go_EquipRunePanel;
		[SerializeField]
		public RectTransform Go_Content;
		
		private EquipmentPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Btn_Tab_Equipment = null;
			Btn_Tab_Attribute = null;
			Btn_Close = null;
			Go_Equipment_Character = null;
			Text_Name = null;
			Text_Job = null;
			Go_Item = null;
			Btn_Rune = null;
			Go_Sc_AttributeInfo = null;
			Go_EquipRunePanel = null;
			Go_Content = null;
			
			mData = null;
		}
		
		public EquipmentPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		EquipmentPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new EquipmentPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
