using UnityEngine;
using Game.Simulation;

[CreateAssetMenu(menuName = "Iron Caravan/Valley")]
public sealed class ValleyDefinition : ScriptableObject
{
    [System.Serializable]
    public struct Cargo
    {
        public string label;
        public int weight, price, sale, rarity;
    }
    [System.Serializable]
    public struct Wagon
    {
        public GameObject prefab;
        public int capacity, price;
    }

    [SerializeField] GameObject locomotive, bandit;
    [SerializeField] Wagon[] wagons;
    [SerializeField] TextAsset[] tracks;
    [SerializeField] string[] stations, lines;
    [SerializeField] int[] margins;
    public int[] Margins => margins;
    [SerializeField] Cargo[] cargo;
    [SerializeField] int stormStart, firstWave, stormEnd, lastWave;
    [SerializeField] int vipTicket;
    public int VipTicket => vipTicket;
    [SerializeField,Min(1)] int patienceSeconds=120;
    public int PatienceSeconds => patienceSeconds;

    public GameObject Engine => locomotive;
    public GameObject Bandit => bandit;
    public Wagon Car(int i) => wagons[i];
    public TextAsset Track(int i) => tracks[i];
    public string Station(int i) => stations[i];
    public string[] Lines => lines;
    public Journey CreateJourney() => new Journey(new[] { stormStart, firstWave, stormEnd, lastWave });
    public Market CreateMarket()
    {
        var rows = new Offer[cargo.Length];
        for (int i = 0; i < rows.Length; i++)
        {
            var c = cargo[i];
            rows[i] = new Offer(c.label, c.weight, c.price, c.sale, c.rarity);
        }
        return new Market(rows, wagons[1].capacity);
    }
}
