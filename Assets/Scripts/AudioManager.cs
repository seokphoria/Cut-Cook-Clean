using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource oneShotSource;
    [SerializeField] private AudioSource stoveLoopSource;
    [SerializeField] private AudioSource boilingLoopSource;
    [SerializeField] private AudioSource walkLoopSource;
    [SerializeField] private AudioSource waterLoopSource;
    [SerializeField] private AudioSource faucetLoopSource;
    [SerializeField] private AudioSource kneadingLoopSource;

    [Header("General")]
    [SerializeField] private AudioClip grabSound;
    [SerializeField] private AudioClip dropSound;
    [SerializeField] private AudioClip equipSound;
    [SerializeField] private AudioClip chopSound;
    [SerializeField] private AudioClip buttonPressedSound;
    [SerializeField] private AudioClip ingredientIntoUtensilSound;

    [Header("Recipe")]
    [SerializeField] private AudioClip recipeCompleteSound;
    [SerializeField] private AudioClip finishedBakingSound;

    [Header("Scene")]
    [SerializeField] private AudioClip sceneOpenSound;
    [SerializeField] private AudioClip sceneCloseSound;

    [Header("Loops")]
    [SerializeField] private AudioClip stoveSound;
    [SerializeField] private AudioClip boilingSound;
    [SerializeField] private AudioClip walkSound;
    [SerializeField] private AudioClip waterFillingSound;
    [SerializeField] private AudioClip faucetRunningSound;
    [SerializeField] private AudioClip kneadingSound;


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SetupLoopSource(
            stoveLoopSource,
            stoveSound
        );

        SetupLoopSource(
            boilingLoopSource,
            boilingSound
        );

        SetupLoopSource(
            walkLoopSource,
            walkSound
        );

        SetupLoopSource(
            waterLoopSource,
            waterFillingSound
        );

        SetupLoopSource(
            faucetLoopSource,
            faucetRunningSound
        );

        SetupLoopSource(
            kneadingLoopSource,
            kneadingSound
        );
    }


    private void SetupLoopSource(
        AudioSource source,
        AudioClip clip)
    {
        if (source == null)
            return;

        source.clip = clip;
        source.loop = true;
        source.playOnAwake = false;
    }


    // -------------------------
    // ONE SHOTS
    // -------------------------

    private void PlayOneShot(AudioClip clip)
    {
        if (oneShotSource != null &&
            clip != null)
        {
            oneShotSource.PlayOneShot(clip);
        }
    }

    public void PlayGrab()
    {
        PlayOneShot(grabSound);
    }

    public void PlayDrop()
    {
        PlayOneShot(dropSound);
    }

    public void PlayEquip()
    {
        PlayOneShot(equipSound);
    }

    public void PlayChop()
    {
        PlayOneShot(chopSound);
    }

    public void PlayRecipeComplete()
    {
        PlayOneShot(recipeCompleteSound);
    }

    public void PlayFinishedBaking()
    {
        PlayOneShot(finishedBakingSound);
    }

    public void PlaySceneOpen()
    {
        PlayOneShot(sceneOpenSound);
    }

    public void PlaySceneClose()
    {
        PlayOneShot(sceneCloseSound);
    }

    public void PlayButtonPressed()
    {
        PlayOneShot(buttonPressedSound);
    }

    public void PlayIngredientIntoUtensil()
    {
        PlayOneShot(ingredientIntoUtensilSound);
    }


    // -------------------------
    // LOOPS
    // -------------------------

    private void StartLoop(AudioSource source)
    {
        if (source != null &&
            !source.isPlaying)
        {
            source.Play();
        }
    }

    private void StopLoop(AudioSource source)
    {
        if (source != null &&
            source.isPlaying)
        {
            source.Stop();
        }
    }


    public void StartStove()
    {
        StartLoop(stoveLoopSource);
    }

    public void StopStove()
    {
        StopLoop(stoveLoopSource);
    }


    public void StartBoiling()
    {
        StartLoop(boilingLoopSource);
    }

    public void StopBoiling()
    {
        StopLoop(boilingLoopSource);
    }


    public void StartWalking()
    {
        StartLoop(walkLoopSource);
    }

    public void StopWalking()
    {
        StopLoop(walkLoopSource);
    }


    public void StartWater()
    {
        StartLoop(waterLoopSource);
    }

    public void StopWater()
    {
        StopLoop(waterLoopSource);
    }

    public void StartFaucet()
    {
        StartLoop(faucetLoopSource);
    }

    public void StopFaucet()
    {
        StopLoop(faucetLoopSource);
    }

    public void StartKneading()
    {
        StartLoop(kneadingLoopSource);
    }

    public void StopKneading()
    {
        StopLoop(kneadingLoopSource);
    }
}