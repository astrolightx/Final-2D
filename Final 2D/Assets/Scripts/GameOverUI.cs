using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    [SerializeField] private TMP_Text _finalPointsText;

    private string _commonString = "Common: ";
    private string _uncommonString = "Uncommon: ";
    private string _rareString = "Rare: ";
    private string _finalString = "Final Score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
        _commonPointsText.text = _commonString + commonPoints.ToString();
        _uncommonPointsText.text = _uncommonString + uncommonPoints.ToString();
        _rarePointsText.text = _rareString + rarePoints.ToString();
        _finalPointsText.text = _finalString + finalPoints.ToString();
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
