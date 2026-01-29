using UnityEngine;
using UnityEngine.Video;

public class AudioController : MonoBehaviour
{
    private AudioSource audioSource;
    private VideoPlayer videoPlayer;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        videoPlayer = GetComponent<VideoPlayer>();

        // Lab 7: Sự kiện khi video chạy hết
        if (videoPlayer != null)
            videoPlayer.loopPointReached += (vp) => { Debug.Log("Video Finished!"); };
    }

    void Update()
    {
        // Lab 1: Điều khiển nhạc
        if (Input.GetKeyDown(KeyCode.Space)) audioSource.Play();
        if (Input.GetKeyDown(KeyCode.S)) audioSource.Stop();

        // Lab 3: Mute (Nhấn M)
        if (Input.GetKeyDown(KeyCode.M))
        {
            AudioListener.pause = !AudioListener.pause;
            Debug.Log("Mute Status: " + AudioListener.pause);
        }

        // Lab 5: Nhấn V để phát Video URL
        if (Input.GetKeyDown(KeyCode.V) && videoPlayer != null) videoPlayer.Play();
    }
}