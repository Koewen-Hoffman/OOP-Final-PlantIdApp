using Final_PlantIdApp.Classes.Id;

namespace Final_PlantIdApp.Views;

public partial class DetailedIdentificationCard : ContentView
{
    // Needed for the public property to set each individual card
    public static readonly BindableProperty PlantDataProperty = BindableProperty.Create(
        nameof(PlantData),
        typeof(DetailedResult),
        typeof(DetailedIdentificationCard),
        default(DetailedResult));

    // Property used for the plant Result object
    public DetailedResult PlantData
    {
        get => (DetailedResult)GetValue(PlantDataProperty);
        set => SetValue(PlantDataProperty, value);
    }
    public DetailedIdentificationCard()
	{
		InitializeComponent();
	}
}