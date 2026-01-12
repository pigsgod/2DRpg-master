using System.Collections.Generic;
using UnityEngine;
using QFramework;

namespace XiaoBei
{
	public partial class FightLayer : ViewController {

		public List<GameObject> maps;


		public void HideAllMap() {
			maps.ForEach(e => {
				e.Hide();
			});
		}

		public void ShowRandomMap() {
			maps.GetRandomItem().Show();
		}
	}
}
