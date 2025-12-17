using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class SceanManager : MonoBehaviour
{
    public GameObject freeLoolkCamera;

    [SerializeField] TextMeshProUGUI enemyCountText;
    [SerializeField] GameObject winUI;

    private int enemyCount;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        winUI.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            CameraStabliser();

        }

    }
    public void CameraStabliser()
    {
        if (freeLoolkCamera.gameObject.activeInHierarchy)
        {
            freeLoolkCamera.SetActive(false);
        }
        else
        {
            freeLoolkCamera.SetActive(true);
        }

    }
    public void UpdateEnemyCount(int count)
    {
        enemyCount += count;
        enemyCountText.text = "Enemies Left: " + enemyCount.ToString("F0");

        if (enemyCount <= 0)
        {
            winUI.SetActive(true);
        }



    }




    public void sceanMovement(int sceneIndex)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneIndex);
    }
}
