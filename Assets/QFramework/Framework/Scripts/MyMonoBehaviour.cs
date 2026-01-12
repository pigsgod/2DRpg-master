using UnityEngine;
using UnityEngine.EventSystems;


namespace QFramework {


    public class MyMonoBehaviour : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {


        private Vector2 pointerOffset;
        private bool draggingEnabled;
        private RectTransform dragRectTransform;

        /// <summary>
        /// 是否可以拖拽
        /// true 启动拖拽ui功能
        /// false 不启用
        /// </summary>
        private bool isDrag = true;
        public void SetDrag(bool isDrag) {
            this.isDrag = isDrag;
        }

        public virtual void SetDragRectTransform(RectTransform _dragRectTransform) {
            dragRectTransform = _dragRectTransform;
        }

        public virtual void OnPointerDown(PointerEventData eventData) {
            if (!isDrag) {
                return;
            }
            this.transform.SetAsLastSibling();
            if (dragRectTransform == null) {
                dragRectTransform = GetComponent<RectTransform>();
            }

            if (eventData.pointerPress == null) {
                draggingEnabled = true;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(dragRectTransform, eventData.position, eventData.pressEventCamera, out pointerOffset);
            }

        }

        public virtual void OnDrag(PointerEventData eventData) {
            if (!isDrag) {
                return;
            }

            if (draggingEnabled) {
                Vector2 localPointerPosition;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(dragRectTransform.parent as RectTransform, eventData.position, eventData.pressEventCamera, out localPointerPosition)) {
                    dragRectTransform.localPosition = localPointerPosition - pointerOffset;
                }
            }
        }

        public virtual void OnPointerUp(PointerEventData eventData) {
            if (!isDrag) {
                return;
            }

            draggingEnabled = false;
        }

    }

}