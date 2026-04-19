using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum Gamestate
    {
        STARTED = 0, GAMEOVER = 1
    }

    public Gamestate CurrentGamestate = Gamestate.STARTED;

    private void Awake()
    {
        //si l"instance existe déjà et n'est pas celle-ci, détruire l'objet pour éviter les doublons. 

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // détruire l'objet pour éviter les doublons. 
            return;
        }

        Instance = this; // définir l'instance actuelle comme la seule instance valide. 
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Gameover()
    {
        //def etat parti
        CurrentGamestate = Gamestate.GAMEOVER;

        //après un cours délais on redémarre la scène
        Invoke("RestartScene", 3f);

    }

    private void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
