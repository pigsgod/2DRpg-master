using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:a40a9509-6de7-4d95-8d0e-981c596ccd90
	public partial class InventoryPanel
	{
		public const string Name = "InventoryPanel";
		
		[SerializeField]
		public RectTransform Pos_Inventory_Contents;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Neaten;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Dilatation;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_InventoryValue;
		[SerializeField]
		public UnityEngine.UI.Image Img_Dilatation;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Close;
		
		private InventoryPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Pos_Inventory_Contents = null;
			Btn_Neaten = null;
			Btn_Dilatation = null;
			Text_InventoryValue = null;
			Img_Dilatation = null;
			Btn_Close = null;
			
			mData = null;
		}
		
		public InventoryPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		InventoryPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new InventoryPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
