using UnityEngine;
using UnityEngine.UI;

public class Audiomanager : MonoBehaviour
{
    public Sound[] sounds;
    public Button[] buttons;

    int m, s;
    public Image msc, snd, msc1, snd1;

    public Sprite music1, music0, sound1, sound0;

    public Button mMusic, mSound, oMusic, oSound;


    void Awake()
    {
        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
        }
    }

    private void Start()
    {
        mMusic.onClick.AddListener(Cmusic);
        oMusic.onClick.AddListener(Cmusic);
        mSound.onClick.AddListener(Csound);
        oSound.onClick.AddListener(Csound);

        foreach (Button button in buttons)
        {
            button.onClick.AddListener(ClickSound);
        }
   
        Fxaudio();
    }

    public void Fxaudio()
    {
        m = PlayerPrefs.GetInt("moosic",1);
        s = PlayerPrefs.GetInt("sownd",1);

       
        if (m == 1) { UnMute("music"); m = 0; msc.sprite = music0; msc1.sprite = music0;  }
        else if (m == 0) { Mute("music"); m = 1; msc.sprite = music1; msc1.sprite = music1;}
        if (s == 1) { SoundOn(); s = 0; snd.sprite = sound0; snd1.sprite = sound0;}
        else if (s == 0) { SoundOff(); s = 1; snd.sprite = sound1; snd1.sprite = sound1;}

        Play("music");
    }

    public void Cmusic()
    {
        if (m == 1) { UnMute("music"); m = 0; PlayerPrefs.SetInt("moosic", 1); msc.sprite = music0; msc1.sprite = music0; }
        else { Mute("music"); m = 1; PlayerPrefs.SetInt("moosic", 0); msc.sprite = music1; msc1.sprite = music1; }
       // Debug.Log("hien"+m);
    }

    public void Csound()
    {
        if (s == 1) { SoundOn();  s = 0; PlayerPrefs.SetInt("sownd", 1); snd.sprite = sound0; snd1.sprite = sound0;}
        else { SoundOff();  s = 1; PlayerPrefs.SetInt("sownd", 0); snd.sprite = sound1; snd1.sprite = sound1;}
       // Debug.Log("hient"+s);
    }

   
    public void ClickSound(){ Play("click"); }
    public void WinSound(){ Play("win"); }
    public void FailSound(){ Play("fail"); }
    public void CorrectSound(){Play("correct");}
    public void WrongSound(){Play("wrong");}

    public void SoundOff()
    {
        Mute("click");
        Mute("win");
        Mute("fail");
        Mute("correct");
        Mute("wrong");
        //Debug.Log("offfffff");
    }
    public void SoundOn()
    {
        UnMute("click");
        UnMute("win");
        UnMute("fail");
        UnMute("correct");
        UnMute("wrong");
        //Debug.Log("onnnnnnnnnn");
    }
   

    public void Play(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);
        if(s==null)
        {
            Debug.Log("Sound:" + name + "not found on game");
            return;
        }

        s.source.Play();
    }

    public void Stop(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);

        s.source.Stop();
    }
   
    public void Mute(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);

        s.source.mute = true;
    }
    public void UnMute(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);

        s.source.mute = false;
    }

}

[System.Serializable]
public class Sound
{
    public string name;

    public AudioClip clip;

    [Range(0f, 1f)]
    public float volume;

    [Range(.1f, 3f)]
    public float pitch;

    public bool loop;


    [HideInInspector]
    public AudioSource source;
}


