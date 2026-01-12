using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:e3118b27-7454-4e84-929a-27a409b8239a
	public partial class GameLayerPanel
	{
		public const string Name = "GameLayerPanel";
		
		[SerializeField]
		public UnityEngine.UI.Image Img_Exp;
		[SerializeField]
		public UnityEngine.UI.Text Text_Level;
		[SerializeField]
		public UnityEngine.UI.Text Text_CurrentExp;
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
		public UnityEngine.UI.Button Btn_GoHome;
		[SerializeField]
		public UnityEngine.UI.Button Btn_SelectSkillPanel;
		[SerializeField]
		public UnityEngine.UI.Button Btn_OpenGameLog;
		[SerializeField]
		public UnityEngine.UI.Button Btn_CharacterAttributePanel;
		[SerializeField]
		public UnityEngine.UI.Button Btn_OpenInventory;
		[SerializeField]
		public UnityEngine.UI.Button Btn_OpenSelectLevel;
		[SerializeField]
		public UnityEngine.UI.Button Btn_OpenTalentTree;
		[SerializeField]
		public UnityEngine.UI.Button Btn_OpenQuestList;
		[SerializeField]
		public UnityEngine.UI.Button Btn_SelectCharacter;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Skill_1;
	// 	[SerializeField]
		public UnityEngine.UI.InputField Input_Skill;
		
		private GameLayerPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Img_Exp = null;
			Text_Level = null;
			Text_CurrentExp = null;
			Btn_Shop = null;
			Btn_Heroes = null;
			Btn_Inventory = null;
			Btn_Guild = null;
			Btn_Upgrade = null;
			Btn_Rune = null;
			Btn_GoHome = null;
			Btn_SelectSkillPanel = null;
			Btn_OpenGameLog = null;
			Btn_CharacterAttributePanel = null;
			Btn_OpenInventory = null;
			Btn_OpenSelectLevel = null;
			Btn_OpenTalentTree = null;
			Btn_OpenQuestList = null;
			Btn_SelectCharacter = null;
			Btn_Skill_1 = null;
			Input_Skill = null;
			
			mData = null;
		}
		
		public GameLayerPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		GameLayerPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new GameLayerPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
