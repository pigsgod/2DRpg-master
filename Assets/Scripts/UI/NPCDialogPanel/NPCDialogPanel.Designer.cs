using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:bbca3f92-163a-4a3d-a098-95438d76978e
	public partial class NPCDialogPanel
	{
		public const string Name = "NPCDialogPanel";
		
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_Title;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Close;
		[SerializeField]
		public RectTransform Go_Main;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_DialogText;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Quest;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Shop;
		[SerializeField]
		public UnityEngine.UI.Button Btn_CharacterWarehouse;
		[SerializeField]
		public UnityEngine.UI.Button Btn_AccountWarehouse;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Decomposition;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Forge;
		[SerializeField]
		public XiaoBei.QuestListPanel Go_QuestListPanel;
		[SerializeField]
		public RectTransform Go_Quest_Content;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Quest_Item;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_QuestDesc;
		[SerializeField]
		public RectTransform Go_Reward;
		[SerializeField]
		public XiaoBei.EmptySlot EmptySlot;
		[SerializeField]
		public RectTransform Go_Item;
		[SerializeField]
		public UnityEngine.UI.Button Btn_QuestTake;
		[SerializeField]
		public UnityEngine.UI.Button Btn_QuestSubmit;
		[SerializeField]
		public XiaoBei.ForgingPanel Go_ForgingPanel;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Tab_1;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Tab_2;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_Forging_Tip;
		[SerializeField]
		public RectTransform Go_Condition;
		[SerializeField]
		public RectTransform Go_Materials_Coin;
		[SerializeField]
		public RectTransform Go_Materials_QiangHuaShi;
		[SerializeField]
		public RectTransform Go_Materials_JingLianShi;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Affirm;
		
		private NPCDialogPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Text_Title = null;
			Btn_Close = null;
			Go_Main = null;
			Text_DialogText = null;
			Btn_Quest = null;
			Btn_Shop = null;
			Btn_CharacterWarehouse = null;
			Btn_AccountWarehouse = null;
			Btn_Decomposition = null;
			Btn_Forge = null;
			Go_QuestListPanel = null;
			Go_Quest_Content = null;
			Btn_Quest_Item = null;
			Text_QuestDesc = null;
			Go_Reward = null;
			EmptySlot = null;
			Go_Item = null;
			Btn_QuestTake = null;
			Btn_QuestSubmit = null;
			Go_ForgingPanel = null;
			Btn_Tab_1 = null;
			Btn_Tab_2 = null;
			Text_Forging_Tip = null;
			Go_Condition = null;
			Go_Materials_Coin = null;
			Go_Materials_QiangHuaShi = null;
			Go_Materials_JingLianShi = null;
			Btn_Affirm = null;
			
			mData = null;
		}
		
		public NPCDialogPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		NPCDialogPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new NPCDialogPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
