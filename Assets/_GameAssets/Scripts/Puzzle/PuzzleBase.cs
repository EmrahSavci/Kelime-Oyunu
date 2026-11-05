using UnityEngine;

public class PuzzleBase:MonoBehaviour
{
    public CivilizationType CivilizationType;
    public string civilizationPuzzleTitle;
    public string civilizationPuzzleDescription;
    public AudioSource civilizationPuzzleAudioSource;
    public AudioClip clickSound;
    public AudioClip completeSound;
    public float puzzleDuration = 60f; // Duration of the puzzle in seconds
    public float GetPuzzleDuration()
    {
        return puzzleDuration; // Return the duration of the puzzle in seconds
    }
}
