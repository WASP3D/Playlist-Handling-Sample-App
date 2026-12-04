# Playlist-Handling-Sample-App
Wasp3D Playlist Handling Sample App demonstrates how users can create the playlist and add or delete groups and instances within the playlist.


**Note:**
-	Before running the application, please ensure that Wasp3D Common Setup is installed.
-	This sample works with Wasp3D Setup version 7.0 and above.
-	The application targets .NET 10.
-	All WASP3D assemblies are referenced from the Shared Resources folder of the Common Setup.
-	Assembly Resolver (AssemblyResolver.cs) is required to run the application, as the reference dlls are not copied to the build folder.

**Assembly Resolver**

-	If you create your own exe using this sample, add AssemblyResolver.cs to your project and call it in Program.cs before any WASP3D dll is used. Without it the application will not find the reference dlls.
-	Keep the form start in a separate method, so that no WASP3D dll is loaded before the resolver paths are added.

```
using BeeSys.Wasp3D.Utility;            //CAssemblyResolver
using System.Runtime.CompilerServices;  //MethodImpl

[STAThread]
static void Main()
{
    //Adds Shared Resources and ThirdParty folders of Common Setup
    CAssemblyResolver.AddDefaultPath();
    Run();
}

[MethodImpl(MethodImplOptions.NoInlining)]
private static void Run()
{
    Application.Run(new frmPlaylist());
}
```

Connect and Initialize helper
-	In this we check that kernel controller is connected or not than we get service helper
for further use.

 ```
KCHelper kCHelper = new KCHelper(remoteurl);
if(kCHelper.KCConnected)
{
    var programHelper = kCHelper.GetService(Services.ProgramManager) as CProgramHelper;
    var playlistHelper = kCHelper.GetService(Services.PlaylistInstance) as CPlaylistInstanceHelper;
}
```

**Load Template Pool**

```
DataEntryControl _dataEntryControl = new DataEntryControl();
_dataEntryControl.InitialiseObject("", "", "");
_dataEntryControl.OnDataInstancePostUpdate += OnDataInstancePost;
_dataEntryControl.Dock = DockStyle.Fill;
```

**Check playlist is present or not**

```
 //Arg1= Playlist slug/ID
 //Arg2= IsSlug or not
var data= _ProgramHelper.GetPlaylistData(playlistslug, true);
```

**Add Playlist**

```
//Arg1= Slug of playlist
//Arg2= Description
//Arg3= Playouttype ID   //CG: 3711AFD0-E8D3-4939-A990-9554F31F2A80       //standard: "03AD7130-FAF2-4540-834F-24A95201DC44"
//Arg4= CreatedBy
var response = _ProgramHelper.AddNewPlaylist(playlistslug, "", "03AD7130-FAF2-4540-834F-24A95201DC44", "Wasp");
```

**Add Group In Playlist**

```
//Arg1= Playlist Id
//Arg2=Target instance/group ID i.e. instance in which you want to add
//Arg3= Target group if group is present otherwise playlistid
//Arg4= Slug name of group 
//Arg5= Description of group
//Arg6= Group type Ex {Group, TimeBase Group, Date TimeBase Group}
//Arg7= Loop counter of group
//Arg8= Visibility of group i.e. Checked or Unchecked
//Arg9= Insert before or not
//Arg10= Metadata xml if required
//Arg11= Approved or not
string[] groupdata= _PlaylistHelper. AddGroupInPlaylist(_PlaylistID
                                                                            , string.Empty
                                                                            , string.Empty
                                                                            , Groupslug
                                                                            , Groupslug
                                                                            , "Group"
                                                                            , "-1,0"
                                                                            , "Checked"
                                                                            , false
                                                                            , ""
                                                                            , true);
```

**Add Instance in Playlist**

```
//Root level
//Helper call to add instance in playlist
//Arg1=Playlist id
//Arg2=InstanceId
//Arg3=Target instance/group ID i.e. instance in which you want to add
//Arg4= Target group if group is present otherwise playlistid
_PlaylistHelper.AddInstanceInPlylstByID(_PlaylistID, objDraggedInstance.Id, "", "");

//In group
PlaylistHelper.AddInstanceInPlylstByID(_PlaylistID, objDraggedInstance.Id, data.Id, data.Node);

//Below instance
_PlaylistHelper.AddInstanceInPlylstByID(_PlaylistID, objDraggedInstance.Id, data.Id, groupdata.Node);
```

**Remove Instance/Group**

```
//Call to remove instance or group from playlist
//Arg1= Playlist id
//arg2= NodeIds
//Arg3=Username
//Args4= Machinename
_PlaylistHelper.RemoveItem(_PlaylistID, nodeids, "Wasp","Wasp");
```                             
                            
**Initialize RabbitMQ**

```
 IMQReceiver _receiver = null;
 _receiver = RabbitMQReceiver.GetObject();
 _receiver.MessageReceived += MQMessageReceived;
 _receiver.Initialize(mqdata);
 _receiver.Start();
```
