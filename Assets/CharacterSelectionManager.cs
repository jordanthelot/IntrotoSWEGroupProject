
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectionManager : MonoBehaviour
{
    // Saved on this device, so a returning player keeps their character without picking again.
    public static string SelectedCharacter
    {
        get => PlayerPrefs.GetString("mirror.character", "Capybara");
        set
        {
            PlayerPrefs.SetString("mirror.character", value);
            PlayerPrefs.Save();
        }
    }

    public void SelectCapybara()
    {
        SelectCharacter("Capybara");
    }

    public void SelectDuck()
    {
        SelectCharacter("Duck");
    }

    public void SelectMonkey()
    {
        SelectCharacter("Monkey");
    }

    private void SelectCharacter(string characterName)
    {
        SelectedCharacter = characterName;
        Debug.Log("Selected character: " + SelectedCharacter);

        SceneManager.LoadScene("Gameplay");
    }
}
