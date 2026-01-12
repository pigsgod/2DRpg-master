using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:9d3983be-4d1b-4eb9-b9ed-34fbf560ef52
	public partial class SettingPanel
	{
		public const string Name = "SettingPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Button_Back;
		
		private SettingPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Button_Back = null;
			
			mData = null;
		}
		
		public SettingPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		SettingPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new SettingPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
