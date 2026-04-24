using Final_PlantIdApp.Classes;

namespace Final_PlantIdApp
{
    public partial class MainPage : ContentPage
    {
        GeminiClient geminiClient;
        String selectedImageUrl = string.Empty;

        public MainPage()
        {
            InitializeComponent();
            geminiClient = new GeminiClient();
        }

        // Event funcctions
        private async void OnIdentifyClicked(object? sender, EventArgs e)
        {
            await geminiClient.AsyncOnSend("C:\\Users\\DSU Student\\Desktop\\Final-PlantIdApp\\Resources\\Images\\unknown_flower.jpg");
            Console.WriteLine(geminiClient.Response);

            foreach (PlantResult res in geminiClient.ListResponse)
            {
                Console.WriteLine(res.ToString());
            }
        }
        private async void OnSelectImage()
        {
            FileResult photo = await MediaPicker.Default.PickPhotoAsync();

            // Null check for error handling
            if (photo != null) {
                var stream = await photo.OpenReadAsync();
                ImageSource source = ImageSource.FromStream(() => stream);
            }
        }
    }
}
