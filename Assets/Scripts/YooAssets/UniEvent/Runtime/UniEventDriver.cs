using UnityEngine;

namespace UniFramework.Event {

    internal class UniEventDriver : MonoBehaviour {
        private void Update() {
            UniEvent.Update();
        }
    }

}