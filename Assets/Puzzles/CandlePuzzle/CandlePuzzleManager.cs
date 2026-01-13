using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CandlePuzzleManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> AllCandles;

    [SerializeField] private List<GameObject> AllCakes;

    //[SerializeField] private List<GameObject> AllChairs;

    //[SerializeField] private int candleCount = 3;

    [SerializeField] private List<int> activationOrder = new List<int>();

    private bool isPuzzleCompleted = false;

    public UnityEvent OnPuzzleCompleted;

    private int nextExpectedOrder = 0; // indice du prochain ordre attendu

    //[Header("Clue Colors")]
    //[SerializeField] private List<Material> clueMaterials;

    private void Start()
    {
        //GenerateRandomOrder();
        //ApplyClueColors();
        SpawnCandles();
    }

    //private void GenerateRandomOrder()
    //{
    //    activationOrder.Clear();

    //    // Remplit la liste avec 1, 2, 3, ..., AllCandles.Count
    //    for (int i = 1; i <= AllCandles.Count; i++)
    //        activationOrder.Add(i);

    //    // Mélange la liste
    //    for (int i = 0; i < activationOrder.Count; i++)
    //    {
    //        int rand = Random.Range(i, activationOrder.Count);
    //        (activationOrder[i], activationOrder[rand]) = (activationOrder[rand], activationOrder[i]);
    //    }

    //    // Debug pour vérifier le code généré
    //    string code = string.Join("", activationOrder);
    //    Debug.Log("Code généré : " + code);
    //}

    private void SpawnCandles()
    {
        // Désactive toutes les bougies au départ
        foreach (GameObject candle in AllCandles)
            candle.SetActive(false);

        // Mélange la liste de gâteaux
        List<GameObject> shuffledCakes = new List<GameObject>(AllCakes);
        ShuffleList(shuffledCakes);

        // Place les bougies
        for (int i = 0; i < AllCandles.Count; i++)
        {
            GameObject candle = AllCandles[i];
            GameObject cake = shuffledCakes[i];

            Transform spawnPoint = cake.transform.Find("CandleSpawnPoint");
            if (spawnPoint == null)
            {
                Debug.LogWarning($"{cake.name} n'a pas d'enfant 'CandleSpawnPoint' !");
                continue;
            }

            candle.transform.position = spawnPoint.position;
            //candle.transform.rotation = spawnPoint.rotation;
            candle.SetActive(true);
        }
    }

    // Fonction pour mélanger une liste
    private void ShuffleList(List<GameObject> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }

    //private void ApplyClueColors()
    //{
    //    if (clueMaterials.Count < AllChairs.Count)
    //    {
    //        Debug.LogError("Pas assez de materials pour les indices !");
    //        return;
    //    }

    //    // Chaque chaise possède un renderer pour recevoir le material
    //    for (int i = 0; i < AllChairs.Count; i++)
    //    {
    //        GameObject chair = AllChairs[i];

    //        int candleId = activationOrder[i]; // ex : activationOrder = [4,3,2,1]

    //        // candleId commence à 1 → on décale de -1 pour indexer la liste
    //        Material clueMat = clueMaterials[candleId - 1];

    //        Renderer rend = chair.GetComponentInChildren<Renderer>(); // ou GetComponent

    //        if (rend != null)
    //        {
    //            rend.material = clueMat;
    //        }
    //        else
    //        {
    //            Debug.LogWarning($"{chair.name} n'a pas de renderer pour appliquer la couleur !");
    //        }
    //    }
    //}


    public void OnCandleActivated(NotifyCandleActivation activatedCandle)
    {
        if (!isPuzzleCompleted)
        {
            // Vérifie si la bougie activée est la bonne suivante

            if (activatedCandle.candleOrder == activationOrder[nextExpectedOrder])
            {
                Debug.Log($"Bonne bougie ({activatedCandle.candleOrder}) !");
                nextExpectedOrder++;

                // Si toutes les bougies ont été allumées dans le bon ordre
                if (nextExpectedOrder >= AllCandles.Count)
                {
                    isPuzzleCompleted = true;
                    Debug.Log("Toutes les bougies sont allumées dans le bon ordre !");
                    OnPuzzleCompleted.Invoke();
                }
            }
            else
            {
                Debug.Log("Mauvaise bougie ! Réinitialisation du puzzle.");
                ResetCandles();
            }
        }
    }

    public void ResetCandles()
    {
        nextExpectedOrder = 0;
        foreach (GameObject candleObj in AllCandles)
        {
            NotifyCandleActivation notify = candleObj.GetComponent<NotifyCandleActivation>();
            if (notify != null)
                notify.isActivated = false;
        }
    }
}