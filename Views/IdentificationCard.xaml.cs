using Final_PlantIdApp.Classes;

namespace Final_PlantIdApp.Views;

public partial class IdentificationCard : ContentView
{
    // Needed for the public property to set each individual card
    public static readonly BindableProperty PlantDataProperty = BindableProperty.Create(
        nameof(PlantData),
        typeof(PlantResult),
        typeof(IdentificationCard),
        default(PlantResult));

    // Property used for the plant Result object
    public PlantResult PlantData
	{
		get => (PlantResult)GetValue(PlantDataProperty);
		set => SetValue(PlantDataProperty, value);
	}

    public IdentificationCard()
	{
		InitializeComponent();
    }
}