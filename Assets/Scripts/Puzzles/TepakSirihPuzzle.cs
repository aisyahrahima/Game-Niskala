
using UnityEngine;

public class TepakSirihPuzzle : MonoBehaviour
{
    [Header("Ruang Tengah Interaction")]
    [SerializeField] private RuangTengahInteraction roomController;

    [Header("Drop Zones")]
    [SerializeField] private TepakSirihDropZone[] dropZones;

    private bool daunSirihPlaced;
    private bool pinangPlaced;
    private bool gambirPlaced;
    private bool tutupPlaced;

    private bool puzzleCompleted;
    private bool canInteract;

    private void Start()
    {
        // Ambil status puzzle yang tersimpan.
        puzzleCompleted = NiskalaProgress.tepakSirihPuzzleCompleted;

        // Pulihkan status penempatan objek.
        RestorePlacedItems();

        if (puzzleCompleted)
        {
            gameObject.SetActive(false);
        }
    }

    // =========================================
    // PEMULIHAN POSISI OBJEK
    // =========================================

    private void RestorePlacedItems()
    {
        daunSirihPlaced = NiskalaProgress.daunSirihPlaced;
        pinangPlaced = NiskalaProgress.pinangPlaced;
        gambirPlaced = NiskalaProgress.gambirPlaced;
        tutupPlaced = NiskalaProgress.tutupPlaced;

        TepakSirihDragItem[] dragItems =
            GetComponentsInChildren<TepakSirihDragItem>(true);

        foreach (TepakSirihDragItem item in dragItems)
        {
            if (item == null)
                continue;

            bool wasPlaced = false;

            switch (item.ItemID)
            {
                case "Daun_Sirih":
                    wasPlaced = daunSirihPlaced;
                    break;

                case "Pinang":
                    wasPlaced = pinangPlaced;
                    break;

                case "Gambir":
                    wasPlaced = gambirPlaced;
                    break;

                case "Tepak_Sirih_Tutup":
                    wasPlaced = tutupPlaced;
                    break;
            }

            if (!wasPlaced)
                continue;

            foreach (TepakSirihDropZone zone in dropZones)
            {
                if (zone == null)
                    continue;

                if (zone.AcceptedItemID == item.ItemID)
                {
                    item.PlaceAt(zone.TargetRect);

                    Debug.Log(
                        item.ItemID +
                        " berhasil dipulihkan ke posisi sebelumnya."
                    );

                    break;
                }
            }
        }
    }

    // =========================================
    // PENGATURAN INTERAKSI PUZZLE
    // =========================================

    public void SetPuzzleInteractable(bool state)
    {
        canInteract = state;

        TepakSirihDragItem[] dragItems =
            GetComponentsInChildren<TepakSirihDragItem>(true);

        foreach (TepakSirihDragItem item in dragItems)
        {
            item.SetCanDrag(state);
        }
    }

    // =========================================
    // DETEKSI AREA DROP
    // =========================================

    public void TryPlaceByOverlap(
        TepakSirihDragItem item,
        RectTransform draggedRect)
    {
        if (!canInteract || puzzleCompleted || item == null)
            return;

        TepakSirihDropZone bestZone = null;
        float highestOverlap = 0f;

        foreach (TepakSirihDropZone zone in dropZones)
        {
            if (zone == null)
                continue;

            float overlapArea =
                zone.GetOverlapArea(draggedRect);

            if (overlapArea > highestOverlap)
            {
                highestOverlap = overlapArea;
                bestZone = zone;
            }
        }

        if (bestZone != null)
        {
            TryPlaceItem(
                item,
                bestZone,
                bestZone.TargetRect
            );
        }
    }

    // =========================================
    // PENEMPATAN OBJEK
    // =========================================

    public void TryPlaceItem(
        TepakSirihDragItem item,
        TepakSirihDropZone dropZone,
        RectTransform target)
    {
        if (!canInteract || puzzleCompleted ||
            item == null || dropZone == null)
            return;

        if (item.IsPlaced)
            return;

        // Pastikan objek sesuai dengan target.
        if (item.ItemID != dropZone.AcceptedItemID)
        {
            Debug.Log("Objek tidak sesuai dengan target.");
            return;
        }

        // Tutup hanya dapat dipasang setelah
        // ketiga bahan berhasil ditempatkan.
        if (item.ItemID == "Tepak_Sirih_Tutup")
        {
            if (!daunSirihPlaced ||
                !pinangPlaced ||
                !gambirPlaced)
            {
                Debug.Log(
                    "Tepak Sirih Tutup belum dapat dipasang. " +
                    "Letakkan ketiga bahan terlebih dahulu."
                );

                return;
            }
        }

        item.PlaceAt(target);

        UpdatePlacedStatus(item.ItemID);

        Debug.Log(item.ItemID + " berhasil ditempatkan.");

        if (daunSirihPlaced &&
            pinangPlaced &&
            gambirPlaced &&
            tutupPlaced)
        {
            CompletePuzzle();
        }
    }

    private void UpdatePlacedStatus(string itemID)
    {
        switch (itemID)
        {
            case "Daun_Sirih":
                daunSirihPlaced = true;
                NiskalaProgress.daunSirihPlaced = true;
                break;

            case "Pinang":
                pinangPlaced = true;
                NiskalaProgress.pinangPlaced = true;
                break;

            case "Gambir":
                gambirPlaced = true;
                NiskalaProgress.gambirPlaced = true;
                break;

            case "Tepak_Sirih_Tutup":
                tutupPlaced = true;
                NiskalaProgress.tutupPlaced = true;
                break;
        }
    }

    // =========================================
    // PENYELESAIAN PUZZLE
    // =========================================

    private void CompletePuzzle()
    {
        if (puzzleCompleted)
            return;

        if (!daunSirihPlaced ||
            !pinangPlaced ||
            !gambirPlaced ||
            !tutupPlaced)
            return;

        puzzleCompleted = true;

        SetPuzzleInteractable(false);

        NiskalaProgress.tepakSirihPuzzleCompleted = true;

        Debug.Log("Puzzle Tepak Sirih berhasil diselesaikan!");

        if (roomController != null)
        {
            roomController.OnTepakSirihPuzzleCompleted();
        }
        else
        {
            Debug.LogError(
                "RuangTengahInteraction belum dihubungkan."
            );
        }
    }
}
