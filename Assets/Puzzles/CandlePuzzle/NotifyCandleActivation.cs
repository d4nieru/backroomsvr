using UnityEngine;

public class NotifyCandleActivation : MonoBehaviour
{
    [SerializeField] public int candleOrder; // ordre correct (défini dans l’inspecteur)
    [SerializeField] public bool isActivated = false;

    private CandlePuzzleManager candlePuzzleManager;

    private void Awake()
    {
        candlePuzzleManager = FindFirstObjectByType<CandlePuzzleManager>();
    }

    public void ActivateCandle()
    {
        if (isActivated) return; // évite de rallumer deux fois la même
        isActivated = true;
        Debug.Log($"{gameObject.name} (ordre {candleOrder}) est allumée !");
        candlePuzzleManager.OnCandleActivated(this);
    }

    public void DeactivateCandle()
    {
        if (!isActivated) return; // évite de eteindre deux fois la même
        isActivated = false;
        candlePuzzleManager.ResetCandles();
        Debug.Log($"{gameObject.name} (ordre {candleOrder}) est éteint(e) !");
    }
}