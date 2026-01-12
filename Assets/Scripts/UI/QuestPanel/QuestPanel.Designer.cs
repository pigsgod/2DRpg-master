using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:559de44e-2f58-4164-ae35-dbec3bf70ff5
	public partial class QuestPanel
	{
		public const string Name = "QuestPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Btn_Close;
		[SerializeField]
		public RectTransform Content;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Quest;
		[SerializeField]
		public RectTransform Go_Right;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_QuestDesc;
		[SerializeField]
		public RectTransform Go_Reward;
		[SerializeField]
		public XiaoBei.EmptySlot EmptySlot_1;
		[SerializeField]
		public XiaoBei.EmptySlot EmptySlot_2;
		[SerializeField]
		public XiaoBei.EmptySlot EmptySlot_3;
		[SerializeField]
		public XiaoBei.EmptySlot EmptySlot_4;
		[SerializeField]
		public XiaoBei.EmptySlot EmptySlot_5;
		[SerializeField]
		public XiaoBei.EmptySlot EmptySlot_6;
		[SerializeField]
		public UnityEngine.UI.Button Btn_QuestSubmit;
		
		private QuestPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Btn_Close = null;
			Content = null;
			Btn_Quest = null;
			Go_Right = null;
			Text_QuestDesc = null;
			Go_Reward = null;
			EmptySlot_1 = null;

			EmptySlot_2 = null;
			EmptySlot_3 = null;
			EmptySlot_4 = null;
			EmptySlot_5 = null;
			EmptySlot_6 = null;
			Btn_QuestSubmit = null;
			
			mData = null;
		}
		
		public QuestPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		QuestPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new QuestPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
