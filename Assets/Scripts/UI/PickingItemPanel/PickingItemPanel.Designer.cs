using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:b0faa655-a8ee-4529-8c62-5151d171c60d
	public partial class PickingItemPanel
	{
		public const string Name = "PickingItemPanel";
		
		[SerializeField]
		public RectTransform Content;


		
		private PickingItemPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Content = null;

			mData = null;
		}
		
		public PickingItemPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		PickingItemPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new PickingItemPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
