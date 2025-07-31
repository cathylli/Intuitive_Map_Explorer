# InMaEx - Intuitive Map Explorer

The Intuitive Map Explorer is an application developed for the Meta Quest 3 that enables users to explore global locations by navigating an intuitive map interface in passthrough mode with additional visual and auditory feedback. By selecting a desired location, users will change their surroundings, finding themselves in a 360-degree street-level view as a virtual environment of selected location. The application utilizes Google Street View Tiles to represent the real world in virtual reality (VR), providing an experience that comes close to being physically on-site. Enhanced with the functionality to upload photos of people, which are embedded in the Street View, there is no need to experience a virtual journey alone.

The project was developed as part of the "Natural User Interface" course, focusing on adding value to users with limited mobility, especially elderly individuals, offering them the opportunity to travel virtually from the comfort of their homes.

## Installation

### Prerequisites
- Unity 2022.3 LTS or newer
- Meta Quest 3 device
- Google Maps API Key (required for Street View functionality)

### Setup
1. Clone the repository:
   ```bash
   git clone git@gitlab.rz.htw-berlin.de:Catharina.Hoppensack/inmaex.git
   cd inmaex
   ```

2. Open the project in Unity

3. **Switch to Android Build Profile:**
   - Go to File → Build Profiles
   - Select Android from the list of platforms
   - Click "Switch Platform" if not already selected

4. **Configure Google Maps API Key:**
   - Navigate to `Assets/ApiKeyConfig.asset` in the Unity Project window
   - Select the ApiKeyConfig asset
   - In the Inspector, enter your Google Maps API Key in the "API Key" field
   - Save the project

   *Note: You need a valid Google Maps API Key with the following APIs enabled:*
   - *Map Tiles API*
   - *Maps Static API* 
   - *Street View Static API*
   
   *Get your API key from the [Google Cloud Console](https://console.cloud.google.com/). Google offers a free trial period with credits to test the API.*

5. **Custom Image Configuration (Optional):**
   - Open the `StreetViewScene` in Unity
   - Find the `ImageSegmentation` GameObject in the hierarchy
   - In the Inspector, locate the "Input Image" field
   - Drag and drop your desired image to replace the default image
   - This image will be displayed and segmented in the Street View environment

6. Build and deploy to your Meta Quest 3 device

## Usage

1. Put on your Meta Quest 3 headset
2. Launch the InMaEx application
3. Use the intuitive map interface in passthrough mode to select a location
4. Enjoy the 360-degree Street View experience with your custom uploaded images

## Features

- **Passthrough Mode Navigation:** Seamless integration with your real environment
- **Global Street View Access:** Explore locations worldwide using Google Street View
- **Custom Image Integration:** Upload and embed personal photos in the virtual environment
- **Intuitive Controls:** Natural user interface designed for accessibility
- **360-Degree Immersion:** Full panoramic Street View experience