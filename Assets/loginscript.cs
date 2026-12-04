using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Firebase;
using Firebase.Database;

public class LoginManager : MonoBehaviour
{
    public TMP_InputField nameInput;
    DatabaseReference dbReference;

    void Start()
    {
        // Inisialisasi Firebase
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task => {
            dbReference = FirebaseDatabase.DefaultInstance.RootReference;
        });
    }

    public void Login()
    {
        if (nameInput != null)
        {
            string playerName = nameInput.text.Trim();
            if (string.IsNullOrEmpty(playerName)) return;

            // Simpan lokal
            PlayerPrefs.SetString("PlayerName", playerName);
            PlayerPrefs.Save();

            // KIRIM KE FIREBASE
            string deviceId = SystemInfo.deviceUniqueIdentifier;
            dbReference.Child("players").Child(deviceId).Child("username").SetValueAsync(playerName);
        }
        SceneManager.LoadScene("FirstMenu");
    }   
}