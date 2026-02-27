using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game_Manager : MonoBehaviour
{
    // Singleton Script
    public static Game_Manager Instance { get { return _instance; } }
    private static Game_Manager _instance;

    public TextMeshProUGUI UIText;  // Captured humanoids Level 1
    public TextMeshProUGUI UIText2; // Rocks collected Level 1
    public TextMeshProUGUI UIText3; // Captured humanoids Level 2
    public TextMeshProUGUI UIText4; // Rocks collected Level 2
    public TextMeshProUGUI UIText5; // Rocks collected Level 3
    public TextMeshProUGUI UIText6; // End Game Message

    public int Score_Rock_1 = 0; public int Score_Humanoid_1 = 0;
    public int Score_Rock_2 = 0; public int Score_Humanoid_2 = 0;
    public int Score_Rock_3 = 0;

    public int respawn = 0;
    public int endGame = 0;


    public void CapturedHumanoidsLevel_1()
    {
        UIText.text = "Captured Humanoids: " + Score_Humanoid_1.ToString() + " / 4";
        
    }
    public void RocksCollectedLevel_1()
    {
        UIText2.text = "Rocks Collected: " + Score_Rock_1.ToString() + " / 4";
    }
    public void CapturedHumanoidsLevel_2()
    {
        UIText3.text = "Captured Humanoids: " + Score_Humanoid_2.ToString() + " / 4";
    }
    public void RocksCollectedLevel_2()
    {
        UIText4.text = "Rocks Collected: " + Score_Rock_2.ToString() + " / 4";
    }

    public void RocksCollectedLevel_3()
    {
        UIText5.text = "Rocks Collected: " + Score_Rock_3.ToString() + " / 4";
    }

    public void EndGameMessage()
    {
        UIText6.text = "Congratulations! You have completed the game!";      
    }

    public void LoadNextScene()
    {
        // SceneManager.LoadScene("Level 1");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        Destroy(this.gameObject);
    }


    public void RestartGame()
    {
        SceneManager.LoadScene("Level 3");
        Destroy(this.gameObject);
    }


     private void Awake()
    {
        // Checks if a different instance already exists
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }

        else
        { 
            _instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        
    }
   


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;


        // Level 1 Score Points
        if (currentIndex == 1)
        {
            if (Score_Rock_1 >= 5 && Score_Humanoid_1 >= 5)
            {
                // Score_Rock_2 = 0; 
                // Score_Humanoid_2 = 0;
                //SceneManager.LoadScene("Level 2");
                SceneManager.LoadScene(currentIndex + 1);
                Destroy(this.gameObject);
            }
        }
        else if (currentIndex == 2)
        {
            // Level 2 Score Points
            if (Score_Rock_2 >= 5 && Score_Humanoid_2 >= 5)
            {
                // SceneManager.LoadScene("Level 3");
                SceneManager.LoadScene(currentIndex + 1);
                Destroy(this.gameObject);
            }
        }

        else if (respawn == 1 )
        {
            SceneManager.LoadScene(currentIndex + 1);
            respawn -= 1;
            Destroy(this.gameObject);
        }

        else if (endGame == 1)
        {
            EndGameMessage(); // End game message
        }
        
    }
}
