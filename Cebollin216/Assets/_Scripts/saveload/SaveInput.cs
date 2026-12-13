using UnityEngine;

public class SaveInput : MonoBehaviour
{
    [SerializeField] private SaveSystem saveSystem;

    public void OnSave()
    {
        saveSystem.SaveGame();
    }

    public void OnLoad()
    {
        saveSystem.LoadGame();
    }
}