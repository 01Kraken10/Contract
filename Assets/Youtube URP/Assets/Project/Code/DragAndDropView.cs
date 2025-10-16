using UnityEngine;

namespace Project
{
    public class DragAndDropView : MonoBehaviour
    {
        [SerializeField] private GameObject _handIcon;

        void Start()
        {
            DargAndDropPresenter.OnDraggableSpot += EnableHandIcon;
            DargAndDropPresenter.OnSeeNothing += DisableHandIcon;
            DargAndDropPresenter.OnDragged += DisableHandIcon;

            DisableHandIcon();
        }

        private void EnableHandIcon()
        {
            _handIcon.SetActive(true);
        }
        private void DisableHandIcon()
        {
            _handIcon.SetActive(false);
        }
    }
}