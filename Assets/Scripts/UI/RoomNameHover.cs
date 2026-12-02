using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public interface IRoomNameHoverCondition
{
    bool CanShowRoomName();
}

public class RoomNameHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("Nama Ruangan")]
    [SerializeField] private GameObject namaRuanganPrefab;
    [SerializeField] private TMP_Text namaRuanganText;

    [Header("Informasi Ruangan")]
    [SerializeField] private string roomName;

    [Header("Kondisi Hover")]
    [SerializeField] private MonoBehaviour hoverConditionController;

    private void Start()
    {
        HideRoomName();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (namaRuanganPrefab == null || namaRuanganText == null)
            return;

        if (hoverConditionController != null)
        {
            IRoomNameHoverCondition condition =
                hoverConditionController as IRoomNameHoverCondition;

            if (condition != null && !condition.CanShowRoomName())
            {
                HideRoomName();
                return;
            }
        }

        namaRuanganText.text = roomName;
        namaRuanganPrefab.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HideRoomName();
    }

    private void HideRoomName()
    {
        if (namaRuanganPrefab != null)
            namaRuanganPrefab.SetActive(false);
    }
}