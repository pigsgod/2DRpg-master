using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:35d9be58-d360-47f6-a10d-377c00e51c0f
	public partial class MainPanel
	{
		public const string Name = "MainPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Button_Top_Setting;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Shop;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Heroes;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Inventory;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Guild;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Upgrade;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Rune;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Play;
		[SerializeField]
		public UnityEngine.UI.Button Btn_BossDungeon;
		
		private MainPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Button_Top_Setting = null;
			Btn_Shop = null;
			Btn_Heroes = null;
			Btn_Inventory = null;
			Btn_Guild = null;
			Btn_Upgrade = null;
			Btn_Rune = null;
			Btn_Play = null;
			Btn_BossDungeon = null;
			
			mData = null;
		}
		
		public MainPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		MainPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new MainPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
