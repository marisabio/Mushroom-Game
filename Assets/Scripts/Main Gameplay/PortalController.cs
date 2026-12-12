using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PortalController : MonoBehaviour, IDataPersistance
{
    [Header ("Portal Settings")]
    [SerializeField] int levelIndex;
    [SerializeField] private GameObject portalOverlay;
    [SerializeField] private float portalFadeMultiplier;

    private Animator portalOverlayAnimator;
    private int currentScene;
    private int lastScene;
    private Scene scene;
    private bool beginSceneTransition = false;
    private DataPersistanceManager dataPersistanceManager;

    void Start()
    {
        dataPersistanceManager = GetComponentInParent<DataPersistanceManager>();

        portalOverlayAnimator = portalOverlay.GetComponent<Animator>();
        
        portalOverlay.SetActive(true);
        
        PortalFadeIn();

        scene = SceneManager.GetActiveScene();

        if (currentScene != scene.buildIndex)
        {
            lastScene = currentScene;
            dataPersistanceManager.SaveGame();
            StartCoroutine(nameof(PortalFadeIn));
        }

        currentScene = scene.buildIndex;
    }

    void Update()
    {
        if (beginSceneTransition)
        {
            StartCoroutine(nameof(PortalFadeOut));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            beginSceneTransition = true;
        }
    }

    private IEnumerator PortalFadeOut()
    {
        portalOverlayAnimator.Play("Fade Out Portal");    
            
        yield return new WaitForSeconds(1);

        SceneManager.LoadSceneAsync(levelIndex);
    }

    private void PortalFadeIn()
    {
        portalOverlayAnimator.Play("Fade In Portal"); 
    }

    public void LoadData(GameData data)
    {
        currentScene = data.currentScene;
        lastScene = data.lastScene;
    }

    public void SaveData(GameData data)
    {
        data.currentScene = currentScene;
        data.lastScene = lastScene;
    }

}
