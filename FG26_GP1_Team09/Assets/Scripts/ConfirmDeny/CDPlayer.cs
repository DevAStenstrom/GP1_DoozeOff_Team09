using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Plugins.Core;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CDPlayer : MonoBehaviour
{
    PlayerInputManager input;
    ConfirmDenyManager cdManager;
    PlayerData playerData;
    [SerializeField] private List<int> candidates;
    [SerializeField] Transform[] slots;
    const int VisibleCount = 5;
    [SerializeField] float moveSpeed = 20f;
    [SerializeField] PressFlash aFlash;
    [SerializeField] PressFlash bFlash;
    [SerializeField] GameObject resultNum;
    [SerializeField] float shakeStrength = 10f;
    [SerializeField] float shakeDuration = 0.4f;
    [SerializeField] float shakeFrequency = 40f;

    Image correctImage;
    [SerializeField] float correctHold = 0.3f;
    [SerializeField] float correctFade = 0.3f;
    [SerializeField] Transform PlayerSlot;
    [SerializeField] GameObject Player;
    [SerializeField] ShapesConnectedToColors playerShapes;
    private Animator animator;

    Coroutine correctRoutine;
    Transform resultNumSpawner;
    Vector3 scoreRestPosition;
    Coroutine shakeRoutine;
    Transform scoreHolderTransform;

    readonly List<GameObject> queue = new();
    void Awake() => input = GetComponent<PlayerInputManager>();

    public void Initatialize(PlayerData playerData, ConfirmDenyManager cdManager, List<int> copy, GameObject playerUI)
    {
        this.playerData = playerData;
        this.cdManager = cdManager;
        candidates = copy;
        aFlash = playerUI.transform.Find("Abutton/flash").GetComponent<PressFlash>();
        bFlash = playerUI.transform.Find("Bbutton/flash").GetComponent<PressFlash>();
        playerUI.transform.Find("Shape").GetComponent<Image>().sprite = playerShapes.GetShape(playerData.colorIndex);
        playerUI.transform.Find("Shape").GetComponent<Image>().color = playerData.color;
        resultNumSpawner = playerUI.transform.Find("Image/ResultNumSpawner");
        scoreHolderTransform = playerUI.transform.Find("Image");
        correctImage = playerUI.transform.Find("Glow").GetComponent<Image>();
        animator = Instantiate(Player, PlayerSlot, false).GetComponent<Animator>();
        animator.transform.position = PlayerSlot.transform.position;
        animator.gameObject.GetComponent<LobbyBed>().SetColor(playerData.color);


        for (int i = 0; i < VisibleCount && i < candidates.Count; i++) queue.Add(Spawn(i, slots[i].position));
    }

    void Update()
    {
        for (int i = 0; i < queue.Count; i++)
        {
            queue[i].transform.position = Vector3.MoveTowards(queue[i].transform.position, slots[i].position, moveSpeed * Time.deltaTime);
        }
            

        if(cdManager.GetStarted())
        {
            if (input.aButton.performed) 
            {
                aFlash.Flash();
                animator.Play("Pull_Lever_Left_incLever", 0,0f);
                Answer(saysDeny: false);
            }
            else if (input.bButton.performed)
            {
                bFlash.Flash();
                animator.Play("Pull_Lever_Right_incLever",0,0f);
                Answer(saysDeny: true); 
            } 
        }

    }
    void Answer(bool saysDeny)
    {
        bool isDeny = candidates[0] == 1;
        GameObject resultText = Instantiate(resultNum, resultNumSpawner, false);
        TMP_Text textNum = resultText.GetComponent<TMP_Text>();
        if (saysDeny == isDeny) 
        {
            cdManager.AddPoints(playerData, 1);
            textNum.text = "+1";
            AudioManager.Instance.PlaySound("correctSFX", 0.1f);
            FlashCorrect();
        }
        else 
        {
            cdManager.AddPoints(playerData, -1);
            textNum.text = "-1";
            AudioManager.Instance.PlaySound("incorrectSFX", 0.075f);
            ShakeScore();
        }
        Destroy(resultText, 1.2f);
        RemoveAndMove();
    }

    private void RemoveAndMove()
    {
        if(candidates.Count <= 0) return;
        candidates.RemoveAt(0);
        Destroy(queue[0]);
        queue.RemoveAt(0);

        int next = VisibleCount - 1;
        if (next < candidates.Count)
        {
            Vector3 last = slots[VisibleCount - 1].position;
            Vector3 beyond = last + (last - slots[VisibleCount - 2].position);
            queue.Add(Spawn(next, beyond));
        }
    }

    GameObject Spawn(int candidateIndex, Vector3 position)
    {
        GameObject prefab = candidates[candidateIndex] == 0 ? cdManager.GetRandomConfirm() : cdManager.GetRandomDeny();
        return Instantiate(prefab, position, slots[0].rotation * prefab.transform.rotation, transform);
    }

    void ShakeScore()
    {
        if (scoreHolderTransform == null) return;

        if (shakeRoutine != null)                   
        {
            StopCoroutine(shakeRoutine);
            scoreHolderTransform.localPosition = scoreRestPosition;
        }

        scoreRestPosition = scoreHolderTransform.localPosition;
        shakeRoutine = StartCoroutine(ShakeRoutine());
    }

    IEnumerator ShakeRoutine()
    {
        float seed = Random.value * 100f;

        for (float t = 0f; t < shakeDuration; t += Time.unscaledDeltaTime)
        {
            float fade = 1f - t / shakeDuration;
            float x = (Mathf.PerlinNoise(seed, t * shakeFrequency) - 0.5f) * 2f;
            float y = (Mathf.PerlinNoise(seed + 50f, t * shakeFrequency) - 0.5f) * 2f;
            scoreHolderTransform.localPosition = scoreRestPosition + new Vector3(x, y, 0f) * (shakeStrength * fade);
            yield return null;
        }

        scoreHolderTransform.localPosition = scoreRestPosition;
        shakeRoutine = null;
    }

    void FlashCorrect()
    {
        if (correctImage == null) return;
        if (correctRoutine != null) StopCoroutine(correctRoutine);   // restart if answered again quickly
        correctRoutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        SetCorrectAlpha(1f);
        yield return new WaitForSecondsRealtime(correctHold);

        for (float t = 0f; t < correctFade; t += Time.unscaledDeltaTime)
        {
            SetCorrectAlpha(1f - t / correctFade);
            yield return null;
        }

        SetCorrectAlpha(0f);
        correctRoutine = null;
    }

    void SetCorrectAlpha(float a)
    {
        Color c = correctImage.color;
        c.a = a;
        correctImage.color = c;
    }
}
