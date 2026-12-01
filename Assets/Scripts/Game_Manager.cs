using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Game_Manager : MonoBehaviour
{
    public string text;
    public int coins = 0;
    public TextMeshProUGUI marc;
    public HorizontalLayoutGroup collectable;

    public void Update()
    {
        text = "Monokuma coins= " + coins;
        marc.text = text;
    }
}
