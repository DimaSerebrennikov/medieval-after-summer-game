using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuOtherScript : MonoBehaviour
{
    [SerializeField] GameObject canvas;
    [SerializeField] GameObject canvasPrevious;
    [SerializeField] GameObject blockAd;
    [SerializeField] GameObject language;
    [SerializeField] GameObject sounds;
    [SerializeField] GameObject aboutGame;
    [SerializeField] GameObject russian;
    [SerializeField] GameObject english;
    [SerializeField] GameObject ukrainian;
    [SerializeField] GameObject german;
    [SerializeField] GameObject french;
    [SerializeField] GameObject italian;
    [SerializeField] GameObject spanish;
    [SerializeField] GameObject chinese;
    [SerializeField] GameObject japanese;
    [SerializeField] GameObject korean;
    [SerializeField] GameObject aboutMe;
    [SerializeField] GameObject character;
    [SerializeField] GameObject aboutGameInside;
    [SerializeField] GameObject textAboutMe;
    [SerializeField] TextMeshProUGUI soundButtonText;
    [SerializeField] GameObject hero2Button;
    [SerializeField] GameObject hero3Button;
    [SerializeField] Sprite hero3Sprite;
    [SerializeField] Sprite hero3SpriteEmpty;
    [SerializeField] Sprite hero2Sprite;
    [SerializeField] Sprite hero2SpriteEmpty;
    [SerializeField] GameObject lockerHero3;
    [SerializeField] TextMeshProUGUI textGoalHero3;
    [SerializeField] Animator hero2Animator;
    [SerializeField] Animator hero3Animator;
    [SerializeField] GameObject image2;
    [SerializeField] GameObject image3;
    float switchReturn;
    bool hero3Available;
    public static string soundOff;
    public static string soundOn;
    void Start()
    {
        switchReturn = 0;
        hero3Available = false;
    }

    public void AdBlock()
    {
        Application.OpenURL("https://play.google.com/store/apps/details?id=com.SereDim.MedievalAfterSummer");
    }
    public void MenuDisablerOtherMenu()
    {
        TypeSoundScript.PlayTypeSound();
        canvas.SetActive(false);
        Time.timeScale = 1;
        if (switchReturn != 0)
        {
            blockAd.SetActive(true);
            language.SetActive(true);
            sounds.SetActive(true);
            aboutGame.SetActive(true);
            aboutMe.SetActive(true);
            character.SetActive(true);
        }
        switchReturn = 0;
    }
    public void ReturnButtonFunc()
    {
        TypeSoundScript.PlayTypeSound();
        if (switchReturn == 0)
        {
            canvas.SetActive(false);
            canvasPrevious.SetActive(true);
        }
        else
        {
            blockAd.SetActive(true);
            language.SetActive(true);
            sounds.SetActive(true);
            aboutGame.SetActive(true);
            aboutMe.SetActive(true);
            character.SetActive(true);
            hero2Button.SetActive(false);
            hero3Button.SetActive(false);
            lockerHero3.SetActive(false);
            aboutGameInside.SetActive(false);
            russian.SetActive(false);
            english.SetActive(false);
            textAboutMe.SetActive(false);
            ukrainian.SetActive(false);
            german.SetActive(false);
            french.SetActive(false);
            spanish.SetActive(false);
            italian.SetActive(false);
            chinese.SetActive(false);
            japanese.SetActive(false);
            korean.SetActive(false);
            switchReturn = 0;
        }
    }
    public void LanguageButtonFunc()
    {
        TypeSoundScript.PlayTypeSound();
        switchReturn = 1;
        blockAd.SetActive(false);
        language.SetActive(false);
        sounds.SetActive(false);
        aboutGame.SetActive(false);
        aboutMe.SetActive(false);
        character.SetActive(false);
        russian.SetActive(true);
        english.SetActive(true);
        ukrainian.SetActive(true);
        german.SetActive(true);
        french.SetActive(true);
        spanish.SetActive(true);
        italian.SetActive(true);
        chinese.SetActive(true);
        japanese.SetActive(true);
        korean.SetActive(true);
    }
    public void AboutGameButtonFunc()
    {
        TypeSoundScript.PlayTypeSound();
        switchReturn = 2;
        blockAd.SetActive(false);
        language.SetActive(false);
        sounds.SetActive(false);
        aboutGame.SetActive(false);
        aboutMe.SetActive(false);
        character.SetActive(false);
        aboutGameInside.SetActive(true);
    }
    public void AboutMeButtonFunc()
    {
        TypeSoundScript.PlayTypeSound();
        switchReturn = 3;
        blockAd.SetActive(false);
        language.SetActive(false);
        sounds.SetActive(false);
        aboutGame.SetActive(false);
        aboutMe.SetActive(false);
        character.SetActive(false);
        textAboutMe.SetActive(true);
    }
    public void CharacterButtonFunc()
    {
        TypeSoundScript.PlayTypeSound();
        switchReturn = 3;
        blockAd.SetActive(false);
        language.SetActive(false);
        sounds.SetActive(false);
        aboutGame.SetActive(false);
        aboutMe.SetActive(false);
        character.SetActive(false);
        hero2Button.SetActive(true);
        hero3Button.SetActive(true);
        if (PlayerPrefs.GetInt("Record") < 10)
        {
            textGoalHero3.SetText($"0{PlayerPrefs.GetInt("Record")} / 18");
        }
        else
        {
            textGoalHero3.SetText($"{PlayerPrefs.GetInt("Record")} / 18");
        }

        if (PlayerPrefs.GetInt("Record") >= 18)
        {
            hero3Available = true;
            lockerHero3.SetActive(false);
        }
        else
        {
            lockerHero3.SetActive(true);
            hero3Available = false;
        }
        CheckSpriteCharacter();
    }
    public void SoundButtonFunc()
    {
        if (AudioListener.volume == 1)
        {
            AudioListener.volume = 0;
            soundButtonText.SetText(soundOff);
        }
        else
        {
            soundButtonText.SetText(soundOn);
            AudioListener.volume = 1;
            TypeSoundScript.PlayTypeSound();
        }
    }
    public void ChooseHero2()
    {
        TypeSoundScript.PlayTypeSound();
        PlayerPrefs.SetInt("Character", 2);
        CheckSpriteCharacter();
    }
    public void ChooseHero3()
    {
        if (hero3Available)
        {
            TypeSoundScript.PlayTypeSound();
            PlayerPrefs.SetInt("Character", 3);
            CheckSpriteCharacter();
        }
    }
    private void CheckSpriteCharacter()
    {
        if (PlayerPrefs.GetInt("Character") == 3)
        {
            hero3Animator.Play("Active");
            hero2Animator.Play("Passive");
            image2.SetActive(false);
            image3.SetActive(true);

        }
        else
        {
            hero2Animator.Play("Active");
           hero3Animator.Play("Passive");
            image3.SetActive(false);
            image2.SetActive(true);
        }
    }
}
