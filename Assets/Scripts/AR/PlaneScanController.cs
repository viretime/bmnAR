using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using TMPro;

public class PlaneScanController : MonoBehaviour
{
    [SerializeField] private ARSession arSession;

    [SerializeField] private ARPlaneManager planeManager;

    [SerializeField] private Button startButton;
    [SerializeField] private Button rescanButton;
    [SerializeField] private Button doneButton;

    [SerializeField] private TMP_Text hintText;

    public void StartScanning()
    {
        planeManager.enabled = true;

        startButton.gameObject.SetActive(false);
        rescanButton.gameObject.SetActive(true);
        doneButton.gameObject.SetActive(true);

        hintText.text = "Медленно наведите камеру на пол или стол. Когда появятся точки, нажмите «Готово». Можно провести повторное сканирование";
    }
    public void Rescan()
    {
        arSession.Reset();
    }
    public void ConfirmScanning()
    {
        planeManager.enabled = false;

        rescanButton.gameObject.SetActive(false);
        doneButton.gameObject.SetActive(false);

        hintText.text = "Коснитесь плоскости, чтобы поставить детектор";
    }
}