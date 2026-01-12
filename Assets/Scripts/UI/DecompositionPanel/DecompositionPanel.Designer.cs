using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:775ac3a2-2ad3-4932-9bd5-24a759d9cdb0
	public partial class DecompositionPanel
	{
		public const string Name = "DecompositionPanel";
		
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_Title;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Close;
		[SerializeField]
		public UnityEngine.UI.ToggleGroup Grid;
		[SerializeField]
		public UnityEngine.UI.Toggle Toggle_All;
		[SerializeField]
		public UnityEngine.UI.Toggle Toggle_General;
		[SerializeField]
		public UnityEngine.UI.Toggle Toggle_Good;
		[SerializeField]
		public UnityEngine.UI.Toggle Toggle_Excellent;
		[SerializeField]
		public UnityEngine.UI.Toggle Toggle_Uncommon;
		[SerializeField]
		public UnityEngine.UI.Toggle Toggle_Tale;
		[SerializeField]
		public UnityEngine.UI.Toggle Toggle_Epic;
		[SerializeField]
		public UnityEngine.UI.Toggle Toggle_DarkGold;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Submit;
		
		private DecompositionPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Text_Title = null;
			Btn_Close = null;
			Grid = null;
			Toggle_All = null;
			Toggle_General = null;
			Toggle_Good = null;
			Toggle_Excellent = null;
			Toggle_Uncommon = null;
			Toggle_Tale = null;
			Toggle_Epic = null;
			Toggle_DarkGold = null;
			Btn_Submit = null;
			
			mData = null;
		}
		
		public DecompositionPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		DecompositionPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new DecompositionPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
