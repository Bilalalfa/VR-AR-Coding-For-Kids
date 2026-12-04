using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class AIChat : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField inputField;
    public TMP_Text outputText;

    [Header("API")]
    [TextArea]
    public string apiKey = "AIzaSyC-dKbCXh-0E2eOW05lXmeYynvSrXGiWiQ";

    [SerializeField] private string modelName = "gemini-2.5-flash";

    public void SendMessageToAI()
    {
        string message = inputField != null ? inputField.text.Trim() : "";

        if (string.IsNullOrEmpty(message))
        {
            SetOutput("Please enter a message.");
            return;
        }

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            SetOutput("API key is missing.");
            return;
        }

        StartCoroutine(SendRequest(message));
    }

    private IEnumerator SendRequest(string message)
    {
        string url = $"https://generativelanguage.googleapis.com/v1/models/{modelName}:generateContent";

        GeminiRequest requestBody = new GeminiRequest
        {
            contents = new Content[]
            {
                new Content
                {
                    parts = new Part[]
                    {
                        new Part { text = message }
                    }
                }
            }
        };

        string jsonData = JsonUtility.ToJson(requestBody);

        using (UnityWebRequest request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);

            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("x-goog-api-key", apiKey.Trim());

            Debug.Log("URL: " + url);
            Debug.Log("JSON Request: " + jsonData);
            Debug.Log("API Key length: " + apiKey.Trim().Length);

            SetOutput("Loading...");

            yield return request.SendWebRequest();

            string responseText = request.downloadHandler != null
                ? request.downloadHandler.text
                : "(no response body)";

            Debug.Log("Response: " + responseText);

            if (request.result == UnityWebRequest.Result.Success)
            {
                string aiText = ExtractTextFromResponse(responseText);
                SetOutput(aiText);

                if (inputField != null)
                    inputField.text = "";
            }
            else
            {
                string errorMessage =
                    "Request failed.\n" +
                    "HTTP: " + request.responseCode + "\n" +
                    "Error: " + request.error + "\n\n" +
                    responseText;

                SetOutput(errorMessage);
                Debug.LogError(errorMessage);
            }
        }
    }

    private void SetOutput(string text)
    {
        if (outputText != null)
            outputText.text = text;
    }

    private string ExtractTextFromResponse(string json)
    {
        if (string.IsNullOrEmpty(json))
            return "Empty response.";

        try
        {
            GeminiResponse response = JsonUtility.FromJson<GeminiResponse>(json);

            if (response == null || response.candidates == null || response.candidates.Length == 0)
                return "No candidates returned.";

            StringBuilder sb = new StringBuilder();

            foreach (Candidate candidate in response.candidates)
            {
                if (candidate == null || candidate.content == null || candidate.content.parts == null)
                    continue;

                foreach (Part part in candidate.content.parts)
                {
                    if (part != null && !string.IsNullOrEmpty(part.text))
                    {
                        if (sb.Length > 0)
                            sb.Append("\n");

                        sb.Append(part.text);
                    }
                }
            }

            if (sb.Length == 0)
                return "No text response found.";

            return sb.ToString();
        }
        catch (Exception e)
        {
            Debug.LogError("Failed to parse response JSON: " + e.Message);
            return "Failed to parse AI response.";
        }
    }

    [Serializable]
    public class GeminiRequest
    {
        public Content[] contents;
    }

    [Serializable]
    public class GeminiResponse
    {
        public Candidate[] candidates;
    }

    [Serializable]
    public class Candidate
    {
        public Content content;
        public string finishReason;
        public int index;
    }

    [Serializable]
    public class Content
    {
        public Part[] parts;
        public string role;
    }

    [Serializable]
    public class Part
    {
        public string text;
    }
}