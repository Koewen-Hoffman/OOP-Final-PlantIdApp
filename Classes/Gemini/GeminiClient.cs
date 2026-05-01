using System.Text.Json;
using Final_PlantIdApp.Classes.Id;
// Dependency for Gemini
using Google.GenAI;
using Google.GenAI.Types;

namespace Final_PlantIdApp.Classes.Gemini
{
    // This is so much easier in other programming languages (**ahem**KOTLIN**ahem**) >:(
    internal class GeminiClient : GeminiInterface, IDisposable
    {
        // Using null safety as internet connections issues can cause null return values
        private readonly Client _geminiClient;
        public string Response { get; private set; } = string.Empty;
        public bool IsBusy { get; private set; } = false;
        public List<DetailedResult> ListResponse { get; private set; } = [];

        private Dictionary<string, string> _prompts = new() {
            {"basic", "You are a plant expert. Return a JSON list of possible plants. Ensure only one possibility / cultivar per list item, along with only one common name! Use these keys: CommonName as String, ScientificName as String, ConfidencePercent as Integer, ShortDescription as String. Be as accurate as possible!"},
            {"detailed", "You are a plant expert. Return a JSON list of possible plants. Ensure only one possibility / cultivar per list item, along with only one common name! Use these keys: CommonName as String, ScientificName as String, ConfidencePercent as Integer, ShortDescription as String, HouseholdSafe as Boolean, Poisonous as Boolean, IsAWeed as Boolean, HouseholdSafe as Boolean, IsInvasive as Boolean. Be as accurate as possible!"}
        };

        public bool DetailedPrompt { get; set; } = false;

        // Needed for the correct system response
        // https://cloud.google.com/blog/topics/developers-practitioners/introducing-google-gen-ai-net-sdk
        private GenerateContentConfig _generationConfig = new()
        {
            ResponseMimeType = "application/json",
               // System instructions will be dynamic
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
        public async Task AsyncOnSendImage(String imagePath)
        {
            // Begin waiting for a response
            IsBusy = true;

            // First determin the prompt to use
            _generationConfig.SystemInstruction = new Content
            {
                Parts = [
                    new Part { Text = DetailedPrompt ? _prompts["detailed"] : _prompts["basic"] }
                ]
            };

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
            // Based on the prompt, translate the JSON accoridngly
            var results = JsonSerializer.Deserialize<List<DetailedResult>>(response.Text, options) ?? [];

            // No longer waiting after response
            IsBusy = false;
            Response = response.Text;
            ListResponse = results;
        }
    }
}
