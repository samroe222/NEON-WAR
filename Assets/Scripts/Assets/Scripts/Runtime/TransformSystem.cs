using UnityEngine;

public class TransformSystem : MonoBehaviour
{
    public GameObject robotModel, carModel;
    public PlayerController player;
    public bool IsCar { get; private set; }

    void Start() { SetMode(false); }
    public void ToggleTransform() { SetMode(!IsCar); }
    void SetMode(bool car)
    {
        IsCar = car;
        if (robotModel) robotModel.SetActive(!car);
        if (carModel) carModel.SetActive(car);
    }
}
