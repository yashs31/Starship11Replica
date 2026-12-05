using UnityEngine;
using UnityEngine.UI;
public class FuelTankUI : MonoBehaviour
{
    [SerializeField] private Image fillImage; // Assign the "fg" Image here
    public void SetFill(float normalizedFill)
    {
        fillImage.fillAmount = normalizedFill;
    }
}
