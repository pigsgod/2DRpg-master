using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:7bdafa21-bd19-4629-9b9e-f735a9e9ecc9
	public partial class WarehousePanel
	{
		public const string Name = "WarehousePanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Btn_Tab_1;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Tab_2;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Tab_3;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Tab_4;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Tab_5;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Close;
		[SerializeField]
		public RectTransform Go_Content;
		
		private WarehousePanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Btn_Tab_1 = null;
			Btn_Tab_2 = null;
			Btn_Tab_3 = null;
			Btn_Tab_4 = null;
			Btn_Tab_5 = null;
			Btn_Close = null;
			Go_Content = null;
			
			mData = null;
		}
		
		public WarehousePanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		WarehousePanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new WarehousePanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
