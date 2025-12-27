using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // UI işlemleri için şart
using UnityEngine.SceneManagement; // Sahne değişimi için şart

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Meyve Ayarları")]
    public GameObject[] fruitPrefabs;
    public Transform spawnPoint;

    [Header("Ses Efektleri")]
    public AudioClip mergeSound;
    private AudioSource audioSource;

    [Header("UI Ayarları")]
    public Text scoreText;           // Skoru yazacağımız yer
    public GameObject gameOverPanel; // Kaybettin paneli
    
    // Değişkenler
    private int score = 0;
    private GameObject currentFruit;
    private bool canControl = true;
    private bool isGameOver = false; // Oyun bitti mi kontrolü

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        // Oyuna başlarken skoru sıfırla ve paneli kapat
        score = 0;
        UpdateScoreText();
        if(gameOverPanel != null) gameOverPanel.SetActive(false);

        SpawnNewFruit();
    }

    private void Update()
    {
        // Eğer oyun bittiyse (isGameOver true ise) hareket etmeye izin verme
        if (isGameOver) return;

        if (currentFruit != null && canControl)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float clampedX = Mathf.Clamp(mousePos.x, -3.2f, 3.2f);
            currentFruit.transform.position = new Vector3(clampedX, spawnPoint.position.y, 0);

            if (Input.GetMouseButtonDown(0))
            {
                StartCoroutine(DropFruitRoutine());
            }
        }
    }

    private void SpawnNewFruit()
    {
        if (isGameOver) return; // Oyun bittiyse meyve yaratma

        int randomIndex = Random.Range(0, 5); 
        currentFruit = Instantiate(fruitPrefabs[randomIndex], spawnPoint.position, Quaternion.identity);
        currentFruit.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
    }

    IEnumerator DropFruitRoutine()
    {
        canControl = false;
        if (currentFruit != null)
        {
            currentFruit.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            currentFruit = null;
        }
        yield return new WaitForSeconds(1f);
        SpawnNewFruit();
        canControl = true;
    }

    public void MergeFruits(Fruit fruit1, Fruit fruit2)
    {
        if (isGameOver) return;

        int nextLevelIndex = fruit1.fruitIndex + 1;

        // --- SKOR EKLEME ---
        // Meyve seviyesi ne kadar büyükse o kadar çok puan (Index + 1 * 10 puan)
        // Örn: Kiraz(0) -> 10 puan, Çilek(1) -> 20 puan...
        AddScore((fruit1.fruitIndex + 1) * 10);
        // -------------------

        if (nextLevelIndex >= fruitPrefabs.Length) return;

        if (mergeSound != null && audioSource != null) audioSource.PlayOneShot(mergeSound);

        fruit1.PrepareToMerge();
        fruit2.PrepareToMerge();

        Vector3 midPoint = (fruit1.transform.position + fruit2.transform.position) / 2;

        Destroy(fruit1.gameObject);
        Destroy(fruit2.gameObject);

        GameObject newFruit = Instantiate(fruitPrefabs[nextLevelIndex], midPoint, Quaternion.identity);
        newFruit.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
    }

    // --- YENİ FONKSİYONLAR ---

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Skor: " + score;
        }
    }

    public void GameOver()
    {
        if (isGameOver) return; // Zaten bittiyse tekrar çalışma

        isGameOver = true;
        Debug.Log("Oyun Bitti!");

        // Paneli Aç
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    // Butonlar için fonksiyonlar
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        // "Menu" isminde bir sahnen olduğunu varsayıyoruz. 
        // Yoksa şimdilik RestartGame() ile aynı yapabilirsin.
        SceneManager.LoadScene("Menu"); 
    }
}