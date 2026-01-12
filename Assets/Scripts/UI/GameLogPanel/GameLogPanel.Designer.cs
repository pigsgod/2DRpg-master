using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:8a8a0f99-c3b9-401b-9ae2-6f70a1045de4
	public partial class GameLogPanel
	{
		public const string Name = "GameLogPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Btn_Mask;
		[SerializeField]
		public UnityEngine.UI.Button Btn_Close;
		[SerializeField]
		public CircularScrollView.UICircularScrollView ScrollView;
		[SerializeField]
		public UnityEngine.UI.Image Img_Bg;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_TipType;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_Time;
		[SerializeField]
		public TMPro.TextMeshProUGUI Text_Value;
		
		private GameLogPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Btn_Mask = null;
			Btn_Close = null;
			ScrollView = null;
			Img_Bg = null;
			Text_TipType = null;
			Text_Time = null;
			Text_Value = null;
			
			mData = null;
		}
		
		public GameLogPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		GameLogPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new GameLogPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
