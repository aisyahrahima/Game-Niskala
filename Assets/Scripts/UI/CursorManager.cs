using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance { get; private set; }

    [Header("Cursor Images")]
    [SerializeField] private Texture2D pointerCursor;
    [SerializeField] private Texture2D grabCursor;

    [Header("Cursor Scale")]
    [SerializeField, Range(0.1f, 1f)]
    private float pointerScale = 0.5f;

    [SerializeField, Range(0.1f, 1f)]
    private float grabScale = 0.5f;

    [Header("Cursor Hotspots")]
    [SerializeField] private Vector2 pointerHotspot = Vector2.zero;
    [SerializeField] private Vector2 grabHotspot = Vector2.zero;

    private Texture2D scaledPointer;
    private Texture2D scaledGrab;

    private readonly List<RaycastResult> raycastResults =
        new List<RaycastResult>();

    private bool isGrabCursor;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        scaledPointer = CreateScaledCursor(
            pointerCursor,
            pointerScale
        );

        scaledGrab = CreateScaledCursor(
            grabCursor,
            grabScale
        );

        SetPointer();
    }

    private void Update()
    {
        if (IsPointerOverInteractable())
        {
            SetGrab();
        }
        else
        {
            SetPointer();
        }
    }

    private bool IsPointerOverInteractable()
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null || Mouse.current == null)
            return false;

        PointerEventData pointerData =
            new PointerEventData(eventSystem);

        pointerData.position =
            Mouse.current.position.ReadValue();

        raycastResults.Clear();

        eventSystem.RaycastAll(
            pointerData,
            raycastResults
        );

        // Jika tidak ada objek yang terkena raycast.
        if (raycastResults.Count == 0)
            return false;

        // Hanya periksa objek yang berada paling atas.
        RaycastResult topResult = raycastResults[0];

        GameObject hitObject = topResult.gameObject;
        if (hitObject == null)
            return false;

        // Selama transisi LoreOrder, hanya MenuButton
        // yang boleh menggunakan Grab Cursor.
        if (NiskalaProgress.loreOrderTransitionLocked)
        {
            Transform loreCurrent = hitObject.transform;

            while (loreCurrent != null)
            {
                if (loreCurrent.name == "MenuButton")
                    return true;

                loreCurrent = loreCurrent.parent;
            }

            return false;
        }

        // Pengecualian khusus Dialogue Next Button.
        // Cursor tetap Pointer saat menyorot tombol dialog.
        if (hitObject.name == "DialogueNextButton")
            return false;

        Transform current = hitObject.transform;

        // =========================================
        // SPOT PERSEMBUNYIAN
        // =========================================

        // Jika kursor berada di Spot_Kasur atau Spot_Lemari,
        // periksa apakah interaksi sedang diperbolehkan.
        MayangHideSpot hideSpot =
            hitObject.GetComponentInParent<MayangHideSpot>();

        if (hideSpot != null && !hideSpot.CanInteractNow())
        {
            return false;
        }

        // Periksa apakah event Alat Makan atau Senjata sedang berlangsung.
        string activeEvent = GameEvents.ActiveInteractionName;

        bool doorHoverBlocked =
            activeEvent == "Alat_Makan" ||
            activeEvent == "Senjata";

        // Periksa objek teratas dan parent-nya.
        while (current != null)
        {
            if (!current.gameObject.activeInHierarchy)
                return false;

            // Selama event Alat Makan atau Senjata berlangsung,
            // pintu tidak menggunakan Grab Cursor.
            if (doorHoverBlocked &&
                current.GetComponent<DoorSceneTransition>() != null)
            {
                return false;
            }

            // Pengecualian objek yang harus menggunakan Pointer Cursor.
            if (ShouldKeepPointerCursor(current.name))
            {
                return false;
            }

            // Button dan komponen Selectable lainnya.
            Selectable selectable =
                current.GetComponent<Selectable>();

            if (selectable != null &&
                selectable.IsInteractable())
            {
                return true;
            }

            // Komponen yang menerima klik.
            MonoBehaviour[] components =
                current.GetComponents<MonoBehaviour>();

            foreach (MonoBehaviour component in components)
            {
                if (component == null ||
                    !component.isActiveAndEnabled)
                {
                    continue;
                }

                if (component is IPointerClickHandler)
                {
                    return true;
                }
            }

            current = current.parent;
        }

        // Objek teratas bukan objek interaktif.
        return false;
    }

    private bool ShouldKeepPointerCursor(string objectName)
    {
        // =========================================
        // INVENTORY SAAT ARKA BERSEMBUNYI
        // SEBELUM PENGEJARAN
        // =========================================

        if (MayangHideSpot.IsPreChaseHideViewActive() &&
            IsInventoryArtifactIcon(objectName))
        {
            return true;
        }

        // =========================================
        // INVENTORY SAAT ZOOM ATAU INTERAKSI AKTIF
        // =========================================

        if (IsInventoryArtifactIcon(objectName) &&
            (IsAnyObjectZoomActive() ||
             IsAnyRoomInteractionActive()))
        {
            return true;
        }

        // =========================================
        // LEMARI SETELAH CATATAN DIAMBIL
        // =========================================

        if (objectName == "Lemari_Opened" &&
            NiskalaProgress.catatanCikSimaCollected)
        {
            return true;
        }

        // =========================================
        // OBJEK YANG SUDAH PERNAH DIKLIK
        // =========================================

        if (objectName == "Senjata" &&
            NiskalaProgress.senjataClickedOnce)
        {
            return true;
        }

        if (objectName == "Selendang" &&
            NiskalaProgress.scarfAlreadyClicked)
        {
            return true;
        }

        if (objectName == "Alat_Makan" &&
            NiskalaProgress.alatMakanClickedOnce)
        {
            return true;
        }

        if (objectName == "Patung" &&
            NiskalaProgress.patungClickedOnce)
        {
            return true;
        }

        if (objectName == "Kain" &&
            NiskalaProgress.kainClickedOnce)
        {
            return true;
        }

        // Gentong tidak menggunakan Grab setelah klik keempat.
        if (objectName == "Gentong" &&
            NiskalaProgress.gentongClickCount >= 4)
        {
            return true;
        }

        // =========================================
        // OBJEK LAIN SELAMA EVENT BERLANGSUNG
        // =========================================

        string activeEvent = GameEvents.ActiveInteractionName;

        // Event Senjata.
        if (activeEvent == "Senjata" &&
            (objectName == "Lukisan" ||
             objectName == "Sisir" ||
             objectName == "Kotak_Perhiasan"))
        {
            return true;
        }

        // Event Selendang.
        if (activeEvent == "Selendang" &&
            (objectName == "Cermin" ||
             objectName == "Cermin_Broken" ||
             objectName == "Lemari_Closed" ||
             objectName == "Lemari_Opened"))
        {
            return true;
        }

        // Event Alat Makan.
        if (activeEvent == "Alat_Makan" &&
            (objectName == "Gelas" ||
             objectName == "Tempayan"))
        {
            return true;
        }

        // Event Patung.
        if (activeEvent == "Patung" &&
            (objectName == "Kain" ||
             objectName == "Tepak_Sirih"))
        {
            return true;
        }

        // Event Kain.
        if (activeEvent == "Kain" &&
            (objectName == "Patung" ||
             objectName == "Tepak_Sirih"))
        {
            return true;
        }

        // Event Gentong.
        if (activeEvent == "Gentong" &&
            (objectName == "Catatan" ||
             objectName == "Bakul"))
        {
            return true;
        }

        return false;
    }

    // =========================================
    // PEMERIKSAAN IKON INVENTORY ARTEFAK
    // =========================================

    private bool IsInventoryArtifactIcon(string objectName)
    {
        return objectName == "Tepak_Sirih_Inventory" ||
               objectName == "Bakul_Inventory" ||
               objectName == "Catatan_CikSima_Inventory";
    }

    // =========================================
    // PEMERIKSAAN ZOOM OBJEK AKTIF
    // =========================================

    private bool IsAnyObjectZoomActive()
    {
        GameObject[] activeObjects =
            FindObjectsByType<GameObject>(FindObjectsSortMode.None);

        foreach (GameObject obj in activeObjects)
        {
            if (obj == null || !obj.activeInHierarchy)
                continue;

            if (obj.name.IndexOf(
                "Zoom",
                System.StringComparison.OrdinalIgnoreCase
            ) >= 0)
            {
                return true;
            }
        }

        return false;
    }

    // =========================================
    // PEMERIKSAAN INTERAKSI RUANGAN AKTIF
    // =========================================

    private bool IsAnyRoomInteractionActive()
    {
        RoomController[] roomControllers =
            FindObjectsByType<RoomController>(FindObjectsSortMode.None);

        foreach (RoomController controller in roomControllers)
        {
            if (controller != null && controller.IsBusy)
            {
                return true;
            }
        }

        return false;
    }

    private Texture2D CreateScaledCursor(
        Texture2D source,
        float scale)
    {
        if (source == null)
        {
            Debug.LogError(
                "Gambar cursor belum dihubungkan."
            );

            return null;
        }

        int width = Mathf.Max(
            1,
            Mathf.RoundToInt(source.width * scale)
        );

        int height = Mathf.Max(
            1,
            Mathf.RoundToInt(source.height * scale)
        );

        RenderTexture renderTexture =
            RenderTexture.GetTemporary(
                width,
                height,
                0,
                RenderTextureFormat.ARGB32
            );

        RenderTexture previous = RenderTexture.active;

        Graphics.Blit(source, renderTexture);

        RenderTexture.active = renderTexture;

        Texture2D result = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false
        );

        result.ReadPixels(
            new Rect(0, 0, width, height),
            0,
            0
        );

        result.Apply();
        result.filterMode = FilterMode.Bilinear;
        result.wrapMode = TextureWrapMode.Clamp;

        RenderTexture.active = previous;

        RenderTexture.ReleaseTemporary(renderTexture);

        result.name = source.name + "_Scaled";

        return result;
    }

    public void SetPointer()
    {
        if (scaledPointer == null)
            return;

        if (isGrabCursor)
        {
            Cursor.SetCursor(
                scaledPointer,
                pointerHotspot * pointerScale,
                CursorMode.Auto
            );
        }

        isGrabCursor = false;
    }

    public void SetGrab()
    {
        if (scaledGrab == null)
            return;

        if (isGrabCursor)
            return;

        Cursor.SetCursor(
            scaledGrab,
            grabHotspot * grabScale,
            CursorMode.Auto
        );

        isGrabCursor = true;
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        Cursor.SetCursor(
            null,
            Vector2.zero,
            CursorMode.Auto
        );

        if (scaledPointer != null)
            Destroy(scaledPointer);

        if (scaledGrab != null)
            Destroy(scaledGrab);

        Instance = null;
    }
}