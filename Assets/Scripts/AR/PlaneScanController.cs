using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class PlaneScanController : MonoBehaviour
{
    [SerializeField] private ARSession arSession;

    [SerializeField] private ARPlaneManager planeManager;

    [SerializeField] private Button startButton;
    [SerializeField] private Button rescanButton;
    [SerializeField] private Button doneButton;

    public void StartScanning()
    {
        planeManager.enabled = true;

        startButton.gameObject.SetActive(false);
        rescanButton.gameObject.SetActive(true);
        doneButton.gameObject.SetActive(true);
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
    }
}
