using UnityEngine;
using UnityEngine.Video;

public class VideoManager : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;

    public void Reproducir(string url)
    {
        videoPlayer.Stop();

        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = url;

        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += VideoListo;
    }

    private void VideoListo(VideoPlayer vp)
    {
        vp.prepareCompleted -= VideoListo;

        vp.Play();
    }
}