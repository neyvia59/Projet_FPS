using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public static Timer Instance;
    public float TimeInSeconds;
    private TextMeshProUGUI _text;
    private bool _hasEnded;
    private Image _medalImage;
    [SerializeField] private List<float> _timesToReach = new List<float> ();
    [SerializeField] private List<Sprite> _medalSprites = new List<Sprite>();
    [SerializeField] private float _shakeStrength = 1.5f;


    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        TimeInSeconds = 0;
        _text = GetComponentInChildren<TextMeshProUGUI>();
        _text.gameObject.SetActive(false);
        _medalImage = GetComponentInChildren<Image>();
        _medalImage.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (PauseMenu.Instance.IsInPause || _hasEnded) return;


        TimeInSeconds += Time.deltaTime;
    }


    public void UpdateText()
    {
        _medalImage.gameObject.SetActive(true);
        _medalImage.DOFade(0, 0);

        for (int i = 0; i < _timesToReach.Count; i++)
        {
            if(TimeInSeconds < _timesToReach[i])
            {
                _medalImage.sprite = _medalSprites[i];


                break;
            }
        }



     
        _text.gameObject.SetActive(true);
        _text.DOFade(0, 0);
        _text.DOFade(1, 0.7f).OnComplete(Punch);

        _hasEnded = true;
        int hour=0;
        int minute=0;
        int seconds = 0;
        int milli = 0;

        hour = (int) TimeInSeconds / 3600;

        TimeInSeconds -= hour * 3600;

        minute = (int)TimeInSeconds / 60;

        TimeInSeconds -= minute * 60;

        seconds = (int)TimeInSeconds;
        milli = (int)((TimeInSeconds-seconds)*100);


        if(hour != 0)
        {
            _text.text = $@"{hour}:{minute}:{seconds}:{milli}";
        }
        else
        {
            _text.text = $@"{minute}:{seconds}:{milli}";
        }

    }

    private void Punch()
    {

        _text.transform.DOShakeScale( 0.7f, _shakeStrength).SetEase(Ease.InBounce).OnComplete(ShowMedal);
    }

    private void ShowMedal()
    {
        _medalImage.DOFade(1, 0.7f);
    }
}
