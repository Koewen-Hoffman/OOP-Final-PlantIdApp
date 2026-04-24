using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;


// Dependency for Gemini
using Google.GenAI;
using Google.GenAI.Types;

namespace Final_PlantIdApp.Classes
{
    // This is so much easier in other programming languages (**ahem**KOTLIN**ahem**) >:(
    internal class GeminiClient : GeminiInterface, IDisposable
    {
        // Using null safety as internet connections issues can cause null return values
        private readonly Client _geminiClient;
        public string Response { get; private set; } = string.Empty;
        public bool IsBusy { get; private set; } = false;
        public List<PlantResult> ListResponse { get; private set; } = []; 

        // Needed for the correct system response
        // https://cloud.google.com/blog/topics/developers-practitioners/introducing-google-gen-ai-net-sdk
        private readonly GenerateContentConfig _generationConfig = new()
        {
            ResponseMimeType = "application/json",
            SystemInstruction = new Content { 
                Parts = [
                    new Part { Text = "You are a plant expert. Return a JSON list of possible plants. Ensure only one possibility / cultivar per list item, along with only one common name! Use these keys: CommonName as String, ScientificName as String, ConfidencePercent as Integer, ShortDescription as String, HouseholdSafe as Boolean. Be as accurate as possible!"}
                ]
            },
            MaxOutputTokens = 4096,
            Temperature = 0.1,
            TopP = 0.8,
            TopK = 40,
        };

        public GeminiClient()
        {
            _geminiClient = new Client(apiKey: Keys._geminiKey);
        }

        // Used from IDisposable to dispose of the class
        public void Dispose() => _geminiClient?.Dispose();

        // Function for sending requests
        // Overide of Interface
        // This is disgusting...
        public async Task AsyncOnSend(String imagePath)
        {
            // Begin waiting for a response
            IsBusy = true;

            // Send the request to gemini, and await the results
            var response = await _geminiClient!.Models.GenerateContentAsync(
                model: "gemini-2.5-flash",
                config: _generationConfig,
                // Very ugly syntax here ;(
                contents: new Content { Parts = [
                    new() {
                        Text = "Identify this plant and include possible cultivars."
                    },
                    new() {
                        InlineData = new Blob {
                            MimeType = "image/jpeg", Data = ImageProcessor.ImageToBytes(imagePath)
                        }
                    }
                ]
                }
            );

            // Convert the data into the requested class
            // This built-in class can help by turnin the (hopefully) structred reponse into a usable class instance
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            // If the response can be serialized, then format it. If not, then keep the list empty
            List<PlantResult> results = JsonSerializer.Deserialize<List<PlantResult>>(response.Text, options) ?? [];

            // No longer waiting after response
            IsBusy = false;
            Response = response.Text;
            ListResponse = results;
        }
    }
}
