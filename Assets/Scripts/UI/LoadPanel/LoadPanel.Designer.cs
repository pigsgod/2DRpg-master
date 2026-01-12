using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:e2d3167a-7929-40bb-9ebd-d3d6f226ab67
	public partial class LoadPanel
	{
		public const string Name = "LoadPanel";
		
		[SerializeField]
		public UnityEngine.UI.Slider Slider_LoadingBar;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_LoadingValue;
		
		private LoadPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Slider_LoadingBar = null;
			Text_LoadingValue = null;
			
			mData = null;
		}
		
		public LoadPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		LoadPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new LoadPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
