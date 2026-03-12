using UnityEngine;

public class ARAudioManager : MonoBehaviour
{
    public TargetTrackingState miamiTracking;
    public TargetTrackingState hyderabadTracking;

    public AudioSource miamiAudio;
    public AudioSource hyderabadAudio;

    void Start()
    {
        if (miamiAudio != null)
        {
            miamiAudio.playOnAwake = false;
            miamiAudio.Stop();
        }

        if (hyderabadAudio != null)
        {
            hyderabadAudio.playOnAwake = false;
            hyderabadAudio.Stop();
        }
    }

    void Update()
    {
        bool miamiTracked = miamiTracking != null && miamiTracking.IsTracked;
        bool hyderabadTracked = hyderabadTracking != null && hyderabadTracking.IsTracked;

        if (miamiTracked && hyderabadTracked)
        {
            // choose one priority rule
            PlayOnly(miamiAudio, hyderabadAudio);
        }
        else if (miamiTracked)
        {
            PlayOnly(miamiAudio, hyderabadAudio);
        }
        else if (hyderabadTracked)
        {
            PlayOnly(hyderabadAudio, miamiAudio);
        }
        else
        {
            StopBoth();
        }
    }

    private void PlayOnly(AudioSource playThis, AudioSource stopThis)
    {
        if (stopThis != null && stopThis.isPlaying)
            stopThis.Stop();

        if (playThis != null && !playThis.isPlaying)
            playThis.Play();
    }

    private void StopBoth()
    {
        if (miamiAudio != null && miamiAudio.isPlaying)
            miamiAudio.Stop();

        if (hyderabadAudio != null && hyderabadAudio.isPlaying)
            hyderabadAudio.Stop();
    }
}