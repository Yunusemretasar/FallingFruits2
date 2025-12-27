using UnityEngine;

public class Fruit : MonoBehaviour
{
    [Header("Ayarlar")]
    public int fruitIndex; // 0=Kiraz, 1=Çilek ... 10=Karpuz
    
    private bool hasMerged = false; // Birleşme işlemi başladı mı?

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Çarpıştığımız objede "Fruit" scripti var mı?
        Fruit otherFruit = collision.gameObject.GetComponent<Fruit>();

        if (otherFruit != null)
        {
            // 1. Aynı tür meyve mi?
            // 2. Henüz birleşme işlemi yapılmamış mı?
            if (otherFruit.fruitIndex == this.fruitIndex && !hasMerged && !otherFruit.hasMerged)
            {
                // Sorun: İki meyve de aynı anda çarpışır. Sadece biri "Birleşme" emrini vermeli.
                // Çözüm: InstanceID'si büyük olan veya pozisyonu yukarıda olan yönetici olsun.
                if (GetInstanceID() > otherFruit.GetInstanceID())
                {
                    // Yönetici meyve, birleşme fonksiyonunu çağırır
                    GameManager.Instance.MergeFruits(this, otherFruit);
                }
            }
        }
    }

    // GameManager bu meyveyi yok edeceği zaman bu fonksiyonu çağırıp işaretleyecek
    public void PrepareToMerge()
    {
        hasMerged = true;
    }
}