using UnityEngine;
using System.Collections;

public class SetTextEvent : MonoBehaviour, IClapEvent
{
    public string eventName = "SetText";   // ��� ������
    public string TextId;

    public FaceAnim faceAnim;
    AudioSource audioSource;
    SpriteRenderer Face;
    public Sprite FaceSprite;

    private void Start()
    {
        ClapsManager.clapsManager.RegisterEvent(eventName, this);
        Face = faceAnim.GetComponent<SpriteRenderer>();
        audioSource = faceAnim.GetComponent<AudioSource>();
    }

    public void Trigger()
    {
        StartCoroutine(SetTextCoroutine());
    }

    private IEnumerator SetTextCoroutine()
    {
        Face.sprite = FaceSprite;
        yield return new WaitForSeconds(0.5f);

        SetText.Instance.Set(TextId);

        yield break;
    }

    private void OnEnable()
    {
        ChristinaCreatesGames.Typography.Typewriter.TextWriter.TextStarted += OnTextStarted;
        ChristinaCreatesGames.Typography.Typewriter.TextWriter.CompleteTextRevealed += OnTextCompleted;
    }

    private void OnDisable()
    {
        ChristinaCreatesGames.Typography.Typewriter.TextWriter.TextStarted -= OnTextStarted;
        ChristinaCreatesGames.Typography.Typewriter.TextWriter.CompleteTextRevealed -= OnTextCompleted;
    }

    private void OnTextStarted()
    {
        faceAnim.DoAnim = true;
        audioSource.mute = false;
    }

    private void OnTextCompleted()
    {
        faceAnim.DoAnim = false;
        audioSource.mute = true;
    }
}
