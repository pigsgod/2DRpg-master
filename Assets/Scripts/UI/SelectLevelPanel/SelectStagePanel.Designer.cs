using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:9cc9e7ea-2227-4706-8739-4726866ba02d
	public partial class SelectStagePanel
	{
		public const string Name = "SelectStagePanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Button_Back;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Stage_1;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Stage_2;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Stage_3;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Stage_4;
		
		private SelectStagePanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Button_Back = null;
			Btn_Stage_1 = null;
			Btn_Stage_2 = null;
			Btn_Stage_3 = null;
			Btn_Stage_4 = null;
			
			mData = null;
		}
		
		public SelectStagePanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		SelectStagePanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new SelectStagePanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
