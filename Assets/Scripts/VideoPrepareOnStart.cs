using UnityEngine;
using UnityEngine.Video;

public class VideoPrepareOnStart : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private bool playOnPrepared = true;

    private void Reset()
    {
        videoPlayer = GetComponent<VideoPlayer>();
    }

    private void OnEnable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted += HandlePrepared;
        }
    }

    private void OnDisable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= HandlePrepared;
        }
    }

    private void Start()
    {
        if (videoPlayer == null)
        {
            return;
        }

        videoPlayer.Prepare();
    }

    private void HandlePrepared(VideoPlayer source)
    {
        if (playOnPrepared)
        {
            source.Play();
        }
    }
}
