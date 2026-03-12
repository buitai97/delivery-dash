using UnityEngine;
using TMPro;

public class Delivery : MonoBehaviour
{
    [Header("Package Settings")]
    [SerializeField] float destroyDelay = 0.3f;
    [SerializeField] Color packageColor = Color.yellow;
    [SerializeField] Color normalColor = Color.white;
    [SerializeField] Customer[] customers;

    [SerializeField] int totalPackages = 4;

    [SerializeField] GameObject gameOverUI;

    int deliveredCount = 0;
    SpriteRenderer spriteRenderer;
    ParticleSystem packageParticles;
    bool hasPackage = false;
    int carriedPackageID = -1;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        packageParticles = GetComponentInChildren<ParticleSystem>();
        foreach (Customer c in customers)
        {
            c.gameObject.SetActive(false);
        }
        gameOverUI.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Pick up
        if (collision.CompareTag("Package") && !hasPackage)
        {
            Package package = collision.GetComponent<Package>();

            if (package == null)
            {
                Debug.LogError("Package script missing on object!");
                return;
            }

            spriteRenderer.color = packageColor;

            carriedPackageID = package.packageID;
            hasPackage = true;

            Destroy(collision.gameObject, destroyDelay);
            ShowMatchingCustomer();
            packageParticles.Play();
        }
        // Deliver
        else if (collision.CompareTag("Customer") && hasPackage)
        {
            Customer customer = collision.GetComponent<Customer>();

            if (customer.requestedPackageID == carriedPackageID)
            {
                hasPackage = false;
                carriedPackageID = -1;
                deliveredCount++;
                spriteRenderer.color = normalColor;
                packageParticles.Stop();
                collision.gameObject.SetActive(false);
                Debug.Log("Delivered: " + deliveredCount + " / " + totalPackages);
                if (deliveredCount >= totalPackages)
                {
                    Time.timeScale = 0f; // Stop the game
                    gameOverUI.SetActive(true);
                }
            }

        }
    }
    void ShowMatchingCustomer()
    {
        foreach (Customer c in customers)
        {
            if (c.requestedPackageID == carriedPackageID)
            {
                c.gameObject.SetActive(true);
            }
            else
            {
                c.gameObject.SetActive(false);
            }
        }
    }
}