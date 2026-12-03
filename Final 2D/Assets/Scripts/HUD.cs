using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _pointsText;
    private List<ChecklistItemUI> _checklistItems;

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        _checklistItems = new List<ChecklistItemUI>();

        // For every entry in 'items',
        foreach (GameObject item in items)
        {
            //      create a new ChecklistItemUI GameObject.
            ChecklistItemUI checklistItem = Instantiate(_checklistItemPrefab);
            // Set its parent to _checklistParent.
            checklistItem.transform.SetParent(_checklistParent, false);
            // Use the correct method in ChecklistItemUI to setup its required item.
            checklistItem.SetItem(item);

            _checklistItems.Add(checklistItem);

        }



    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        foreach (ChecklistItemUI checklistItem in _checklistItems)
        {
            if (checklistItem._requiredItem == item)
            {
                // Tell that item we found it!
                checklistItem.FoundItem();
            }

        }

    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        // Update all of the text.
        if (_pointsText == null)
        {
            return;
        }

        _pointsText.text = "Common: " + commonPoints +
                      "\nUncommon: " + uncommonPoints +
                      "\nRare: " + rarePoints;
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        // Update the timer text.
        _timerText.text = Mathf.CeilToInt(timeLeft).ToString();

    }
}