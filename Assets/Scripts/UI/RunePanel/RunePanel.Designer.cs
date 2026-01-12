using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei
{
	// Generate Id:91157560-2fa1-4b69-88e2-09e921b8afa3
	public partial class RunePanel
	{
		public const string Name = "RunePanel";
		
		[SerializeField]
		public UnityEngine.UI.Button Button_Back;
		
		private RunePanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			Button_Back = null;
			
			mData = null;
		}
		
		public RunePanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		RunePanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new RunePanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
