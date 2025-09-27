using UnityEngine;
using UnityEngine.SceneManagement;

public class Monk : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;
    public float contactDamage = 25f; // damage Monk deals to player on collision

    [SerializeField] private GameObject win;

    private Rigidbody2D rb;

    private void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
    }

    // خلي اللاعب يقدر يضرب الراهب
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;

        // Optional: اعمل حركة Hurt في الأنيميشن
        Debug.Log("Monk took damage: " + damageAmount + " | Health left: " + currentHealth);
    }

    // الراهب يجرح اللاعب لو خبط فيه
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            win.SetActive(true);
        }   
    }

    public void Restart()
    {
        SceneManager.LoadScene("Start&button");
    }
}
