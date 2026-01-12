using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:329423c3-1b1d-4b16-8e35-83fcaf3bca15
	public partial class ItemInfoPanel
	{
		public const string Name = "ItemInfoPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Mask;
	
		
		private ItemInfoPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Mask = null;
			
			mData = null;
		}
		
		public ItemInfoPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		ItemInfoPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new ItemInfoPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
