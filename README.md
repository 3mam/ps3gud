# PlayStation 3 Game Update Downloader  
  
Simple tool for downloading patches for PS3 games.  
  
Optional arguments:  
  **-h, --help**  Show this help message and exit  
  **-v**  Show program's version number and exit  
  **-i ID, --id ID**  Provide game ID/Serial  
  **-d DOWNLOAD, --download DOWNLOAD**  Specify DOWNLOAD folder  
  **-s, --select**         Update selection mode  
  
### Build step #1  
First, make sure you have .NET 6 SDK installed, as it is required for building the app.  
e.g. for CachyOS/Arch:  
> sudo pacman -S dotnet-sdk-6.0  
  
### Build step #2  
Clone the github repository:  
> git clone https://github.com/idontnow/ps3gud.git  
  
### Build step #3  
Go to the ps3gud directory in your terminal and run the build command for your target OS:  
#### For Linux  
> dotnet publish -r linux-x64 -c release  
#### For Windows 10  
> dotnet publish -r win10-x64 -c release  
  
## IMPORTANT:  
Copy the provided **db.json** to the same directory where you have built ps3gud (likely under */ps3gud/bin/release/net6.0/*OS *  
  
## Example  
> ./ps3gud -i BLES01807 -s  
  
This will provide a list of all available updates for the European GTA V version, and allow you to select which to download. To download all patches without selection, simply exclude the -s argument.  
