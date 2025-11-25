using System.Collections.ObjectModel;

namespace bcs23090040_pt
{
    public partial class MainPage : ContentPage
    {
        // The collection bound to the CollectionView
        public ObservableCollection<string> GalleryImages { get; set; }

        public MainPage()
        {
            InitializeComponent();

            // Add the specific filenames you uploaded to the list
            GalleryImages = new ObservableCollection<string>
            {
                "image1.jpeg",
                "image2.jpg",
                "image3.jpg",
                "image4.png",
                "image6.jpeg",
                "image7.jpeg",
                "image8.jpg",
                "image9.jpg",
                "image10.jpg"
            };

            // Set the binding context so XAML can see the list
            BindingContext = this;
        }
    }
}