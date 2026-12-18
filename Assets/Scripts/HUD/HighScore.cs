using TMPro;
using UnityEngine;
[RequireComponent(typeof(PlayerController))]
public class HighScore : MonoBehaviour
{
    [SerializeField] private TMP_Text highScoreText;
    public int HighestScore { get; private set; }
    private PlayerController playerController;
    private bool wasGrounded;
    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }
    private void Start()
    {
        UpdateDisplay();
    }
    private void Update()
    {
        bool isGrounded = playerController.IsGrounded;
        if (isGrounded && !wasGrounded)
        {
            int landingScore = (int)(transform.position.y * 500);
            if (landingScore > HighestScore)
            {
                HighestScore = landingScore;
                UpdateDisplay();
            }
        }
        wasGrounded = isGrounded;
    }
    private void UpdateDisplay()
    {
        if (highScoreText != null)
        {
            highScoreText.text = $"High Score: {HighestScore}";
        }
    }
}