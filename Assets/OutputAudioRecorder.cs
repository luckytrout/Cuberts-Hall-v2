using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Networking;

public class OutputAudioRecorder : MonoBehaviour
{
    private string baseFileName = "recorded_audio";
    private int fileNumber = 0; // Counter to keep track of the number of recorded files
    private string filePath;
    private int outputRate;
    private int headerSize = 44; // Default for uncompressed WAV
    private bool recOutput = false;
    private FileStream fileStream;
    private float[] tempDataSource;
    public Button StartBTN;
    public AudioSource audioSource; // Reference to the AudioSource component

    void Awake()
    {
        outputRate = AudioSettings.outputSampleRate;
    }
    private string GetFilePath()
    {
        // Construct the file path with the base file name and the file number
        return Application.persistentDataPath + "/" + baseFileName + "_" + fileNumber.ToString("D3") + ".wav";
    }

    public void StartRecording()
    {
        if (!recOutput)
        {
            StartWriting();
            recOutput = true;
            StartBTN.image.color = Color.red;
            Debug.Log("Start Recording");

            // Automatically stop recording after 8 seconds
            Invoke("StopRecording", 8f);
        }
        else
        {
            Debug.Log("Recording is in progress already");
        }
    }

    public void StopRecording()
    {
        if (recOutput)
        {
            recOutput = false;
            WriteHeader();
            StartBTN.image.color = Color.white;
            Debug.Log("Stop Recording");
            fileNumber++; // Increment the file number for the next recording
            filePath = GetFilePath(); // Update the file path with the new file number
        }
    }

    private void StartWriting()
    {
        // Create or overwrite the FileStream
        fileStream = new FileStream(GetFilePath(), FileMode.Create);

        var emptyByte = new byte();
        for (int i = 0; i < headerSize; i++) //preparing the header
        {
            fileStream.WriteByte(emptyByte);
        }

        // Log the filepath
        Debug.Log("Audio file saved to: " + GetFilePath());
    }

    private void OnAudioFilterRead(float[] data, int channels)
    {
        if (recOutput)
        {
            ConvertAndWrite(data); //audio data is interlaced
        }
    }

    private void ConvertAndWrite(float[] dataSource)
    {
        // Initialize byte array once outside the loop
        var bytesData = new byte[dataSource.Length * 2];
        var rescaleFactor = 32767; // to convert float to Int16
        var intData = new short[dataSource.Length];

        for (var i = 0; i < dataSource.Length; i++)
        {
            intData[i] = (short)(dataSource[i] * rescaleFactor);
            // Use BitConverter to directly convert short to byte and copy it to the bytesData array
            var byteArr = BitConverter.GetBytes(intData[i]);
            byteArr.CopyTo(bytesData, i * 2);
        }

        fileStream.Write(bytesData, 0, bytesData.Length);
        fileStream.Flush(); // Flush the stream to write data immediately
        tempDataSource = dataSource;
    }


    private void WriteHeader()
    {
        fileStream.Seek(0, SeekOrigin.Begin);
        var riff = System.Text.Encoding.UTF8.GetBytes("RIFF");
        fileStream.Write(riff, 0, 4);
        var chunkSize = BitConverter.GetBytes(fileStream.Length - 8);
        fileStream.Write(chunkSize, 0, 4);
        var wave = System.Text.Encoding.UTF8.GetBytes("WAVE");
        fileStream.Write(wave, 0, 4);
        var fmt = System.Text.Encoding.UTF8.GetBytes("fmt ");
        fileStream.Write(fmt, 0, 4);
        var subChunk1 = BitConverter.GetBytes(16);
        fileStream.Write(subChunk1, 0, 4);
        UInt16 two = 2;
        UInt16 one = 1;
        var audioFormat = BitConverter.GetBytes(one);
        fileStream.Write(audioFormat, 0, 2);
        var numChannels = BitConverter.GetBytes(two);
        fileStream.Write(numChannels, 0, 2);
        var sampleRate = BitConverter.GetBytes(outputRate);
        fileStream.Write(sampleRate, 0, 4);
        var byteRate = BitConverter.GetBytes(outputRate * 4);
        fileStream.Write(byteRate, 0, 4);
        UInt16 four = 4;
        var blockAlign = BitConverter.GetBytes(four);
        fileStream.Write(blockAlign, 0, 2);
        UInt16 sixteen = 16;
        var bitsPerSample = BitConverter.GetBytes(sixteen);
        fileStream.Write(bitsPerSample, 0, 2);
        var dataString = System.Text.Encoding.UTF8.GetBytes("data");
        fileStream.Write(dataString, 0, 4);
        var subChunk2 = BitConverter.GetBytes(fileStream.Length - headerSize);
        fileStream.Write(subChunk2, 0, 4);
        fileStream.Close();
    }

    public void LoadAudioClip()
    {
        audioSource.clip = null;

        // Load the audio clip directly from the file path
        StartCoroutine(LoadAudioClipCoroutine());
    }

    private IEnumerator LoadAudioClipCoroutine()
    {
        string url = GetFilePath();
        Debug.Log("Loading audio clip from URL: " + url);

        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.WAV))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                AudioClip loadedClip = DownloadHandlerAudioClip.GetContent(www);

                // Assign the loaded audio clip to the AudioSource
                audioSource.clip = loadedClip;
            }
            else
            {
                Debug.LogError("Failed to load audio clip from URL: " + url);
                Debug.LogError("Error: " + www.error);
            }
        }
    }



    // Call this method when the button is clicked to play the audio clip
    public void PlayButtonClicked()
    {
        LoadAudioClip();

        // Play the audio clip
        audioSource.Play();
    }

    void OnApplicationQuit()
    {
        if (recOutput)
        {
            StopRecording();
        }
    }
}
