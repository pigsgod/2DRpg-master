using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:3e6fe914-be1b-433e-8c7c-ac3924985fe9
	public partial class SelectLevelPanel
	{
		public const string Name = "SelectLevelPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Button_Back;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Stage_1;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Stage_2;
		
		private SelectLevelPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Button_Back = null;
			Btn_Stage_1 = null;
			Btn_Stage_2 = null;
			
			mData = null;
		}
		
		public SelectLevelPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		SelectLevelPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new SelectLevelPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
