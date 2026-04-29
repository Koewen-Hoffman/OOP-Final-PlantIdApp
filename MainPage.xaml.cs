using Final_PlantIdApp.Classes;
using Final_PlantIdApp.Views;
using System.Diagnostics;

namespace Final_PlantIdApp
{
    public partial class MainPage : ContentPage
    {
        GeminiClient geminiClient;
        List<IdentificationCard> identifications = new List<IdentificationCard>();

        public MainPage()
        {
            InitializeComponent();
            geminiClient = new GeminiClient();
        }

        // Event funcctions
        private async void OnIdentifyClicked(object? sender, EventArgs e)
        {
            // Add a loading indicator temporarily
            IdentificationsList.Children.Add(new ActivityIndicator
            {
                IsRunning = true,
                IsEnabled = true,
                IsVisible = true
            });
            IdentificationsList.Children.Add(new Label
            {
                Text = "Identifying, please wait..."
            });

            await geminiClient.AsyncOnSend("C:\\Users\\DSU Student\\Desktop\\Final-PlantIdApp\\Resources\\Images\\unknown_flower.jpg");
            Console.WriteLine(geminiClient.Response);

            // Remove al children from the list
            IdentificationsList.Children.Clear();

            List<IdentificationCard> identifications = new List<IdentificationCard>();

            foreach (PlantResult res in geminiClient.ListResponse)
            {
                IdentificationCard temp = new IdentificationCard
                {
                    PlantData = res
                };
                IdentificationsList.Children.Add(temp);
                identifications.Add(temp);
                Debug.WriteLine(res.ToString());
            }
        }

        private async void OnSelectImage(object? sender, EventArgs e)
        {
            FileResult? photo = await MediaPicker.Default.PickPhotoAsync();

            // Null check for error handling
            if (photo != null)
            {
                var stream = await photo.OpenReadAsync();
                ImageSource source = ImageSource.FromStream(() => stream);
                ImageSelected.Source = source;
            }
            else
            {
                Console.WriteLine("No Photo was selected");
            }
        }
    }
}
