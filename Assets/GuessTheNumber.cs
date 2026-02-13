using TMPro;
using UnityEngine;

public class GuessTheNumber : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text headerText;
    [SerializeField] private TMP_InputField guessInput;
    [SerializeField] private GameObject submitButtonObject; // optional (drag Submit Button here)

    [Header("Game Settings")]
    [SerializeField] private int minNumber = 1;
    [SerializeField] private int maxNumber = 10;
    [SerializeField] private int maxAttempts = 3;

    private int secretNumber;
    private int attemptsRemaining;
    private bool gameOver;

    void Start()
    {
        // Forces number-only keyboard/entry (good defense)
        guessInput.contentType = TMP_InputField.ContentType.IntegerNumber;

        GameSetup();
    }

    public void GameSetup()
    {
        secretNumber = Random.Range(minNumber, maxNumber + 1);
        attemptsRemaining = maxAttempts;
        gameOver = false;

        // MATCHES the screenshot wording + line breaks
        headerText.text =
            "I'm thinking of a number between\n" +
            $"{minNumber} and {maxNumber}. You have {attemptsRemaining} attempts to\n" +
            "guess it...";

        // Clear input
        guessInput.text = "";
        guessInput.interactable = true;
        guessInput.ActivateInputField();

        // Re-enable submit if you disabled it on win/lose
        if (submitButtonObject != null)
            submitButtonObject.SetActive(true);
    }

    public void SubmitGuess()
    {
        if (gameOver) return;

        // Defense: empty input
        if (string.IsNullOrWhiteSpace(guessInput.text))
            return;

        // Defense: must parse to int
        if (!int.TryParse(guessInput.text, out int guess))
        {
            guessInput.text = "";
            guessInput.ActivateInputField();
            return;
        }

        // Defense: range check
        if (guess < minNumber || guess > maxNumber)
        {
            guessInput.text = "";
            guessInput.ActivateInputField();
            return;
        }

        // Correct guess
        if (guess == secretNumber)
        {
            gameOver = true;
            headerText.text = "Correct! You guessed it!";
            guessInput.interactable = false;

            if (submitButtonObject != null)
                submitButtonObject.SetActive(false);

            return;
        }

        // Wrong guess
        attemptsRemaining--;

        if (attemptsRemaining <= 0)
        {
            gameOver = true;
            headerText.text = $"Incorrect! You lose.\nThe number was {secretNumber}.";
            guessInput.interactable = false;

            if (submitButtonObject != null)
                submitButtonObject.SetActive(false);

            return;
        }

        // MATCHES screenshot wording exactly
        headerText.text = $"Incorrect! You have {attemptsRemaining} remaining.";

        // Clear for next attempt
        guessInput.text = "";
        guessInput.ActivateInputField();
    }
}