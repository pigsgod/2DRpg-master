using UnityEngine;
using UnityEngine.Rendering;

namespace XiaoBei.Tools {

    public class SortingGroupByY : MonoBehaviour {

        private SortingGroup _sortingGroup;

        public float multiplier = 10f;


        private void Awake() {
            _sortingGroup = GetComponent<SortingGroup>();
            SetSortingOrder();
        }

        public void Update() {
            SetSortingOrder();
        }

        public void SetSortingOrder() {
            if (_sortingGroup != null) {
                _sortingGroup.sortingOrder = -Mathf.FloorToInt(transform.position.y * multiplier);
            }
        }
    }

}