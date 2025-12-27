using UnityEngine;

public class GameOverCheck : MonoBehaviour
{
    private float timer = 0f;

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.GetComponent<Fruit>() != null)
        {
            if (other.GetComponent<Rigidbody2D>().bodyType == RigidbodyType2D.Dynamic)
            {
                timer += Time.deltaTime;
                if (timer > 2.0f) // 2 saniye kırmızıda kalırsa
                {
                    // ARTIK DİREKT SAHNEYİ YENİLEMİYORUZ, FONKSİYONU ÇAĞIRIYORUZ
                    GameManager.Instance.GameOver();
                }
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        timer = 0f;
    }
}