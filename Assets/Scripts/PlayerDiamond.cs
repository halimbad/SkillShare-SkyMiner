using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDiamonds : MonoBehaviour
{
    public int Diamonds;
    public int HighScoreDiamonds = 0;
    public Text counter;
    public Text highscore;

    void Start()
    {
        if (PlayerPrefs.HasKey("Diamonds"))
            HighScoreDiamonds = PlayerPrefs.GetInt("Diamonds");
        highscore.text = HighScoreDiamonds.ToString();
    }

    public void UpdateText()
    {
        counter.text = Diamonds.ToString();
    }

    public void SaveDiamonds()
    {
        if (Diamonds > HighScoreDiamonds)
        {
            PlayerPrefs.SetInt("Diamonds", Diamonds);
            PlayerPrefs.Save();
        }
    }
}
