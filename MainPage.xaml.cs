using Final_PlantIdApp.Classes.Gemini;
using Final_PlantIdApp.Classes.Id;
using Final_PlantIdApp.Views;
using System.Diagnostics;

namespace Final_PlantIdApp
{
    public partial class MainPage : ContentPage
    {
        GeminiClient geminiClient;
        private string? _selectedImagePath;
        private bool _detailedResults = false;

        public MainPage()
        {
            InitializeComponent();
            geminiClient = new GeminiClient();
        }

        // Event funcctions
        private async void OnIdentifyClicked(object? sender, EventArgs e)
        {
            // Set the Loading to be visible
            LoadingView.IsVisible = true;
            Identify.IsEnabled = false;

            // Make a null chekc to see if the user selected an image.
            if (string.IsNullOrEmpty(_selectedImagePath))
            {
                // If no image was selected, show the user that they need to select one
                await DisplayAlertAsync("Error", "Please select and image first.", "Ok");
                LoadingView.IsVisible = false;
                Identify.IsEnabled = true;
                return;
            }


            //Remove everything from the UI list
            IdentificationsList.Children.Clear();

            // Attempt to phone Gemini with try-catch
            try
            {
                // Phone Gemini with the image path
                await geminiClient.AsyncOnSendImage(_selectedImagePath);

                // Place each idetification possibility on the UI based on the detail of the response
                if (_detailedResults)
                {
                    foreach (DetailedResult res in (geminiClient.ListResponse).Cast<DetailedResult>().ToList())
                    {
                        IdentificationsList.Children.Add(new DetailedIdentificationCard { PlantData = res });
                    }
                }
                else
                {
                    foreach (BaseResult res in (geminiClient.ListResponse).Cast<BaseResult>().ToList())
                    {
                        IdentificationsList.Children.Add(new IdentificationCard { PlantData = res });
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Identification Failed", ex.Message, "Ok");
            }
            // No matter what, make sure to chnage the UI to compensate
            finally
            {
                LoadingView.IsVisible = false;
                Identify.IsEnabled = true;
            }
        }

        private async void OnSelectImage(object? sender, EventArgs e)
        {
            // Allow the user to select a photo
            FileResult? photo = await MediaPicker.Default.PickPhotoAsync();

            // Null check for error handling
            if (photo != null)
            {
                // Get the image path, we will need this later
                _selectedImagePath = photo.FullPath;

                // Read the image as bytes and show the image in the UI
                var stream = await photo.OpenReadAsync();
                ImageSource source = ImageSource.FromStream(() => stream);
                // Set the UI to the image
                ImageSelected.Source = source;
            }
            else
            {
                Debug.WriteLine("No Photo was selected");
            }
        }

        // Handles the difference between the detailed and base responses
        private void OnDetailedSwitch(object? sender, CheckedChangedEventArgs e)
        {
            _detailedResults = !_detailedResults;
            geminiClient.DetailedPrompt = _detailedResults;
        }
    }
}
