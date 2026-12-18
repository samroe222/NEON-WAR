using UnityEngine;

public class EnergyWallet : MonoBehaviour
{
    const string Key = "NEON_WAR_SAVE";
    [System.Serializable] class Data { public int energy; }
    public int Energy { get; private set; }

    void Awake()
    {
        var json = PlayerPrefs.GetString(Key, "");
        if (!string.IsNullOrEmpty(json))
        {
            try { Energy = JsonUtility.FromJson<Data>(json).energy; }
            catch { Energy = 0; }
        }
    }

    public void Add(int amount) { Energy += amount; Save(); }
    public bool Spend(int amount)
    {
        if (Energy < amount) return false;
        Energy -= amount; Save(); return true;
    }
    void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(new Data { energy = Energy }));
        PlayerPrefs.Save();
    }
}
