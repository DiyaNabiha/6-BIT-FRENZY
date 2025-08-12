using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class ExistingProfileDropdown : MonoBehaviour
{
    public Dropdown profileDropdown;
    //public Text coinText;

    private List<string> profileNames = new List<string>();

    void Start()
    {
        LoadProfilesIntoDropdown();
    }

    void LoadProfilesIntoDropdown()
    {
        profileNames = ProfileManager.Instance.GetAllSavedProfileNames();

        profileDropdown.ClearOptions();
        profileDropdown.AddOptions(profileNames);

        profileDropdown.onValueChanged.AddListener(delegate { OnDropdownChanged(); });

        // Load first profile info by default
        if (profileNames.Count > 0)
        {
            OnDropdownChanged();
        }
        //else
        //{
            //coinText.text = "No profiles found";
        //}
    }

    public void OnDropdownChanged()
    {
        string selectedName = profileNames[profileDropdown.value];
        string json = PlayerPrefs.GetString("Profile_" + selectedName);

        if (!string.IsNullOrEmpty(json))
        {
            PlayerProfile profile = JsonUtility.FromJson<PlayerProfile>(json);
            //coinText.text = "Coins: " + profile.coins;
        }
    }

    public void OnContinuePressed()
    {
        if (profileNames.Count == 0) return;

        string selectedName = profileNames[profileDropdown.value];
        ProfileManager.Instance.LoadProfile(selectedName);

        // Load the game selection panel
        SceneManager.LoadScene("Pannel");
    }
}
