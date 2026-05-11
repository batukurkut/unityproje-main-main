using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI Panelleri")]
    public GameObject deathMenu;
    public Image bloodOverlay;

    [Header("Bar Görselleri")]
    public Image healthFill;
    public Image ultFill;

    [Header("Deðerler")]
    public float currentHealth = 100f;
    public float maxHealth = 100f;
    public float currentUlt = 0f;
    public float maxUlt = 100f;
    public float bloodFlashSpeed = 1f;
    public float ultFlashSpeed = 8f;

    [Header("UI Yazýlarý")]
    public GameObject ultReadyText;

    [Header("Karakter Ayarlarý")]
    public GameObject playerModel;
    public MonoBehaviour movementScript;
    public float deathCameraLift = 5f;

    private bool isDead = false;

    void Start()
    {
        Time.timeScale = 1f;
        if (deathMenu != null) deathMenu.SetActive(false);
        if (bloodOverlay != null) bloodOverlay.gameObject.SetActive(false);
        if (ultReadyText != null) ultReadyText.SetActive(false);
    }

    void Update()
    {
        if (isDead) return;

        // --- TEST TUÞLARI ---
        if (Input.GetKey(KeyCode.I)) currentHealth += 50f * Time.deltaTime;
        if (Input.GetKey(KeyCode.K)) currentHealth -= 50f * Time.deltaTime;
        if (Input.GetKey(KeyCode.O)) currentUlt += 50f * Time.deltaTime;
        if (Input.GetKey(KeyCode.L)) currentUlt -= 50f * Time.deltaTime;

        // --- ULTÝ KULLANIMI ---
        if (Input.GetKeyDown(KeyCode.E) && currentUlt >= maxUlt)
        {
            currentUlt = 0f;
        }

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        currentUlt = Mathf.Clamp(currentUlt, 0, maxUlt);

        healthFill.fillAmount = currentHealth / maxHealth;

        // Senin býraktýðýn görsel %95 hesabý:
        float visualUlt = currentUlt / (maxUlt * 1.1f);
        ultFill.fillAmount = Mathf.Clamp01(visualUlt);

        // --- ULTÝ EFEKTÝ ---
        if (currentUlt >= maxUlt)
        {
            if (ultReadyText != null) ultReadyText.SetActive(true);

            float lerpTime = Mathf.PingPong(Time.time * ultFlashSpeed, 1f);

            Color acikMavi = new Color(0.2f, 0.6f, 1f, 1f);
            Color koyuMavi = new Color(0f, 0.1f, 0.5f, 1f);

            ultFill.color = Color.Lerp(acikMavi, koyuMavi, lerpTime);
        }
        else
        {
            if (ultReadyText != null) ultReadyText.SetActive(false);
            ultFill.color = new Color(0.2f, 0.6f, 1f, 1f);
        }

        HandleHealthEffects();
    }

    void HandleHealthEffects()
    {
        if (currentHealth <= 0 && !isDead) Die();
        else if (currentHealth <= (maxHealth * 0.25f) && !isDead)
        {
            if (bloodOverlay != null)
            {
                bloodOverlay.gameObject.SetActive(true);
                float bAlpha = Mathf.PingPong(Time.time * bloodFlashSpeed, 0.3f);
                bloodOverlay.color = new Color(bloodOverlay.color.r, bloodOverlay.color.g, bloodOverlay.color.b, bAlpha);
            }
        }
        else if (bloodOverlay != null) bloodOverlay.gameObject.SetActive(false);
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // 1. HER ÞEYÝ DONDUR
        if (movementScript != null) movementScript.enabled = false;

        Animator anim = playerModel.GetComponentInChildren<Animator>();
        if (anim != null) anim.enabled = false; // Yürüme animasyonunda donsun

        CharacterController cc = playerModel.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        // 2. EKRANI KARART
        if (bloodOverlay != null)
        {
            bloodOverlay.gameObject.SetActive(true);
            // Ekraný hýzlýca koyu kýrmýzýya boyayarak kusurlarý gizle
            bloodOverlay.color = new Color(0.2f, 0f, 0f, 0.8f);
        }

        // 3. SÝNEMATÝK KAMERA HAREKETÝ
        if (Camera.main != null)
        {
            // ÖNEMLÝ: Kamerayý karakterden ayýr (SetParent(null) yapmýyoruz çünkü hareket ettireceðiz)
            // Eðer kameran Cinemachine gibi bir script ile baðlýysa, o scripti burada kapatmalýsýn.
            // Örneðin: Camera.main.GetComponent<CinemachineFreeLook>().enabled = false;

            // Kameranýn þu anki scriptini kapatýp onu serbest býrakýyoruz (varsa)
            MonoBehaviour[] camScripts = Camera.main.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in camScripts) script.enabled = false;

            // Kamerayý yavaþça yukarý yükseltecek ve aþaðý baktýracak olan Coroutine'i baþlatýyoruz
            StartCoroutine(AnimateDeathCamera());
        }

        Invoke("ShowDeathMenu", 1.2f);
    }

    // Kamerayý yükseltecek olan yeni hayali fonksiyonumuz (Coroutine):
    System.Collections.IEnumerator AnimateDeathCamera()
    {
        Transform camTrans = Camera.main.transform;
        Vector3 startPos = camTrans.position;
        // Kamerayý olduðu yerden deathCameraLift kadar yukarý taþýyacak hedef pozisyon
        Vector3 endPos = camTrans.position + new Vector3(0, deathCameraLift, 0);

        Quaternion startRot = camTrans.rotation;
        // Kamerayý aþaðýya (karaktere) doðru baktýracak hedef dönüþ
        Quaternion endRot = Quaternion.LookRotation(playerModel.transform.position - endPos);

        float elapsed = 0f;
        float duration = 1.0f; // Yükselme süresi

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = elapsed / duration;

            // Pozisyonu ve dönüþü yavaþça (Lerp) hedef deðerlere yaklaþtýr
            camTrans.position = Vector3.Lerp(startPos, endPos, percent);
            camTrans.rotation = Quaternion.Lerp(startRot, endRot, percent);

            yield return null; // Bir sonraki kareyi bekle
        }
    }

    void ShowDeathMenu()
    {
        if (deathMenu != null) deathMenu.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    public void GoToMainMenu() { Time.timeScale = 1f; SceneManager.LoadScene("MainMenuScene"); }
}