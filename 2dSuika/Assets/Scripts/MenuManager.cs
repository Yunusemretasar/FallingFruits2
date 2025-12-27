using UnityEngine;
using UnityEngine.SceneManagement; // Sahne değişimi için
using UnityEngine.UI; // Slider kontrolü için

public class MenuManager : MonoBehaviour
{
    [Header("Ayarlar")]
    public string gameSceneName = "GameScene"; // Oyun sahnemizin tam adı
    public Slider volumeSlider; // Ses çubuğunu buraya bağlayacağız

    void Start()
    {
        // Menü açıldığında, Slider'ın seviyesini mevcut ses seviyesine eşitle
        // AudioListener.volume oyunun genel sesidir (0 ile 1 arası)
        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
            
            // Slider her değiştiğinde SetVolume fonksiyonunu çalıştır
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    // Başlat Butonu İçin
    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // Çıkış Butonu İçin
    public void QuitGame()
    {
        Debug.Log("Oyundan Çıkıldı!"); // Editörde çıkışı göremeyiz, bu yazı yazar.
        Application.Quit();
    }

    // Slider İçin (Sesi Kısma/Açma)
    public void SetVolume(float volume)
    {
        // Oyunun genel sesini slider'dan gelen değere ayarla
        AudioListener.volume = volume;
    }
}