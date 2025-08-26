//using NUnit.Framework.Constraints;
//using UnityEngine;
//using UnityEngine.Audio;

//public class Coin : MonoBehaviour
//{
//    [SerializeField] private int coinValue = 1;
//    [SerializeField] AudioClip coinClip;
//    [SerializeField] private AudioSource audioSource;
//    void Start()
//    {
//        audioSource = GetComponent<AudioSource>();
//    }

//    private void OnTriggerEnter2D(Collider2D other)
//    {
//        if (other.CompareTag("Player"))
//        {

//            if (GameManager.instance != null)
//            {
//                GameManager.instance.AddCoin(coinValue);
//                audioSource.Play();
//            }
//            else
//            {
//                Debug.LogWarning("GameManager.instance is null!");
//            }

//            Destroy(gameObject,0.5f);
//        }
//    }
//}
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.Audio;

public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;
    [SerializeField] private AudioClip coinClip;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.AddCoin(coinValue);

                if (coinClip != null && audioSource != null)
                {
                    Debug.Log("Sound");
                    audioSource.PlayOneShot(coinClip);
                }
            }
            else
            {
                Debug.LogWarning("GameManager.instance is null!");
            }

            // Tắt hiển thị coin để không thấy nữa
            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;

            // Hủy coin sau 0.5s để nhạc kịp phát
            Destroy(gameObject, 0.5f);
        }
    }
}

