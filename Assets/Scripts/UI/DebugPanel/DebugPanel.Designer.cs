using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:43f75309-563d-4ae3-9147-1168a8ad7c5c
	public partial class DebugPanel
	{
		public const string Name = "DebugPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Btn_Close;
		[SerializeField]
		public UnityEngine.UI.Button Btn_获取所有物品到背包;
		
		private DebugPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Btn_Close = null;
			Btn_获取所有物品到背包 = null;
			
			mData = null;
		}
		
		public DebugPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		DebugPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new DebugPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
