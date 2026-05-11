using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI Panelleri")]
    public GameObject deathMenu;
    public Image bloodOverlay; // Bu senin canýn %25 altýna inince yanýp sönen panelin
    public Image hitOverlay;   // YENÝ: Bu sadece hasar alýnca anlýk flaþ yapacak olan panel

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
    public float hitFlashSpeed = 10f; // Flaþýn sönme hýzý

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
        if (hitOverlay != null) hitOverlay.color = new Color(1, 0, 0, 0); // Baþlangýçta þeffaf
        if (ultReadyText != null) ultReadyText.SetActive(false);
    }

    void Update()
    {
        // HASAR FLAÞI SÖNME MANTIÐI
        if (hitOverlay != null && hitOverlay.color.a > 0)
        {
            hitOverlay.color = Color.Lerp(hitOverlay.color, new Color(1, 0, 0, 0), hitFlashSpeed * Time.deltaTime);
        }

        if (isDead) return;

        // --- TEST TUÞLARI ---
        if (Input.GetKey(KeyCode.I)) currentHealth += 50f * Time.deltaTime;

        // K tuþuna basýlý tuttuðun sürece hasar al ve flaþ tetikle
        if (Input.GetKey(KeyCode.K))
        {
            currentHealth -= 50f * Time.deltaTime;
            TriggerHitFlash();
        }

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

    void TriggerHitFlash()
    {
        if (hitOverlay != null)
        {
            
            hitOverlay.color = new Color(1, 0, 0, 0.35f);
        }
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

        if (movementScript != null) movementScript.enabled = false;
        Animator anim = playerModel.GetComponentInChildren<Animator>();
        if (anim != null) anim.enabled = false;
        CharacterController cc = playerModel.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        if (bloodOverlay != null)
        {
            bloodOverlay.gameObject.SetActive(true);
            bloodOverlay.color = new Color(0.2f, 0f, 0f, 0.8f);
        }

        if (Camera.main != null)
        {
            MonoBehaviour[] camScripts = Camera.main.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in camScripts) script.enabled = false;
            StartCoroutine(AnimateDeathCamera());
        }

        Invoke("ShowDeathMenu", 1.2f);
    }

    System.Collections.IEnumerator AnimateDeathCamera()
    {
        Transform camTrans = Camera.main.transform;
        Vector3 startPos = camTrans.position;
        Vector3 endPos = camTrans.position + new Vector3(0, deathCameraLift, 0);
        Quaternion startRot = camTrans.rotation;
        Quaternion endRot = Quaternion.LookRotation(playerModel.transform.position - endPos);

        float elapsed = 0f;
        float duration = 1.0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = elapsed / duration;
            camTrans.position = Vector3.Lerp(startPos, endPos, percent);
            camTrans.rotation = Quaternion.Lerp(startRot, endRot, percent);
            yield return null;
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
    public void GoToMainMenu() { Time.timeScale = 1f; SceneManager.LoadScene("MainMenu"); }
}