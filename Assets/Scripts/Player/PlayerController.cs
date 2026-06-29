using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    SurfaceEffector2D se;
    [SerializeField] float TorqueAmount;
    [SerializeField] float boostSpeed;
    [SerializeField] float baseSpeed;
    [SerializeField] float slowSpeed;
    [SerializeField] float jumpForce = 15f;
    [SerializeField] LayerMask groundLayer;

    [Header("Trick Jump Boost")]
    [Min(0f)] public float trickJumpBoostForce = 8f;
    [Min(0f)] public float trickJumpBoostCooldown = 0.5f;
    public bool isDoingTrick = false;

    [Header("Obstacle Penalty")]
    [Min(0)] public int scorePenalty = 10;
    [Min(0f)] public float blinkDuration = 1f;
    [Min(0f)] public float invincibilityDuration = 1.2f;
    [SerializeField, Min(0.02f)] float blinkInterval = 0.1f;

    bool canMove = true;
    bool isJumping = false;
    bool isGrounded = false;
    bool isInvincible = false;
    bool hasUsedTrickJumpBoost = false;

    float nextTrickJumpBoostTime = 0f;

    SpriteRenderer[] playerSpriteRenderers;
    bool[] originalSpriteStates;

    float totalRotation = 0f;
    float lastRotation = 0f;
    float savedSpeed = 0f;
    int comboMultiplier = 1;
    public int score = 0;

    public TMP_Text scoreText;
    public TMP_Text speedText;
    public TMP_Text comboText;

    Vector2 startPosition;
    float distanceTraveled = 0f;
    public TMP_Text distanceText;

    [SerializeField] GameObject spinTextPrefab;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        se = FindFirstObjectByType<SurfaceEffector2D>();
        startPosition = transform.position;
        CachePlayerSpriteRenderers();
        StyleHudText();
        UpdateScoreUI();
    }

    private void StyleHudText()
    {
        Color primaryColor = new Color(0.95f, 1f, 0.05f, 1f);
        Color outlineColor = new Color(0.01f, 0.02f, 0.06f, 1f);

        ApplyHudTextStyle(scoreText, primaryColor, outlineColor);
        ApplyHudTextStyle(speedText, primaryColor, outlineColor);
        ApplyHudTextStyle(distanceText, primaryColor, outlineColor);
        ApplyHudTextStyle(comboText, new Color(1f, 0.45f, 0.04f, 1f), outlineColor);
    }

    private static void ApplyHudTextStyle(TMP_Text text, Color faceColor, Color outlineColor)
    {
        if (text == null)
        {
            return;
        }

        text.color = faceColor;
        text.faceColor = faceColor;
        text.outlineColor = outlineColor;
        text.outlineWidth = 0.22f;
        text.UpdateMeshPadding();
    }

    private void Update()
    {
        if (canMove)
        {
            RotatePlayer();
            Boost();
            CalculateSpeedScore();
            CalculateDistance();
            UpdateSpeedUI();
            UpdateDistanceUI();
            PerformSpin();
            UpdateTrickState();
            HandleJump();
        }
    }
    void HandleJump()
    {
        if (!Input.GetKeyDown(KeyCode.Space))
        {
            return;
        }

        if (isGrounded)
        {
            // Space always performs the normal jump while the board is on the ground.
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
            isJumping = true;
            Debug.Log("Jump triggered with Space.");
        }
        else if (isDoingTrick && !hasUsedTrickJumpBoost && Time.time >= nextTrickJumpBoostTime)
        {
            // Apply one upward impulse while this airborne trick is active.
            rb.AddForce(Vector2.up * trickJumpBoostForce, ForceMode2D.Impulse);
            hasUsedTrickJumpBoost = true;
            nextTrickJumpBoostTime = Time.time + trickJumpBoostCooldown;
        }
    }

    void UpdateTrickState()
    {
        bool isPressingSpinInput = Input.GetKey(KeyCode.A) ||
                                   Input.GetKey(KeyCode.LeftArrow) ||
                                   Input.GetKey(KeyCode.D) ||
                                   Input.GetKey(KeyCode.RightArrow);
        bool shouldBeDoingTrick = isJumping && isPressingSpinInput;

        if (shouldBeDoingTrick && !isDoingTrick)
        {
            // A new airborne spin gets one fresh trick-jump boost.
            isDoingTrick = true;
            hasUsedTrickJumpBoost = false;
        }
        else if (!shouldBeDoingTrick && isDoingTrick)
        {
            EndTrick();
        }
    }

    void EndTrick()
    {
        isDoingTrick = false;
        hasUsedTrickJumpBoost = false;
    }

    void CalculateDistance()
    {
        distanceTraveled = Vector2.Distance(startPosition, transform.position);
    }
    void UpdateDistanceUI()
    {
        if (distanceText != null)
        {
            distanceText.text = "Distance: " + distanceTraveled.ToString("F2") + " m";
        }
    }
    void Boost()
    {
        if (!isJumping)
        {
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                se.speed = boostSpeed;
            }
            else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                se.speed = slowSpeed;
            }
            else
            {
                se.speed = baseSpeed;
            }
        }
        //else
        //{
        //    rb.linearVelocity = new Vector2(savedSpeed, rb.linearVelocity.y);
        //}
    }

    void RotatePlayer()
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            rb.AddTorque(TorqueAmount);
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            rb.AddTorque(-TorqueAmount);
        }
    }

    public void DisableController()
    {
        canMove = false;
    }

    void CalculateSpeedScore()
    {
        //float speed = rb.linearVelocity.magnitude;
        //if (speed > 3f)
        //{
        //    score += (int)(speed * Time.deltaTime * 10 * comboMultiplier);
        //}
        //UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
        if (comboText != null)
        {
            comboText.text = "Combo x" + comboMultiplier;
        }
    }

    void UpdateSpeedUI()
    {
        if (speedText != null)
        {
            float speed = rb.linearVelocity.magnitude;
            speedText.text = "Speed: " + speed.ToString("F2") + " m/s";
        }
    }

    void PerformSpin()
    {
        float currentRotation = transform.rotation.eulerAngles.z;
        float rotationDifference = Mathf.DeltaAngle(lastRotation, currentRotation);
        totalRotation += Mathf.Abs(rotationDifference);
        lastRotation = currentRotation;

        if (totalRotation >= 290f)
        {
            comboMultiplier++;
            score += 100 * comboMultiplier;
            UpdateScoreUI();
            totalRotation = 0f;

            // Completing a full spin ends this trick. Continued rotation can
            // start another trick, while the cooldown prevents rapid boost spam.
            EndTrick();

            ShowSpinText();
            UpdateComboUI();
        }
    }

    void UpdateComboUI()
    {
        if (comboText != null)
        {
            comboText.text = "Combo x" + comboMultiplier;
        }
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        TryApplyObstaclePenalty(collision.collider);

        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            isJumping = false;
            EndTrick();
            totalRotation = 0f;
            comboMultiplier = 1;
            UpdateComboUI();
            SurfaceEffector2D newSurface = collision.gameObject.GetComponent<SurfaceEffector2D>();
            if (newSurface != null)
            {
                se = newSurface;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryApplyObstaclePenalty(other);
    }

    private void TryApplyObstaclePenalty(Collider2D obstacleCollider)
    {
        if (isInvincible || !HasObstacleTag(obstacleCollider.transform))
        {
            return;
        }

        // Deduct the Inspector-configured penalty immediately, without allowing
        // the score to become negative. AddScore and collectible scoring are unchanged.
        score = Mathf.Max(0, score - scorePenalty);
        UpdateScoreUI();

        // One coroutine owns both the visual blink and the temporary protection,
        // preventing repeated trigger/collision callbacks from charging many hits.
        StartCoroutine(BlinkAndInvincibilityRoutine());
    }

    private static bool HasObstacleTag(Transform target)
    {
        // Check parents too, so a collider on a child of a tagged obstacle works.
        while (target != null)
        {
            if (target.CompareTag("Obstacle") || target.CompareTag("Rock"))
            {
                return true;
            }

            target = target.parent;
        }

        return false;
    }

    private void CachePlayerSpriteRenderers()
    {
        playerSpriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        originalSpriteStates = new bool[playerSpriteRenderers.Length];

        for (int i = 0; i < playerSpriteRenderers.Length; i++)
        {
            originalSpriteStates[i] = playerSpriteRenderers[i].enabled;
        }
    }

    private IEnumerator BlinkAndInvincibilityRoutine()
    {
        isInvincible = true;
        float invincibilityEndTime = Time.time + Mathf.Max(blinkDuration, invincibilityDuration);
        float blinkEndTime = Time.time + blinkDuration;
        bool spritesVisible = false;

        // Blink every child SpriteRenderer, while preserving renderers that were
        // already disabled before the penalty occurred.
        while (Time.time < blinkEndTime)
        {
            SetPlayerSpritesVisible(spritesVisible);
            spritesVisible = !spritesVisible;
            yield return new WaitForSeconds(blinkInterval);
        }

        RestorePlayerSpriteStates();

        while (Time.time < invincibilityEndTime)
        {
            yield return null;
        }

        isInvincible = false;
    }

    private void SetPlayerSpritesVisible(bool visible)
    {
        for (int i = 0; i < playerSpriteRenderers.Length; i++)
        {
            if (playerSpriteRenderers[i] != null)
            {
                playerSpriteRenderers[i].enabled = visible && originalSpriteStates[i];
            }
        }
    }

    private void RestorePlayerSpriteStates()
    {
        if (playerSpriteRenderers == null || originalSpriteStates == null)
        {
            return;
        }

        for (int i = 0; i < playerSpriteRenderers.Length; i++)
        {
            if (playerSpriteRenderers[i] != null)
            {
                playerSpriteRenderers[i].enabled = originalSpriteStates[i];
            }
        }
    }

    private void OnDisable()
    {
        // Avoid leaving the player invisible if this component is disabled mid-blink.
        RestorePlayerSpriteStates();
        isInvincible = false;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            isJumping = true;
            lastRotation = transform.rotation.eulerAngles.z;
            savedSpeed = rb.linearVelocity.x;
        }
    }

    void ShowSpinText()
    {
        if (spinTextPrefab != null)
        {
            GameObject spinText = Instantiate(spinTextPrefab, transform.position + Vector3.up * 2, Quaternion.identity);
            TextMeshPro tmp = spinText.GetComponent<TextMeshPro>();

            if (tmp != null)
            {
                tmp.text = "+100 x" + comboMultiplier;
                Renderer renderer = tmp.GetComponent<Renderer>();
                renderer.sortingLayerName = "UI";
                renderer.sortingOrder = 100;

                StartCoroutine(AnimateSpinText(spinText));
            }
        }
    }

    IEnumerator AnimateSpinText(GameObject textObject)
    {
        float duration = 1f;
        float elapsedTime = 0f;
        Vector3 startPos = textObject.transform.position;
        Vector3 endPos = startPos + new Vector3(0, 5, 0);

        TextMeshPro textMesh = textObject.GetComponent<TextMeshPro>();
        if (textMesh == null)
        {
            Debug.LogError("TextMeshPro component not found!");
            yield break;
        }
        Color startColor = textMesh.color;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            textObject.transform.position = Vector3.Lerp(startPos, endPos, t);
            textMesh.color = new Color(startColor.r, startColor.g, startColor.b, 1 - t);

            yield return null;
        }

        Destroy(textObject);
    }
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

}
