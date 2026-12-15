using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UpdateScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    private int score = 0;
    private bool scoreBlocked = false;

    public static event System.Action<int> OnScoreUpdated;

    private void OnEnable()
    {
        EnemyHealth.OnEnemyKilled += AddToScore;
        MoveToTarget.OnReachedTarget += TurnOffScoring;
    }

    private void OnDisable()
    {
        EnemyHealth.OnEnemyKilled -= AddToScore;
        MoveToTarget.OnReachedTarget -= TurnOffScoring;
    }

    private void AddToScore(int amount)
    {
        if (scoreBlocked) return;

        score += amount;
        text.text = $"Score: {score}";

        OnScoreUpdated?.Invoke(score);
    }

    private void TurnOffScoring()
    {
        scoreBlocked = true;
        text.text = $"Score: {score}\nEnemies reached base";
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
